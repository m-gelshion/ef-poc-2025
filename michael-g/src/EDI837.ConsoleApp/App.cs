using EDI837.Common.Data;
using EDI837.Common.Models;
using EDI837.Common.Services;
using EDI837.Common.Settings;
using EdiFabric.Templates.Hipaa5010;
using Microsoft.Extensions.Logging;

namespace EDI837.ConsoleApp;

internal partial class App(
    IEdiFabricLicenseService licenseService,
    IEDI837ParserService parser,
    IApplicationSettings appSettings,
    ILogger<App> logger
)
{
    private readonly IEdiFabricLicenseService _licenseService = licenseService;
    private readonly IEDI837ParserService _parser = parser;
    private readonly IApplicationSettings _appSettings = appSettings;
    private readonly ILogger _logger = logger;

    private const string _logInputFileMissingErrorMessage = "No input file was provided or the path is invalid";

    public async Task<Result> RunAsync(CancellationToken cancellationToken)
    {
        LogRunStartInfo();

        var licenseResult = _licenseService.LoadLicense();
        if (licenseResult.IsFailure)
        {
            return licenseResult;
        }

        var file = _appSettings.InputFilePath;
        if (file is null || !file.Exists)
        {
            LogInputFileMissingError();
            return Result.Failure([_logInputFileMissingErrorMessage]);
        }

        var result = await _parser.ParseAsync(file, cancellationToken);
        var summaries = result.GetValue<IEnumerable<ParseSummary>>() ?? [];
        if (result.IsFailure)
        {
            return Result.Failure(result.Errors);
        }

        return Result.Success();
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = _logInputFileMissingErrorMessage)]
    private partial void LogInputFileMissingError();

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Starting the application's run process...")]
    private partial void LogRunStartInfo();
}
