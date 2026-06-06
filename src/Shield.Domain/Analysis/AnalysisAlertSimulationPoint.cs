namespace Shield.Domain.Analysis;

public sealed record AnalysisAlertSimulationPoint
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid AlertId { get; init; }
    public DateTime Time { get; init; }
    public double DistanceKm { get; init; }

    public double TargetPositionXKm { get; init; }
    public double TargetPositionYKm { get; init; }
    public double TargetPositionZKm { get; init; }
    public double TargetLatitudeDeg { get; init; }
    public double TargetLongitudeDeg { get; init; }
    public double TargetAltitudeKm { get; init; }

    public double CandidatePositionXKm { get; init; }
    public double CandidatePositionYKm { get; init; }
    public double CandidatePositionZKm { get; init; }
    public double CandidateLatitudeDeg { get; init; }
    public double CandidateLongitudeDeg { get; init; }
    public double CandidateAltitudeKm { get; init; }
}
