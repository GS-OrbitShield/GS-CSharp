namespace Shield.Application.OrbitalAnalysis;

public sealed class ProximityAnalyzer
{
    public IReadOnlyCollection<CloseApproach> Analyze(
        PropagatedObject target,
        IReadOnlyCollection<PropagatedObject> candidates,
        int maxResults)
    {
        if (target.States.Count == 0)
        {
            throw new InvalidOperationException("Target has no propagated states.");
        }

        var approaches = new List<CloseApproach>(candidates.Count);

        foreach (var candidate in candidates)
        {
            if (candidate.States.Count == 0)
            {
                continue;
            }

            var limit = Math.Min(target.States.Count, candidate.States.Count);
            var bestIndex = 0;
            var bestDistance = DistanceKm(target.States[0], candidate.States[0]);

            for (var i = 1; i < limit; i++)
            {
                var distance = DistanceKm(target.States[i], candidate.States[i]);
                if (distance >= bestDistance)
                {
                    continue;
                }

                bestIndex = i;
                bestDistance = distance;
            }

            approaches.Add(new CloseApproach
            {
                Candidate = candidate.Tle,
                Time = target.States[bestIndex].Time,
                DistanceKm = bestDistance,
                TargetStateIndex = bestIndex,
                CandidateStateIndex = bestIndex,
                SimulationPoints = BuildSimulationWindow(target, candidate, bestIndex)
            });
        }

        return approaches
            .OrderBy(approach => approach.DistanceKm)
            .Take(maxResults)
            .ToArray();
    }

    private static double DistanceKm(Propagation.OrbitState a, Propagation.OrbitState b)
    {
        var dx = a.PositionX - b.PositionX;
        var dy = a.PositionY - b.PositionY;
        var dz = a.PositionZ - b.PositionZ;

        return Math.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    private static IReadOnlyCollection<CloseApproachSimulationPoint> BuildSimulationWindow(
        PropagatedObject target,
        PropagatedObject candidate,
        int centerIndex)
    {
        const int windowMinutes = 60;

        if (target.States.Count < 2)
        {
            return
            [
                new CloseApproachSimulationPoint
                {
                    TargetState = target.States[centerIndex],
                    CandidateState = candidate.States[centerIndex],
                    DistanceKm = DistanceKm(target.States[centerIndex], candidate.States[centerIndex])
                }
            ];
        }

        var step = target.States[1].Time - target.States[0].Time;
        var halfWindowSize = step <= TimeSpan.Zero
            ? 0
            : (int)Math.Ceiling(TimeSpan.FromMinutes(windowMinutes).TotalSeconds / step.TotalSeconds);

        var startIndex = Math.Max(0, centerIndex - halfWindowSize);
        var endIndex = Math.Min(Math.Min(target.States.Count, candidate.States.Count) - 1, centerIndex + halfWindowSize);
        var points = new List<CloseApproachSimulationPoint>(endIndex - startIndex + 1);

        for (var i = startIndex; i <= endIndex; i++)
        {
            points.Add(new CloseApproachSimulationPoint
            {
                TargetState = target.States[i],
                CandidateState = candidate.States[i],
                DistanceKm = DistanceKm(target.States[i], candidate.States[i])
            });
        }

        return points;
    }
}
