using Shield.Domain.Analysis;

namespace Shield.Api.Contracts;

public sealed record AnalysisTargetResponse
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public DateTime EpochUtc { get; init; }
    public double InclinationDeg { get; init; }
    public double Eccentricity { get; init; }
    public double MeanMotionRevPerDay { get; init; }
    public double RaanDeg { get; init; }
    public double ArgumentOfPerigeeDeg { get; init; }
    public double MeanAnomalyDeg { get; init; }
    public DateTime CreatedAt { get; init; }

    public static AnalysisTargetResponse FromTarget(AnalysisTarget target)
    {
        return new AnalysisTargetResponse
        {
            Id = target.Id,
            Name = target.Name,
            EpochUtc = target.EpochUtc,
            InclinationDeg = target.InclinationDeg,
            Eccentricity = target.Eccentricity,
            MeanMotionRevPerDay = target.MeanMotionRevPerDay,
            RaanDeg = target.RaanDeg,
            ArgumentOfPerigeeDeg = target.ArgumentOfPerigeeDeg,
            MeanAnomalyDeg = target.MeanAnomalyDeg,
            CreatedAt = target.CreatedAt
        };
    }
}
