using Microsoft.Data.Sqlite;
using Shield.Domain.Analysis;

namespace Shield.Infrastructure.Persistence;

public sealed class AnalysisAlertSimulationRepository(SqliteConnectionFactory connectionFactory)
    : IAnalysisAlertSimulationRepository
{
    public async Task AddManyAsync(
        Guid alertId,
        IReadOnlyCollection<AnalysisAlertSimulationPoint> points,
        CancellationToken cancellationToken)
    {
        if (points.Count == 0)
        {
            return;
        }

        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        foreach (var point in points)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = (SqliteTransaction)transaction;
            command.CommandText = """
INSERT INTO analysis_alert_simulation_points (
    id,
    alert_id,
    time,
    distance_km,
    target_position_x_km,
    target_position_y_km,
    target_position_z_km,
    target_latitude_deg,
    target_longitude_deg,
    target_altitude_km,
    candidate_position_x_km,
    candidate_position_y_km,
    candidate_position_z_km,
    candidate_latitude_deg,
    candidate_longitude_deg,
    candidate_altitude_km
)
VALUES (
    $id,
    $alert_id,
    $time,
    $distance_km,
    $target_position_x_km,
    $target_position_y_km,
    $target_position_z_km,
    $target_latitude_deg,
    $target_longitude_deg,
    $target_altitude_km,
    $candidate_position_x_km,
    $candidate_position_y_km,
    $candidate_position_z_km,
    $candidate_latitude_deg,
    $candidate_longitude_deg,
    $candidate_altitude_km
);
""";
            AddParameters(command, point with { AlertId = alertId });
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<AnalysisAlertSimulationPoint>> ListByAlertAsync(
        Guid alertId,
        CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT
    id,
    alert_id,
    time,
    distance_km,
    target_position_x_km,
    target_position_y_km,
    target_position_z_km,
    target_latitude_deg,
    target_longitude_deg,
    target_altitude_km,
    candidate_position_x_km,
    candidate_position_y_km,
    candidate_position_z_km,
    candidate_latitude_deg,
    candidate_longitude_deg,
    candidate_altitude_km
FROM analysis_alert_simulation_points
WHERE alert_id = $alert_id
ORDER BY time ASC;
""";
        command.Parameters.AddWithValue("$alert_id", alertId.ToString());

        var points = new List<AnalysisAlertSimulationPoint>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            points.Add(ReadPoint(reader));
        }

        return points;
    }

    private static void AddParameters(SqliteCommand command, AnalysisAlertSimulationPoint point)
    {
        command.Parameters.AddWithValue("$id", point.Id.ToString());
        command.Parameters.AddWithValue("$alert_id", point.AlertId.ToString());
        command.Parameters.AddWithValue("$time", point.Time.ToUniversalTime().ToString("O"));
        command.Parameters.AddWithValue("$distance_km", point.DistanceKm);
        command.Parameters.AddWithValue("$target_position_x_km", point.TargetPositionXKm);
        command.Parameters.AddWithValue("$target_position_y_km", point.TargetPositionYKm);
        command.Parameters.AddWithValue("$target_position_z_km", point.TargetPositionZKm);
        command.Parameters.AddWithValue("$target_latitude_deg", point.TargetLatitudeDeg);
        command.Parameters.AddWithValue("$target_longitude_deg", point.TargetLongitudeDeg);
        command.Parameters.AddWithValue("$target_altitude_km", point.TargetAltitudeKm);
        command.Parameters.AddWithValue("$candidate_position_x_km", point.CandidatePositionXKm);
        command.Parameters.AddWithValue("$candidate_position_y_km", point.CandidatePositionYKm);
        command.Parameters.AddWithValue("$candidate_position_z_km", point.CandidatePositionZKm);
        command.Parameters.AddWithValue("$candidate_latitude_deg", point.CandidateLatitudeDeg);
        command.Parameters.AddWithValue("$candidate_longitude_deg", point.CandidateLongitudeDeg);
        command.Parameters.AddWithValue("$candidate_altitude_km", point.CandidateAltitudeKm);
    }

    private static AnalysisAlertSimulationPoint ReadPoint(SqliteDataReader reader)
    {
        return new AnalysisAlertSimulationPoint
        {
            Id = Guid.Parse(reader.GetString(0)),
            AlertId = Guid.Parse(reader.GetString(1)),
            Time = DateTime.Parse(reader.GetString(2)).ToUniversalTime(),
            DistanceKm = reader.GetDouble(3),
            TargetPositionXKm = reader.GetDouble(4),
            TargetPositionYKm = reader.GetDouble(5),
            TargetPositionZKm = reader.GetDouble(6),
            TargetLatitudeDeg = reader.GetDouble(7),
            TargetLongitudeDeg = reader.GetDouble(8),
            TargetAltitudeKm = reader.GetDouble(9),
            CandidatePositionXKm = reader.GetDouble(10),
            CandidatePositionYKm = reader.GetDouble(11),
            CandidatePositionZKm = reader.GetDouble(12),
            CandidateLatitudeDeg = reader.GetDouble(13),
            CandidateLongitudeDeg = reader.GetDouble(14),
            CandidateAltitudeKm = reader.GetDouble(15)
        };
    }
}
