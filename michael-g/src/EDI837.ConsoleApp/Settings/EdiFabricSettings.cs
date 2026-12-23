using EDI837.Common.Settings;
using Microsoft.Extensions.Configuration;

namespace EDI837.ConsoleApp.Settings;

internal sealed class EdiFabricSettings(IConfiguration configuration): IEdiFabricSettings
{
    public string? LicenseKey { get; } = ParseKey(configuration);

    public int CacheRefreshRateInMinutes { get; } = configuration.GetValue("CACHE_REFRESH_RATE_MINUTES", 3600);

    /// <summary>
    /// Retrieves an EdiFabrice key from either the CLI or .env
    /// <para>
    /// Prioritizes CLI if provided
    /// </para>
    /// </summary>
    /// <param name="configuration"></param>
    /// <returns></returns>
    private static string? ParseKey(IConfiguration configuration)
    {
        var cliKey = configuration.GetValue<string>("edifabric-key");
        if (!string.IsNullOrWhiteSpace(cliKey))
        {
            return cliKey;
        }
        return configuration.GetValue<string>("EDIFABRIC_KEY");
    }
}
