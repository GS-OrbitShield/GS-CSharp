using Shield.Domain.Catalog;

namespace Shield.Application.Ingestion;

public sealed class SyncTleGroupsUseCase(
    ICelesTrakClient celesTrakClient,
    ITleRepository tleRepository,
    IGroupSyncRepository groupSyncRepository)
{
    public async Task<SyncTleGroupsResult> ExecuteAsync(
        IReadOnlyCollection<string> groups,
        CancellationToken cancellationToken)
    {
        if (groups.Count == 0)
        {
            throw new InvalidOperationException("TLE sync requires at least one group.");
        }

        var groupsSynced = 0;
        var groupsSkipped = 0;
        var tlesSynced = 0;

        foreach (var group in groups)
        {
            try
            {
                var tles = await celesTrakClient.FetchGroupTlesAsync(group, cancellationToken);
                await tleRepository.UpsertManyAsync(tles, cancellationToken);
                await groupSyncRepository.SaveAsync(new GroupSync
                {
                    Group = group,
                    SyncedAt = DateTime.UtcNow,
                    TleCount = tles.Count,
                    LastSuccess = true
                }, cancellationToken);

                groupsSynced++;
                tlesSynced += tles.Count;
            }
            catch (CelesTrakGroupNotUpdatedException)
            {
                groupsSkipped++;
            }
            catch (Exception ex)
            {
                await groupSyncRepository.SaveAsync(new GroupSync
                {
                    Group = group,
                    SyncedAt = DateTime.UtcNow,
                    TleCount = 0,
                    LastError = ex.Message,
                    LastSuccess = false
                }, cancellationToken);

                throw;
            }
        }

        return new SyncTleGroupsResult
        {
            GroupsSynced = groupsSynced,
            GroupsSkipped = groupsSkipped,
            TlesSynced = tlesSynced
        };
    }
}
