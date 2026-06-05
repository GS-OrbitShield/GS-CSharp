namespace Shield.Application.OrbitalAnalysis;

public record RiskAnalysisRequest
{
    public SyntheticTargetOptions Target { get; init; } = new();
    public string[] CandidateGroups { get; init; } = [];
    public double MaxMeanMotionDelta { get; init; } = 0.2;
    public double MaxInclinationDelta { get; init; } = 2;
    public int MaxResults { get; init; } = 5;
    public int MaxDegreeOfParallelism { get; init; } = 4;
    public TimeSpan Window { get; init; } = TimeSpan.FromHours(12);
    public TimeSpan Step { get; init; } = TimeSpan.FromMinutes(1);
}
