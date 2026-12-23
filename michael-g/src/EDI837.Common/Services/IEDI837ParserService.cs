using EDI837.Common.Models;

namespace EDI837.Common.Services;

public interface IEDI837ParserService
{
    Task<Result> ParseAsync(FileInfo file, CancellationToken cancellationToken);
}
