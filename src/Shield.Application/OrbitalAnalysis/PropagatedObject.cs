using Shield.Application.Propagation;
using Shield.Domain.Catalog;

namespace Shield.Application.OrbitalAnalysis;

public sealed record PropagatedObject
{
    public required Tle Tle { get; init; }
    public required IReadOnlyList<OrbitState> States { get; init; }
}
