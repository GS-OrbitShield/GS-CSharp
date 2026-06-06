using Microsoft.Data.Sqlite;
using Shield.Domain.Analysis;

namespace Shield.Infrastructure.Persistence;

public sealed class AnalysisTargetRepository(SqliteConnectionFactory connectionFactory) : IAnalysisTargetRepository
{
    public async Task AddAsync(AnalysisTarget target, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
INSERT INTO analysis_targets (
    id,
    name,
    epoch_utc,
    inclination_deg,
    eccentricity,
    mean_motion_rev_per_day,
    raan_deg,
    argument_of_perigee_deg,
    mean_anomaly_deg,
    created_at
)
VALUES (
    $id,
    $name,
    $epoch_utc,
    $inclination_deg,
    $eccentricity,
    $mean_motion_rev_per_day,
    $raan_deg,
    $argument_of_perigee_deg,
    $mean_anomaly_deg,
    $created_at
);
""";
        AddParameters(command, target);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<AnalysisTarget>> ListAsync(CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT
    id,
    name,
    epoch_utc,
    inclination_deg,
    eccentricity,
    mean_motion_rev_per_day,
    raan_deg,
    argument_of_perigee_deg,
    mean_anomaly_deg,
    created_at
FROM analysis_targets
ORDER BY created_at DESC;
""";

        var targets = new List<AnalysisTarget>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            targets.Add(ReadTarget(reader));
        }

        return targets;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var deleteAlerts = connection.CreateCommand())
        {
            deleteAlerts.Transaction = (SqliteTransaction)transaction;
            deleteAlerts.CommandText = """
DELETE FROM analysis_alert_simulation_points
WHERE alert_id IN (
    SELECT id FROM analysis_alerts WHERE target_id = $id
);

DELETE FROM analysis_alerts WHERE target_id = $id;
""";
            deleteAlerts.Parameters.AddWithValue("$id", id.ToString());
            await deleteAlerts.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var deleteTarget = connection.CreateCommand())
        {
            deleteTarget.Transaction = (SqliteTransaction)transaction;
            deleteTarget.CommandText = "DELETE FROM analysis_targets WHERE id = $id;";
            deleteTarget.Parameters.AddWithValue("$id", id.ToString());
            await deleteTarget.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static void AddParameters(SqliteCommand command, AnalysisTarget target)
    {
        command.Parameters.AddWithValue("$id", target.Id.ToString());
        command.Parameters.AddWithValue("$name", target.Name);
        command.Parameters.AddWithValue("$epoch_utc", target.EpochUtc.ToUniversalTime().ToString("O"));
        command.Parameters.AddWithValue("$inclination_deg", target.InclinationDeg);
        command.Parameters.AddWithValue("$eccentricity", target.Eccentricity);
        command.Parameters.AddWithValue("$mean_motion_rev_per_day", target.MeanMotionRevPerDay);
        command.Parameters.AddWithValue("$raan_deg", target.RaanDeg);
        command.Parameters.AddWithValue("$argument_of_perigee_deg", target.ArgumentOfPerigeeDeg);
        command.Parameters.AddWithValue("$mean_anomaly_deg", target.MeanAnomalyDeg);
        command.Parameters.AddWithValue("$created_at", target.CreatedAt.ToUniversalTime().ToString("O"));
    }

    private static AnalysisTarget ReadTarget(SqliteDataReader reader)
    {
        return new AnalysisTarget
        {
            Id = Guid.Parse(reader.GetString(0)),
            Name = reader.GetString(1),
            EpochUtc = DateTime.Parse(reader.GetString(2)).ToUniversalTime(),
            InclinationDeg = reader.GetDouble(3),
            Eccentricity = reader.GetDouble(4),
            MeanMotionRevPerDay = reader.GetDouble(5),
            RaanDeg = reader.GetDouble(6),
            ArgumentOfPerigeeDeg = reader.GetDouble(7),
            MeanAnomalyDeg = reader.GetDouble(8),
            CreatedAt = DateTime.Parse(reader.GetString(9)).ToUniversalTime()
        };
    }
}
