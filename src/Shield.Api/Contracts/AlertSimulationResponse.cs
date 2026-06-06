using Shield.Domain.Analysis;

namespace Shield.Api.Contracts;

public sealed record AlertSimulationResponse
{
    public Guid AlertId { get; init; }
    public Guid TargetId { get; init; }
    public required string TargetName { get; init; }
    public required string CandidateName { get; init; }
    public required string CandidateGroup { get; init; }
    public required string CandidateNoradId { get; init; }
    public DateTime ApproachTime { get; init; }
    public double ClosestDistanceKm { get; init; }
    public required string Severity { get; init; }
    public required IReadOnlyCollection<AlertSimulationPointResponse> Points { get; init; }

    public static AlertSimulationResponse FromAlert(
        AnalysisAlert alert,
        IReadOnlyCollection<AnalysisAlertSimulationPoint> points)
    {
        return new AlertSimulationResponse
        {
            AlertId = alert.Id,
            TargetId = alert.TargetId,
            TargetName = alert.TargetName,
            CandidateName = alert.CandidateName,
            CandidateGroup = alert.CandidateGroup,
            CandidateNoradId = alert.CandidateNoradId,
            ApproachTime = alert.ApproachTime,
            ClosestDistanceKm = alert.DistanceKm,
            Severity = alert.Severity.ToString(),
            Points = points.Select(AlertSimulationPointResponse.FromPoint).ToArray()
        };
    }
}

public sealed record AlertSimulationPointResponse
{
    public DateTime Time { get; init; }
    public double DistanceKm { get; init; }
    public required SimulationObjectPointResponse Target { get; init; }
    public required SimulationObjectPointResponse Candidate { get; init; }

    public static AlertSimulationPointResponse FromPoint(AnalysisAlertSimulationPoint point)
    {
        return new AlertSimulationPointResponse
        {
            Time = point.Time,
            DistanceKm = point.DistanceKm,
            Target = new SimulationObjectPointResponse
            {
                EciKm = new EciPointResponse
                {
                    X = point.TargetPositionXKm,
                    Y = point.TargetPositionYKm,
                    Z = point.TargetPositionZKm
                },
                Geo = new GeoPointResponse
                {
                    LatitudeDeg = point.TargetLatitudeDeg,
                    LongitudeDeg = point.TargetLongitudeDeg,
                    AltitudeKm = point.TargetAltitudeKm
                }
            },
            Candidate = new SimulationObjectPointResponse
            {
                EciKm = new EciPointResponse
                {
                    X = point.CandidatePositionXKm,
                    Y = point.CandidatePositionYKm,
                    Z = point.CandidatePositionZKm
                },
                Geo = new GeoPointResponse
                {
                    LatitudeDeg = point.CandidateLatitudeDeg,
                    LongitudeDeg = point.CandidateLongitudeDeg,
                    AltitudeKm = point.CandidateAltitudeKm
                }
            }
        };
    }
}

public sealed record SimulationObjectPointResponse
{
    public required EciPointResponse EciKm { get; init; }
    public required GeoPointResponse Geo { get; init; }
}

public sealed record EciPointResponse
{
    public double X { get; init; }
    public double Y { get; init; }
    public double Z { get; init; }
}

public sealed record GeoPointResponse
{
    public double LatitudeDeg { get; init; }
    public double LongitudeDeg { get; init; }
    public double AltitudeKm { get; init; }
}
