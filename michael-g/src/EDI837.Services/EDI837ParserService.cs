using EDI837.Common.Models;
using EDI837.Common.Services;
using EdiFabric.Framework.Readers;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Logging;

namespace EDI837.Services;

internal partial class EDI837ParserService(
    ILogger<EDI837ParserService> logger
) : IEDI837ParserService
{
    private readonly ILogger _logger = logger;

    public async Task<Result> ParseAsync(FileInfo file, CancellationToken cancellationToken)
    {
        var path = file.FullName;
        LogStartingParseInfo(path);
        var validatedTransactions = new List<TS837P>();
        try
        {
            using var stream = file.OpenRead();
            using var reader = new X12Reader(stream, "EdiFabric.Templates.Hipaa");

            var items = await reader.ReadToEndAsync(cancellationToken);
            foreach (var transaction in items.OfType<TS837P>())
            {
                var (isValid, errorContext) = await transaction.IsValidAsync(cancellationToken);

                if (!isValid)
                {
                    var errors = errorContext.Flatten();
                    return Result.Failure(errors);
                }
                validatedTransactions.Add(transaction);
            }
        }
        catch (Exception exception)
        {
            var msg = exception.Message;
            LogParseError(path, msg, exception);
            return Result.Failure([msg]);
        }
        LogParseSuccessInfo(path);
        return Result.Success(validatedTransactions);
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Starting the parse process for '{path}'")]
    private partial void LogStartingParseInfo(string path);

    [LoggerMessage(EventId = 2, Level = LogLevel.Error, Message = "There was an issue while parsing '{path}': '{message}'")]
    private partial void LogParseError(string path, string message, Exception exception);

    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Successfully parsed '{path}'!")]
    private partial void LogParseSuccessInfo(string path);
}
