using System.Collections.Concurrent;
using Shield.Application.Propagation;

namespace Shield.Application.OrbitalAnalysis;

public sealed class AnalyzeRiskUseCase(
    CandidateSelector candidateSelector,
    SyntheticTleFactory syntheticTleFactory,
    IOrbitPropagationService propagationService,
    ProximityAnalyzer proximityAnalyzer)
{
    public async Task<RiskAnalysisResult> ExecuteAsync(
        RiskAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        var target = syntheticTleFactory.Create(request.Target);

        if (request.CandidateGroups.Length == 0)
        {
            throw new InvalidOperationException("Risk analysis requires at least one candidate group.");
        }

        var candidates = await candidateSelector.SelectCandidatesAsync(target, new CandidateSelectionConfig
        {
            Groups = request.CandidateGroups,
            MaxMeanMotionDelta = request.MaxMeanMotionDelta,
            MaxInclinationDelta = request.MaxInclinationDelta
        }, cancellationToken);

        var startedAt = DateTime.UtcNow;
        var config = new PropagationConfig
        {
            StartTime = startedAt,
            EndTime = startedAt.Add(request.Window),
            Step = request.Step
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
            MaxDegreeOfParallelism = Math.Max(1, request.MaxDegreeOfParallelism)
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
            request.MaxResults);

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
