using Microsoft.Extensions.Options;
using Shield.Application.Ingestion;

namespace Shield.Worker.Sync;

public class Worker(
    SyncTleGroupsUseCase syncTleGroups,
    IOptions<TleSyncOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var syncOptions = options.Value;
        if (syncOptions.Groups.Length == 0)
        {
            throw new InvalidOperationException("Configure at least one group in TleSync:Groups.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                logger.LogInformation("Starting TLE sync for {GroupCount} groups.", syncOptions.Groups.Length);

                var result = await syncTleGroups.ExecuteAsync(syncOptions.Groups, stoppingToken);

                logger.LogInformation(
                    "TLE sync finished. groups_synced={GroupsSynced} groups_skipped={GroupsSkipped} tles_synced={TlesSynced}",
                    result.GroupsSynced,
                    result.GroupsSkipped,
                    result.TlesSynced);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "TLE sync failed.");
            }

            await Task.Delay(syncOptions.Interval, stoppingToken);
        }
    }
}
