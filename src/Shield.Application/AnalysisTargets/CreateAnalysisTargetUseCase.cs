using Shield.Application.OrbitalAnalysis;
using Shield.Domain.Analysis;

namespace Shield.Application.AnalysisTargets;

public sealed class CreateAnalysisTargetUseCase(
    IAnalysisTargetRepository targetRepository,
    SyntheticTleFactory syntheticTleFactory)
{
    public async Task<AnalysisTarget> ExecuteAsync(
        CreateAnalysisTargetCommand command,
        CancellationToken cancellationToken)
    {
        var target = new AnalysisTarget
        {
            Name = command.Name.Trim(),
            EpochUtc = command.EpochUtc,
            InclinationDeg = command.InclinationDeg,
            Eccentricity = command.Eccentricity,
            MeanMotionRevPerDay = command.MeanMotionRevPerDay,
            RaanDeg = command.RaanDeg,
            ArgumentOfPerigeeDeg = command.ArgumentOfPerigeeDeg,
            MeanAnomalyDeg = command.MeanAnomalyDeg,
            CreatedAt = DateTime.UtcNow
        };

        syntheticTleFactory.Create(new SyntheticTargetOptions
        {
            Name = target.Name,
            EpochUtc = target.EpochUtc,
            InclinationDeg = target.InclinationDeg,
            Eccentricity = target.Eccentricity,
            MeanMotionRevPerDay = target.MeanMotionRevPerDay,
            RaanDeg = target.RaanDeg,
            ArgumentOfPerigeeDeg = target.ArgumentOfPerigeeDeg,
            MeanAnomalyDeg = target.MeanAnomalyDeg
        });

        await targetRepository.AddAsync(target, cancellationToken);

        return target;
    }
}
