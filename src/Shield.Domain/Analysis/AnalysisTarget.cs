namespace Shield.Domain.Analysis;

public sealed record AnalysisTarget
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public DateTime EpochUtc { get; init; }
    public double InclinationDeg { get; init; }
    public double Eccentricity { get; init; }
    public double MeanMotionRevPerDay { get; init; }
    public double RaanDeg { get; init; }
    public double ArgumentOfPerigeeDeg { get; init; }
    public double MeanAnomalyDeg { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
