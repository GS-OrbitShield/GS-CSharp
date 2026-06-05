using Microsoft.Extensions.Options;
using Shield.Application.OrbitalAnalysis;

namespace Shield.Worker.Analysis;

public class Worker(
    AnalyzeRiskUseCase analyzeRisk,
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
                logger.LogInformation(
                    "Starting risk analysis target={TargetGroup}/{TargetNoradId}.",
                    analysisOptions.TargetGroup,
                    analysisOptions.TargetNoradId);

                var result = await analyzeRisk.ExecuteAsync(analysisOptions, stoppingToken);

                logger.LogInformation(
                    "Risk analysis finished. candidates_selected={CandidatesSelected} candidates_propagated={CandidatesPropagated}",
                    result.CandidatesSelected,
                    result.CandidatesPropagated);

                foreach (var approach in result.CloseApproaches)
                {
                    logger.LogInformation(
                        "close-approach candidate={Group}/{NoradId} distance_km={DistanceKm:F3} time={Time:O}",
                        approach.Candidate.Group,
                        approach.Candidate.NoradId,
                        approach.DistanceKm,
                        approach.Time);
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
}
