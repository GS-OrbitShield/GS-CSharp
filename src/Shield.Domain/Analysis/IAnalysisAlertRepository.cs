namespace Shield.Domain.Analysis;

public interface IAnalysisAlertRepository
{
    Task ReplaceForTargetAsync(
        Guid targetId,
        IReadOnlyCollection<AnalysisAlert> alerts,
        CancellationToken cancellationToken);

    Task<AnalysisAlert?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<AnalysisAlert>> ListAsync(CancellationToken cancellationToken);
}
