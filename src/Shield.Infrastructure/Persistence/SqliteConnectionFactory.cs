using Microsoft.Data.Sqlite;

namespace Shield.Infrastructure.Persistence;

public sealed class SqliteConnectionFactory(DatabaseOptions options)
{
    public SqliteConnection CreateConnection()
    {
        return new SqliteConnection(options.ConnectionString);
    }
}
