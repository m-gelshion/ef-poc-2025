namespace EDI837.Common.Settings;

public interface IApplicationSettings
{
    FileInfo? InputFilePath { get; }

    IEdiFabricSettings EdiFabric { get; }
}
