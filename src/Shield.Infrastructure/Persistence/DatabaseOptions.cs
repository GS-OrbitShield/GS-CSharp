namespace Shield.Infrastructure.Persistence;

public sealed record DatabaseOptions
{
    public string ConnectionString { get; init; } = "Data Source=data/shield.db";
}
