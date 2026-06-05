using Microsoft.Data.Sqlite;
using Shield.Domain.Catalog;

namespace Shield.Infrastructure.Persistence;

public sealed class TleRepository(SqliteConnectionFactory connectionFactory) : ITleRepository
{
    public async Task UpsertManyAsync(IReadOnlyCollection<Tle> tles, CancellationToken cancellationToken)
    {
        if (tles.Count == 0)
        {
            return;
        }

        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        foreach (var tle in tles)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = (SqliteTransaction)transaction;
            command.CommandText = """
INSERT INTO tles (
    group_name,
    norad_id,
    name,
    line1,
    line2,
    inclination,
    eccentricity,
    mean_motion
)
VALUES (
    $group_name,
    $norad_id,
    $name,
    $line1,
    $line2,
    $inclination,
    $eccentricity,
    $mean_motion
)
ON CONFLICT(group_name, norad_id) DO UPDATE SET
    name = excluded.name,
    line1 = excluded.line1,
    line2 = excluded.line2,
    inclination = excluded.inclination,
    eccentricity = excluded.eccentricity,
    mean_motion = excluded.mean_motion;
""";
            AddTleParameters(command, tle);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<Tle?> GetByNoradIdAsync(string group, string noradId, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT group_name, norad_id, name, line1, line2, inclination, eccentricity, mean_motion
FROM tles
WHERE group_name = $group_name AND norad_id = $norad_id;
""";
        command.Parameters.AddWithValue("$group_name", group);
        command.Parameters.AddWithValue("$norad_id", noradId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadTle(reader) : null;
    }

    public async Task<IReadOnlyCollection<Tle>> ListByGroupAsync(string group, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT group_name, norad_id, name, line1, line2, inclination, eccentricity, mean_motion
FROM tles
WHERE group_name = $group_name
ORDER BY norad_id;
""";
        command.Parameters.AddWithValue("$group_name", group);

        var tles = new List<Tle>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            tles.Add(ReadTle(reader));
        }

        return tles;
    }

    private static void AddTleParameters(SqliteCommand command, Tle tle)
    {
        command.Parameters.AddWithValue("$group_name", tle.Group);
        command.Parameters.AddWithValue("$norad_id", tle.NoradId);
        command.Parameters.AddWithValue("$name", tle.Name);
        command.Parameters.AddWithValue("$line1", tle.Line1);
        command.Parameters.AddWithValue("$line2", tle.Line2);
        command.Parameters.AddWithValue("$inclination", tle.Inclination);
        command.Parameters.AddWithValue("$eccentricity", tle.Eccentricity);
        command.Parameters.AddWithValue("$mean_motion", tle.MeanMotion);
    }

    private static Tle ReadTle(SqliteDataReader reader)
    {
        return new Tle
        {
            Group = reader.GetString(0),
            NoradId = reader.GetString(1),
            Name = reader.GetString(2),
            Line1 = reader.GetString(3),
            Line2 = reader.GetString(4),
            Inclination = reader.GetDouble(5),
            Eccentricity = reader.GetDouble(6),
            MeanMotion = reader.GetDouble(7)
        };
    }
}
