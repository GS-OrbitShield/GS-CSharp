namespace Shield.Application.Ingestion;

public sealed record SyncTleGroupsResult
{
    public int GroupsSynced { get; init; }
    public int GroupsSkipped { get; init; }
    public int TlesSynced { get; init; }
}
