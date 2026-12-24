using EDI837.Common.Models;
using EDI837.Common.Services;
using EDI837.Common.Settings;
using Microsoft.Extensions.Logging;

namespace EDI837.ConsoleApp;

internal partial class App(
    IEdiFabricService ediService,
    IEdi837ParserService parser,
    IApplicationSettings appSettings,
    ILogger<App> logger
)
{
    private readonly IEdiFabricService _ediService = ediService;
    private readonly IEdi837ParserService _parser = parser;
    private readonly IApplicationSettings _appSettings = appSettings;
    private readonly ILogger _logger = logger;

    private const string _logInputFileMissingErrorMessage = "No input file was provided or the path is invalid";

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        LogRunStartInfo();

        var licenseResult = _ediService.LoadLicense();
        if (licenseResult.IsFailure)
        {
            OutputErrors(licenseResult.Errors);
            return;
        }

        var file = _appSettings.InputFilePath;
        if (file is null || !file.Exists)
        {
            LogInputFileMissingError();
            OutputErrors([_logInputFileMissingErrorMessage]);
            return;
        }

        var result = await _parser.ParseAsync(file, cancellationToken);
        if (result.IsFailure)
        {
            OutputErrors(result.Errors);
            return;
        }

        var summaries = result.GetValue<IEnumerable<ParseSummary>>() ?? [];
        OutputSummaries(summaries);
    }

    private static void OutputErrors(IEnumerable<string> errors)
    {
        if (errors?.Any() ?? false)
        {
            Console.WriteLine("========================================================================");
            Console.WriteLine("The following errors occurred:");
            Console.WriteLine();
            foreach (var error in errors)
            {
                Console.WriteLine($"ERROR: {error}");
                Console.WriteLine();
            }
            Console.WriteLine("========================================================================");
        }
    }

    private static void OutputSummaries(IEnumerable<ParseSummary> summaries)
    {
        if (summaries?.Any() ?? false)
        {
            Console.WriteLine("========================================================================");
            Console.WriteLine("Summary Result:");
            Console.WriteLine();
            foreach (var summary in summaries)
            {
                Console.WriteLine($"Transaction Id         : {summary.TransactionId}");
                Console.WriteLine($"Is Duplicate           : {summary.IsDuplicateTransaction}");
                Console.WriteLine($"Claims Added           : {summary.InsertedClaimsCount}");
                Console.WriteLine($"Duplicate Claims Found : {summary.DuplicateClaimsCount}");
                
                if (summary.DuplicatePatientControlNumbers.Count > 0)
                {
                    Console.WriteLine("=== Duplicate Patient Control Numbers ===");
                    foreach (var dupePcn in summary.DuplicatePatientControlNumbers)
                    {
                        Console.WriteLine($"{dupePcn}");
                    }
                }

                Console.WriteLine();
            }
            Console.WriteLine("========================================================================");
        }
    }

    #region LoggerMessages
    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = _logInputFileMissingErrorMessage)]
    private partial void LogInputFileMissingError();

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Starting the application's run process...")]
    private partial void LogRunStartInfo();
    #endregion
}
