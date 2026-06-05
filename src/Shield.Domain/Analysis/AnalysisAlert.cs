namespace Shield.Domain.Analysis;

public sealed record AnalysisAlert
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid TargetId { get; init; }
    public required string TargetName { get; init; }
    public required string CandidateGroup { get; init; }
    public required string CandidateNoradId { get; init; }
    public required string CandidateName { get; init; }
    public double DistanceKm { get; init; }
    public DateTime ApproachTime { get; init; }
    public AlertSeverity Severity { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
