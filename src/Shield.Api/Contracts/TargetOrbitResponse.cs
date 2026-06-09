using Shield.Application.Propagation;
using Shield.Domain.Analysis;

namespace Shield.Api.Contracts;

public sealed record TargetOrbitResponse
{
    public Guid TargetId { get; init; }
    public required string TargetName { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public required IReadOnlyCollection<TargetOrbitPointResponse> Points { get; init; }

    public static TargetOrbitResponse FromStates(
        AnalysisTarget target,
        DateTime startTime,
        DateTime endTime,
        IReadOnlyCollection<OrbitState> states)
    {
        return new TargetOrbitResponse
        {
            TargetId = target.Id,
            TargetName = target.Name,
            StartTime = startTime,
            EndTime = endTime,
            Points = states.Select(TargetOrbitPointResponse.FromState).ToArray()
        };
    }
}

public sealed record TargetOrbitPointResponse
{
    public DateTime Time { get; init; }
    public required EciPointResponse EciKm { get; init; }
    public required GeoPointResponse Geo { get; init; }

    public static TargetOrbitPointResponse FromState(OrbitState state)
    {
        var geo = GeoPointFromEci(state);

        return new TargetOrbitPointResponse
        {
            Time = state.Time,
            EciKm = new EciPointResponse
            {
                X = state.PositionX,
                Y = state.PositionY,
                Z = state.PositionZ
            },
            Geo = geo
        };
    }

    private static GeoPointResponse GeoPointFromEci(OrbitState state)
    {
        var x = state.PositionX;
        var y = state.PositionY;
        var z = state.PositionZ;
        var radius = Math.Sqrt(x * x + y * y + z * z);

        if (radius == 0)
        {
            return new GeoPointResponse();
        }

        var latitude = Math.Asin(z / radius) * 180 / Math.PI;
        var longitude = Math.Atan2(y, x) * 180 / Math.PI;
        var altitude = radius - 6371;

        return new GeoPointResponse
        {
            LatitudeDeg = latitude,
            LongitudeDeg = NormalizeLongitude(longitude),
            AltitudeKm = altitude
        };
    }

    private static double NormalizeLongitude(double longitude)
    {
        var normalized = ((longitude + 180) % 360 + 360) % 360 - 180;
        return normalized == -180 ? 180 : normalized;
    }
}
