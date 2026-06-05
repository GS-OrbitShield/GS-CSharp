namespace Shield.Application.Ingestion;

public sealed record TleSyncOptions
{
    public string[] Groups { get; init; } = [];
    public TimeSpan Interval { get; init; } = TimeSpan.FromHours(6);
}
