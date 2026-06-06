using Shield.Domain.Analysis;

namespace Shield.Application.AnalysisTargets;

public sealed class DeleteAnalysisTargetUseCase(IAnalysisTargetRepository targetRepository)
{
    public Task ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        return targetRepository.DeleteAsync(id, cancellationToken);
    }
}
