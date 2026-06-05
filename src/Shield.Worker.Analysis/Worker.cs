using Microsoft.Extensions.Options;
using Shield.Application.OrbitalAnalysis;
using Shield.Domain.Analysis;

namespace Shield.Worker.Analysis;

public class Worker(
    AnalyzeRiskUseCase analyzeRisk,
    IAnalysisTargetRepository targetRepository,
    IOptions<RiskAnalysisOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var analysisOptions = options.Value;
        if (analysisOptions.CandidateGroups.Length == 0)
        {
            throw new InvalidOperationException("Configure at least one group in RiskAnalysis:CandidateGroups.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var targets = await targetRepository.ListAsync(stoppingToken);
                if (targets.Count == 0)
                {
                    logger.LogInformation(
                        "No analysis targets registered. Waiting for the next cycle.");
                }

                foreach (var target in targets)
                {
                    logger.LogInformation(
                        "Starting risk analysis target={TargetName} id={TargetId}.",
                        target.Name,
                        target.Id);

                    var result = await analyzeRisk.ExecuteAsync(ToRequest(target, analysisOptions), stoppingToken);

                    logger.LogInformation(
                        "Risk analysis finished target={TargetName} id={TargetId} candidates_selected={CandidatesSelected} candidates_propagated={CandidatesPropagated}",
                        target.Name,
                        target.Id,
                        result.CandidatesSelected,
                        result.CandidatesPropagated);

                    foreach (var approach in result.CloseApproaches)
                    {
                        logger.LogInformation(
                            "close-approach target={TargetName} candidate={Group}/{NoradId} distance_km={DistanceKm:F3} time={Time:O}",
                            target.Name,
                            approach.Candidate.Group,
                            approach.Candidate.NoradId,
                            approach.DistanceKm,
                            approach.Time);
                    }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Risk analysis failed.");
            }

            await Task.Delay(analysisOptions.Interval, stoppingToken);
        }
    }

    private static RiskAnalysisRequest ToRequest(AnalysisTarget target, RiskAnalysisOptions options)
    {
        return new RiskAnalysisRequest
        {
            Target = new SyntheticTargetOptions
            {
                Name = target.Name,
                EpochUtc = target.EpochUtc,
                InclinationDeg = target.InclinationDeg,
                Eccentricity = target.Eccentricity,
                MeanMotionRevPerDay = target.MeanMotionRevPerDay,
                RaanDeg = target.RaanDeg,
                ArgumentOfPerigeeDeg = target.ArgumentOfPerigeeDeg,
                MeanAnomalyDeg = target.MeanAnomalyDeg
            },
            CandidateGroups = options.CandidateGroups,
            MaxMeanMotionDelta = options.MaxMeanMotionDelta,
            MaxInclinationDelta = options.MaxInclinationDelta,
            MaxResults = options.MaxResults,
            MaxDegreeOfParallelism = options.MaxDegreeOfParallelism,
            Window = options.Window,
            Step = options.Step
        };
    }
}
