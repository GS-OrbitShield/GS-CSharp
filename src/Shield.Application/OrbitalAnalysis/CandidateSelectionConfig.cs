namespace Shield.Application.OrbitalAnalysis;

public sealed record CandidateSelectionConfig
{
    public string[] Groups { get; init; } = [];
    public double MaxMeanMotionDelta { get; init; } = 0.2;
    public double MaxInclinationDelta { get; init; } = 2;
}
