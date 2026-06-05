namespace Shield.Application.OrbitalAnalysis;

public sealed record SyntheticTargetOptions
{
    public string Name { get; init; } = "Synthetic Target";
    public DateTime EpochUtc { get; init; } = DateTime.UtcNow;
    public double InclinationDeg { get; init; }
    public double Eccentricity { get; init; }
    public double MeanMotionRevPerDay { get; init; }
    public double RaanDeg { get; init; }
    public double ArgumentOfPerigeeDeg { get; init; }
    public double MeanAnomalyDeg { get; init; }
}
