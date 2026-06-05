namespace Shield.Application.OrbitalAnalysis;

public sealed record RiskAnalysisResult
{
    public required string TargetGroup { get; init; }
    public required string TargetNoradId { get; init; }
    public int CandidatesSelected { get; init; }
    public int CandidatesPropagated { get; init; }
    public required IReadOnlyCollection<CloseApproach> CloseApproaches { get; init; }
}
