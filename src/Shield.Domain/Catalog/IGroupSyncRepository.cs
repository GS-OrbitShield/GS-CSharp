namespace Shield.Domain.Catalog;

public interface IGroupSyncRepository
{
    Task SaveAsync(GroupSync groupSync, CancellationToken cancellationToken);
}
