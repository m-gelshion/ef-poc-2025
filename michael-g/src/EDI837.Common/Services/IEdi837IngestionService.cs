using EDI837.Common.Models;

namespace EDI837.Common.Services;

public interface IEdi837IngestionService
{
    Task<Result<IEnumerable<ParseSummary>>> IngestAsync(FileInfo file, CancellationToken cancellationToken);
}
