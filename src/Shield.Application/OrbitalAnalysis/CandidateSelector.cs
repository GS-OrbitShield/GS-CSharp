using Shield.Domain.Catalog;

namespace Shield.Application.OrbitalAnalysis;

public sealed class CandidateSelector(ITleRepository tleRepository)
{
    public async Task<IReadOnlyCollection<Tle>> SelectCandidatesAsync(
        Tle target,
        CandidateSelectionConfig config,
        CancellationToken cancellationToken)
    {
        if (config.Groups.Length == 0)
        {
            throw new InvalidOperationException("Candidate selection requires at least one group.");
        }

        var candidates = new List<Tle>();

        foreach (var group in config.Groups)
        {
            var tles = await tleRepository.ListByGroupAsync(group, cancellationToken);
            foreach (var tle in tles)
            {
                if (tle.NoradId == target.NoradId)
                {
                    continue;
                }

                if (config.MaxMeanMotionDelta > 0 &&
                    Math.Abs(tle.MeanMotion - target.MeanMotion) > config.MaxMeanMotionDelta)
                {
                    continue;
                }

                if (config.MaxInclinationDelta > 0 &&
                    Math.Abs(tle.Inclination - target.Inclination) > config.MaxInclinationDelta)
                {
                    continue;
                }

                candidates.Add(tle);
            }
        }

        return candidates;
    }
}
