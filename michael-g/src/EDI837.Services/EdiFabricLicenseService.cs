using EDI837.Common.Models;
using EDI837.Common.Services;
using EDI837.Common.Settings;
using EdiFabric;
using Microsoft.Extensions.Logging;

namespace EDI837.Services;

internal partial class EdiFabricLicenseService(
    IApplicationSettings settings,
    ILogger<EdiFabricLicenseService> logger
) : IEdiFabricLicenseService
{
    private readonly IApplicationSettings _settings = settings;
    private readonly ILogger _logger = logger;
    private const string _licenseNotFoundMessage = "There was no configured EdiFabric license key found";

    public Result LoadLicense()
    {
        var key = _settings.EdiFabric.LicenseKey;

        if (string.IsNullOrWhiteSpace(key))
        {
            LogLicenseNotFoundError();
            return Result.Failure([_licenseNotFoundMessage]);
        }

        try
        {
            License.EnsureToken(key, _settings.EdiFabric.CacheRefreshRateInMinutes);
            LogLicenseValidatedInfo();
        }
        catch (Exception exception)
        {
            LogLicenseError(exception.Message, exception);
            return Result.Failure([exception.Message]);
        }

        return Result.Success();
    }

    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "There was an issue while loading the EdiFabric license: {message}")]
    private partial void LogLicenseError(string message, Exception exception);

    [LoggerMessage(EventId = 2, Level = LogLevel.Error, Message = _licenseNotFoundMessage)]
    private partial void LogLicenseNotFoundError();

    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Loading EdiFabric License...")]
    private partial void LogLoadingLicenseInfo();

    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "EdiFabric License Validated")]
    private partial void LogLicenseValidatedInfo();
}
