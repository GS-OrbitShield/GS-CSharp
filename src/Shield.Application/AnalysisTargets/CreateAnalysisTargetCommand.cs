namespace Shield.Application.AnalysisTargets;

public sealed record CreateAnalysisTargetCommand
{
    public required string Name { get; init; }
    public DateTime EpochUtc { get; init; }
    public double InclinationDeg { get; init; }
    public double Eccentricity { get; init; }
    public double MeanMotionRevPerDay { get; init; }
    public double RaanDeg { get; init; }
    public double ArgumentOfPerigeeDeg { get; init; }
    public double MeanAnomalyDeg { get; init; }
}
