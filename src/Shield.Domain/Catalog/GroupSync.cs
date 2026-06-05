namespace Shield.Domain.Catalog;

public sealed record GroupSync
{
    public required string Group { get; init; }
    public DateTime SyncedAt { get; init; }
    public int TleCount { get; init; }
    public string LastError { get; init; } = string.Empty;
    public bool LastSuccess { get; init; }
}
