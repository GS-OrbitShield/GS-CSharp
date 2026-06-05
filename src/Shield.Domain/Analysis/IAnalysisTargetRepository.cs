namespace Shield.Domain.Analysis;

public interface IAnalysisTargetRepository
{
    Task AddAsync(AnalysisTarget target, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<AnalysisTarget>> ListAsync(CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
