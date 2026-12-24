using EDI837.Common.Mappers;
using EDI837.Common.Models;
using EDI837.Common.Services;
using EDI837.Data.Repositories;
using EdiFabric.Core.Model.Edi.ErrorContexts;
using EdiFabric.Core.Model.Edi.X12;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Logging;
using System.IO.Abstractions;

namespace EDI837.Services;

internal partial class Edi837ParserService(
    IEdi837Repository repository,
    IEdiFabricService ediService,
    IFileSystem fileSystem,
    ILogger<Edi837ParserService> logger
) : IEdi837ParserService
{
    private readonly IEdi837Repository _repository = repository;
    private readonly IEdiFabricService _ediService = ediService;
    private readonly IFileSystem _fileSystem = fileSystem;
    private readonly ILogger _logger = logger;

    public async Task<Result> ParseAsync(FileInfo file, CancellationToken cancellationToken)
    {
        var path = file.FullName;
        LogStartingParseInfo(path);

        var summaries = new List<ParseSummary>();

        try
        {
            var rawX12Content = await _fileSystem.File.ReadAllTextAsync(path, cancellationToken);
            var items = await _ediService.ReadAsync(file, "EdiFabric.Templates.Hipaa", cancellationToken);
            var currentIsa = default(ISA?);
            var currentGs = default(GS?);

            foreach (var item in items)
            {
                if (item is ReaderErrorContext readerError)
                {
                    LogParseError(path, readerError.Message, readerError.Exception);
                    return Result.Failure([readerError.Message]);
                }

                if (item is ISA isa)
                {
                    currentIsa = isa;
                    continue;
                }

                if (item is GS gs)
                {
                    currentGs = gs;
                    continue;
                }

                if (item is TS837P transactionTemplate
                    && currentGs is not null
                    && currentIsa is not null
                )
                {
                    var validationResult = await _ediService.ValidateAsync(transactionTemplate, cancellationToken);
                    if (validationResult.IsFailure)
                    {
                        return validationResult;
                    }

                    var transaction = TS837PMapper.ToDomainModel(
                        currentIsa,
                        currentGs,
                        transactionTemplate,
                        file.Name,
                        rawX12Content
                    );

                    var transactionKey = transaction.TransactionKey;

                    LogParseDocumentSuccessInfo(transactionKey);

                    var summary = await _repository.SaveTransactionAsync(transaction, cancellationToken);
                    summaries.Add(summary);

                    LogSaveTransactionSuccessInfo(transactionKey);

                    continue;
                }
            }
        }
        catch (Exception exception)
        {
            var msg = exception.Message;
            LogParseError(path, msg, exception);
            return Result.Failure(exception);
        }

        LogParseSuccessInfo(path);

        return Result.Success(summaries);
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Starting the parse process for '{path}'")]
    private partial void LogStartingParseInfo(string path);

    [LoggerMessage(EventId = 2, Level = LogLevel.Error, Message = "There was an issue while parsing '{path}': '{message}'")]
    private partial void LogParseError(string path, string message, Exception exception);

    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Successfully parsed '{path}'")]
    private partial void LogParseSuccessInfo(string path);

    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "Successfully parsed document with Key: '{key}'.  Saving transaction...")]
    private partial void LogParseDocumentSuccessInfo(string key);

    [LoggerMessage(EventId = 5, Level = LogLevel.Information, Message = "Successfully saved transaction with Key: '{key}'")]
    private partial void LogSaveTransactionSuccessInfo(string key);
}
