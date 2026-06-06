using Shield.Domain.Analysis;

namespace Shield.Application.AnalysisTargets;

public sealed class ListAnalysisTargetsUseCase(IAnalysisTargetRepository targetRepository)
{
    public Task<IReadOnlyCollection<AnalysisTarget>> ExecuteAsync(CancellationToken cancellationToken)
    {
        return targetRepository.ListAsync(cancellationToken);
    }
}
