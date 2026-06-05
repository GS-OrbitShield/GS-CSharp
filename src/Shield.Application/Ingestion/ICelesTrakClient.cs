using Shield.Domain.Catalog;

namespace Shield.Application.Ingestion;

public interface ICelesTrakClient
{
    Task<IReadOnlyCollection<Tle>> FetchGroupTlesAsync(string group, CancellationToken cancellationToken);
}
