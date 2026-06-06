using Microsoft.Extensions.Options;
using Shield.Application.OrbitalAnalysis;
using Shield.Application.Propagation;
using Shield.Domain.Analysis;

namespace Shield.Worker.Analysis;

public class Worker(
    AnalyzeRiskUseCase analyzeRisk,
    IAnalysisTargetRepository targetRepository,
    IAnalysisAlertRepository alertRepository,
    IAnalysisAlertSimulationRepository simulationRepository,
    WebhookDispatcher webhookDispatcher,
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
                    var generatedAlerts = CreateAlerts(target, result.CloseApproaches, analysisOptions);
                    await alertRepository.ReplaceForTargetAsync(
                        target.Id,
                        generatedAlerts.Select(alert => alert.Alert).ToArray(),
                        stoppingToken);

                    foreach (var generatedAlert in generatedAlerts)
                    {
                        await simulationRepository.AddManyAsync(
                            generatedAlert.Alert.Id,
                            generatedAlert.SimulationPoints,
                            stoppingToken);

                        await webhookDispatcher.DispatchAlertAsync(
                            generatedAlert.Alert,
                            stoppingToken);
                    }

                    logger.LogInformation(
                        "Risk analysis finished target={TargetName} id={TargetId} candidates_selected={CandidatesSelected} candidates_propagated={CandidatesPropagated} alerts={Alerts}",
                        target.Name,
                        target.Id,
                        result.CandidatesSelected,
                        result.CandidatesPropagated,
                        generatedAlerts.Count);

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

    private static IReadOnlyCollection<GeneratedAlert> CreateAlerts(
        AnalysisTarget target,
        IReadOnlyCollection<CloseApproach> closeApproaches,
        RiskAnalysisOptions options)
    {
        var alerts = new List<GeneratedAlert>();
        foreach (var approach in closeApproaches)
        {
            var severity = GetSeverity(approach.DistanceKm, options);
            if (severity is null)
            {
                continue;
            }

            var alert = new AnalysisAlert
            {
                TargetId = target.Id,
                TargetName = target.Name,
                CandidateGroup = approach.Candidate.Group,
                CandidateNoradId = approach.Candidate.NoradId,
                CandidateName = approach.Candidate.Name,
                DistanceKm = approach.DistanceKm,
                ApproachTime = approach.Time,
                Severity = severity.Value,
                CreatedAt = DateTime.UtcNow
            };

            alerts.Add(new GeneratedAlert(
                alert,
                approach.SimulationPoints
                    .Select(point => ToSimulationPoint(alert.Id, point))
                    .ToArray()));
        }

        return alerts;
    }

    private static AlertSeverity? GetSeverity(double distanceKm, RiskAnalysisOptions options)
    {
        if (distanceKm <= options.CriticalDistanceKm)
        {
            return AlertSeverity.Critical;
        }

        if (distanceKm <= options.HighDistanceKm)
        {
            return AlertSeverity.High;
        }

        if (distanceKm <= options.MediumDistanceKm)
        {
            return AlertSeverity.Medium;
        }

        if (distanceKm <= options.LowDistanceKm)
        {
            return AlertSeverity.Low;
        }

        return null;
    }

    private static AnalysisAlertSimulationPoint ToSimulationPoint(
        Guid alertId,
        CloseApproachSimulationPoint point)
    {
        var targetGeo = ToGeo(point.TargetState);
        var candidateGeo = ToGeo(point.CandidateState);

        return new AnalysisAlertSimulationPoint
        {
            AlertId = alertId,
            Time = point.TargetState.Time,
            DistanceKm = point.DistanceKm,
            TargetPositionXKm = point.TargetState.PositionX,
            TargetPositionYKm = point.TargetState.PositionY,
            TargetPositionZKm = point.TargetState.PositionZ,
            TargetLatitudeDeg = targetGeo.LatitudeDeg,
            TargetLongitudeDeg = targetGeo.LongitudeDeg,
            TargetAltitudeKm = targetGeo.AltitudeKm,
            CandidatePositionXKm = point.CandidateState.PositionX,
            CandidatePositionYKm = point.CandidateState.PositionY,
            CandidatePositionZKm = point.CandidateState.PositionZ,
            CandidateLatitudeDeg = candidateGeo.LatitudeDeg,
            CandidateLongitudeDeg = candidateGeo.LongitudeDeg,
            CandidateAltitudeKm = candidateGeo.AltitudeKm
        };
    }

    private static GeoPoint ToGeo(OrbitState state)
    {
        const double earthRadiusKm = 6378.137;

        var gmst = ToGmstRadians(state.Time);
        var cos = Math.Cos(gmst);
        var sin = Math.Sin(gmst);

        var x = cos * state.PositionX + sin * state.PositionY;
        var y = -sin * state.PositionX + cos * state.PositionY;
        var z = state.PositionZ;
        var radius = Math.Sqrt(x * x + y * y + z * z);

        var latitude = Math.Asin(z / radius) * 180 / Math.PI;
        var longitude = Math.Atan2(y, x) * 180 / Math.PI;
        var altitude = radius - earthRadiusKm;

        return new GeoPoint(latitude, NormalizeLongitude(longitude), altitude);
    }

    private static double ToGmstRadians(DateTime time)
    {
        var utc = time.Kind == DateTimeKind.Utc ? time : time.ToUniversalTime();
        var julianDate = utc.ToOADate() + 2415018.5;
        var daysSinceJ2000 = julianDate - 2451545.0;
        var gmstDegrees = 280.46061837 + 360.98564736629 * daysSinceJ2000;
        var normalized = ((gmstDegrees % 360) + 360) % 360;

        return normalized * Math.PI / 180;
    }

    private static double NormalizeLongitude(double longitude)
    {
        var normalized = ((longitude + 180) % 360 + 360) % 360 - 180;
        return normalized;
    }

    private sealed record GeneratedAlert(
        AnalysisAlert Alert,
        IReadOnlyCollection<AnalysisAlertSimulationPoint> SimulationPoints);

    private sealed record GeoPoint(
        double LatitudeDeg,
        double LongitudeDeg,
        double AltitudeKm);
}
