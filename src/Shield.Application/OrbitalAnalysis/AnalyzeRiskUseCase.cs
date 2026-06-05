using System.Collections.Concurrent;
using Shield.Application.Propagation;
using Shield.Domain.Catalog;

namespace Shield.Application.OrbitalAnalysis;

public sealed class AnalyzeRiskUseCase(
    ITleRepository tleRepository,
    CandidateSelector candidateSelector,
    IOrbitPropagationService propagationService,
    ProximityAnalyzer proximityAnalyzer)
{
    public async Task<RiskAnalysisResult> ExecuteAsync(
        RiskAnalysisOptions options,
        CancellationToken cancellationToken)
    {
        var target = await tleRepository.GetByNoradIdAsync(
            options.TargetGroup,
            options.TargetNoradId,
            cancellationToken);

        if (target is null)
        {
            throw new InvalidOperationException(
                $"Target not found: group='{options.TargetGroup}' norad_id='{options.TargetNoradId}'.");
        }

        var groups = options.CandidateGroups.Length == 0
            ? [options.TargetGroup]
            : options.CandidateGroups;

        var candidates = await candidateSelector.SelectCandidatesAsync(target, new CandidateSelectionConfig
        {
            Groups = groups,
            MaxMeanMotionDelta = options.MaxMeanMotionDelta,
            MaxInclinationDelta = options.MaxInclinationDelta
        }, cancellationToken);

        var startedAt = DateTime.UtcNow;
        var config = new PropagationConfig
        {
            StartTime = startedAt,
            EndTime = startedAt.Add(options.Window),
            Step = options.Step
        };

        var targetStates = await propagationService.PropagateAsync(target, config, cancellationToken);
        var targetObject = new PropagatedObject
        {
            Tle = target,
            States = targetStates.ToArray()
        };

        var propagatedCandidates = new ConcurrentBag<PropagatedObject>();
        await Parallel.ForEachAsync(candidates, new ParallelOptions
        {
            CancellationToken = cancellationToken,
            MaxDegreeOfParallelism = Math.Max(1, options.MaxDegreeOfParallelism)
        }, async (candidate, token) =>
        {
            var states = await propagationService.PropagateAsync(candidate, config, token);
            propagatedCandidates.Add(new PropagatedObject
            {
                Tle = candidate,
                States = states.ToArray()
            });
        });

        var closeApproaches = proximityAnalyzer.Analyze(
            targetObject,
            propagatedCandidates.ToArray(),
            options.MaxResults);

        return new RiskAnalysisResult
        {
            TargetGroup = target.Group,
            TargetNoradId = target.NoradId,
            CandidatesSelected = candidates.Count,
            CandidatesPropagated = propagatedCandidates.Count,
            CloseApproaches = closeApproaches
        };
    }
}
