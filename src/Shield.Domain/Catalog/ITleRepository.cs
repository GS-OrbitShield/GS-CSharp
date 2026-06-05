namespace Shield.Domain.Catalog;

public interface ITleRepository
{
    Task UpsertManyAsync(IReadOnlyCollection<Tle> tles, CancellationToken cancellationToken);

    Task<Tle?> GetByNoradIdAsync(string group, string noradId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Tle>> ListByGroupAsync(string group, CancellationToken cancellationToken);
}
