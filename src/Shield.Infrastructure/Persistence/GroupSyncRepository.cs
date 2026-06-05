using Microsoft.Data.Sqlite;
using Shield.Domain.Catalog;

namespace Shield.Infrastructure.Persistence;

public sealed class GroupSyncRepository(SqliteConnectionFactory connectionFactory) : IGroupSyncRepository
{
    public async Task SaveAsync(GroupSync groupSync, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
INSERT INTO group_syncs (
    group_name,
    synced_at,
    tle_count,
    last_error,
    last_success
)
VALUES (
    $group_name,
    $synced_at,
    $tle_count,
    $last_error,
    $last_success
)
ON CONFLICT(group_name) DO UPDATE SET
    synced_at = excluded.synced_at,
    tle_count = excluded.tle_count,
    last_error = excluded.last_error,
    last_success = excluded.last_success;
""";
        command.Parameters.AddWithValue("$group_name", groupSync.Group);
        command.Parameters.AddWithValue("$synced_at", groupSync.SyncedAt.ToString("O"));
        command.Parameters.AddWithValue("$tle_count", groupSync.TleCount);
        command.Parameters.AddWithValue("$last_error", groupSync.LastError);
        command.Parameters.AddWithValue("$last_success", groupSync.LastSuccess ? 1 : 0);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
