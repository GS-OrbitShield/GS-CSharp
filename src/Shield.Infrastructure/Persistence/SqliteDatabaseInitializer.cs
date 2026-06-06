using Microsoft.Data.Sqlite;

namespace Shield.Infrastructure.Persistence;

public sealed class SqliteDatabaseInitializer(SqliteConnectionFactory connectionFactory, DatabaseOptions options)
{
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        EnsureDatabaseDirectory();

        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await ExecuteAsync(connection, "PRAGMA journal_mode=WAL;", cancellationToken);
        await ExecuteAsync(connection, "PRAGMA busy_timeout=5000;", cancellationToken);
        await ExecuteAsync(connection, Schema, cancellationToken);
    }

    private void EnsureDatabaseDirectory()
    {
        var builder = new SqliteConnectionStringBuilder(options.ConnectionString);
        var dataSource = builder.DataSource;

        if (string.IsNullOrWhiteSpace(dataSource) || dataSource.Equals(":memory:", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(dataSource));
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private static async Task ExecuteAsync(
        SqliteConnection connection,
        string commandText,
        CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = commandText;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private const string Schema = """
CREATE TABLE IF NOT EXISTS tles (
    group_name TEXT NOT NULL,
    norad_id TEXT NOT NULL,
    name TEXT NOT NULL,
    line1 TEXT NOT NULL,
    line2 TEXT NOT NULL,
    inclination REAL NOT NULL,
    eccentricity REAL NOT NULL,
    mean_motion REAL NOT NULL,
    PRIMARY KEY (group_name, norad_id)
);

CREATE TABLE IF NOT EXISTS group_syncs (
    group_name TEXT PRIMARY KEY,
    synced_at TEXT NOT NULL,
    tle_count INTEGER NOT NULL,
    last_error TEXT NOT NULL,
    last_success INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS analysis_targets (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    epoch_utc TEXT NOT NULL,
    inclination_deg REAL NOT NULL,
    eccentricity REAL NOT NULL,
    mean_motion_rev_per_day REAL NOT NULL,
    raan_deg REAL NOT NULL,
    argument_of_perigee_deg REAL NOT NULL,
    mean_anomaly_deg REAL NOT NULL,
    created_at TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS analysis_alerts (
    id TEXT PRIMARY KEY,
    target_id TEXT NOT NULL,
    target_name TEXT NOT NULL,
    candidate_group TEXT NOT NULL,
    candidate_norad_id TEXT NOT NULL,
    candidate_name TEXT NOT NULL,
    distance_km REAL NOT NULL,
    approach_time TEXT NOT NULL,
    severity TEXT NOT NULL,
    created_at TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS analysis_alert_simulation_points (
    id TEXT PRIMARY KEY,
    alert_id TEXT NOT NULL,
    time TEXT NOT NULL,
    distance_km REAL NOT NULL,
    target_position_x_km REAL NOT NULL,
    target_position_y_km REAL NOT NULL,
    target_position_z_km REAL NOT NULL,
    target_latitude_deg REAL NOT NULL,
    target_longitude_deg REAL NOT NULL,
    target_altitude_km REAL NOT NULL,
    candidate_position_x_km REAL NOT NULL,
    candidate_position_y_km REAL NOT NULL,
    candidate_position_z_km REAL NOT NULL,
    candidate_latitude_deg REAL NOT NULL,
    candidate_longitude_deg REAL NOT NULL,
    candidate_altitude_km REAL NOT NULL
);

CREATE TABLE IF NOT EXISTS webhooks (
    id TEXT PRIMARY KEY,
    name TEXT NOT NULL,
    url TEXT NOT NULL,
    created_at TEXT NOT NULL
);
""";
}
