using EDI837.Common.Settings;
using Microsoft.Extensions.Configuration;

namespace EDI837.ConsoleApp.Settings;

internal sealed class ApplicationSettings(
    IConfiguration configuration
) : IApplicationSettings
{
    public FileInfo? InputFilePath { get; init; } = ParseFilePath(configuration["input"]!);

    public IEdiFabricSettings EdiFabric { get; init; } = new EdiFabricSettings(configuration);

    private static FileInfo? ParseFilePath(string value)
        => string.IsNullOrWhiteSpace(value)
            ? default
            : new(value);
}
