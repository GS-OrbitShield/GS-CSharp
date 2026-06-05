namespace Shield.Application.OrbitalAnalysis;

public sealed record RiskAnalysisOptions
{
    public string[] CandidateGroups { get; init; } = [];
    public double MaxMeanMotionDelta { get; init; } = 0.2;
    public double MaxInclinationDelta { get; init; } = 2;
    public int MaxResults { get; init; } = 5;
    public int MaxDegreeOfParallelism { get; init; } = 4;
    public TimeSpan Window { get; init; } = TimeSpan.FromHours(12);
    public TimeSpan Step { get; init; } = TimeSpan.FromMinutes(1);
    public TimeSpan Interval { get; init; } = TimeSpan.FromHours(2);
    public double CriticalDistanceKm { get; init; } = 10;
    public double HighDistanceKm { get; init; } = 50;
    public double MediumDistanceKm { get; init; } = 100;
    public double LowDistanceKm { get; init; } = 250;
}
