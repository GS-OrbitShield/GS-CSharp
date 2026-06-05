using Shield.Domain.Catalog;

namespace Shield.Application.OrbitalAnalysis;

public sealed record CloseApproach
{
    public required Tle Candidate { get; init; }
    public DateTime Time { get; init; }
    public double DistanceKm { get; init; }
}
