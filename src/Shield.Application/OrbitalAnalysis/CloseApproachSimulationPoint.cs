using Shield.Application.Propagation;

namespace Shield.Application.OrbitalAnalysis;

public sealed record CloseApproachSimulationPoint
{
    public required OrbitState TargetState { get; init; }
    public required OrbitState CandidateState { get; init; }
    public double DistanceKm { get; init; }
}
