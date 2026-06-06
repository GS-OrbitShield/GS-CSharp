using Microsoft.Data.Sqlite;
using Shield.Domain.Analysis;

namespace Shield.Infrastructure.Persistence;

public sealed class AnalysisAlertRepository(SqliteConnectionFactory connectionFactory) : IAnalysisAlertRepository
{
    public async Task ReplaceForTargetAsync(
        Guid targetId,
        IReadOnlyCollection<AnalysisAlert> alerts,
        CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var delete = connection.CreateCommand())
        {
            delete.Transaction = (SqliteTransaction)transaction;
            delete.CommandText = """
DELETE FROM analysis_alert_simulation_points
WHERE alert_id IN (
    SELECT id FROM analysis_alerts WHERE target_id = $target_id
);

DELETE FROM analysis_alerts WHERE target_id = $target_id;
""";
            delete.Parameters.AddWithValue("$target_id", targetId.ToString());
            await delete.ExecuteNonQueryAsync(cancellationToken);
        }

        foreach (var alert in alerts)
        {
            await using var insert = connection.CreateCommand();
            insert.Transaction = (SqliteTransaction)transaction;
            insert.CommandText = """
INSERT INTO analysis_alerts (
    id,
    target_id,
    target_name,
    candidate_group,
    candidate_norad_id,
    candidate_name,
    distance_km,
    approach_time,
    severity,
    created_at
)
VALUES (
    $id,
    $target_id,
    $target_name,
    $candidate_group,
    $candidate_norad_id,
    $candidate_name,
    $distance_km,
    $approach_time,
    $severity,
    $created_at
);
""";
            AddParameters(insert, alert);
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<AnalysisAlert?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT
    id,
    target_id,
    target_name,
    candidate_group,
    candidate_norad_id,
    candidate_name,
    distance_km,
    approach_time,
    severity,
    created_at
FROM analysis_alerts
WHERE id = $id;
""";
        command.Parameters.AddWithValue("$id", id.ToString());

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadAlert(reader) : null;
    }

    public async Task<IReadOnlyCollection<AnalysisAlert>> ListAsync(CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT
    id,
    target_id,
    target_name,
    candidate_group,
    candidate_norad_id,
    candidate_name,
    distance_km,
    approach_time,
    severity,
    created_at
FROM analysis_alerts
ORDER BY distance_km ASC;
""";

        var alerts = new List<AnalysisAlert>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            alerts.Add(ReadAlert(reader));
        }

        return alerts;
    }

    private static void AddParameters(SqliteCommand command, AnalysisAlert alert)
    {
        command.Parameters.AddWithValue("$id", alert.Id.ToString());
        command.Parameters.AddWithValue("$target_id", alert.TargetId.ToString());
        command.Parameters.AddWithValue("$target_name", alert.TargetName);
        command.Parameters.AddWithValue("$candidate_group", alert.CandidateGroup);
        command.Parameters.AddWithValue("$candidate_norad_id", alert.CandidateNoradId);
        command.Parameters.AddWithValue("$candidate_name", alert.CandidateName);
        command.Parameters.AddWithValue("$distance_km", alert.DistanceKm);
        command.Parameters.AddWithValue("$approach_time", alert.ApproachTime.ToUniversalTime().ToString("O"));
        command.Parameters.AddWithValue("$severity", alert.Severity.ToString());
        command.Parameters.AddWithValue("$created_at", alert.CreatedAt.ToUniversalTime().ToString("O"));
    }

    private static AnalysisAlert ReadAlert(SqliteDataReader reader)
    {
        return new AnalysisAlert
        {
            Id = Guid.Parse(reader.GetString(0)),
            TargetId = Guid.Parse(reader.GetString(1)),
            TargetName = reader.GetString(2),
            CandidateGroup = reader.GetString(3),
            CandidateNoradId = reader.GetString(4),
            CandidateName = reader.GetString(5),
            DistanceKm = reader.GetDouble(6),
            ApproachTime = DateTime.Parse(reader.GetString(7)).ToUniversalTime(),
            Severity = Enum.Parse<AlertSeverity>(reader.GetString(8)),
            CreatedAt = DateTime.Parse(reader.GetString(9)).ToUniversalTime()
        };
    }
}
