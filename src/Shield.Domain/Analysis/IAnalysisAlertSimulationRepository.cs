namespace Shield.Domain.Analysis;

public interface IAnalysisAlertSimulationRepository
{
    Task AddManyAsync(
        Guid alertId,
        IReadOnlyCollection<AnalysisAlertSimulationPoint> points,
        CancellationToken cancellationToken);

    Task<IReadOnlyCollection<AnalysisAlertSimulationPoint>> ListByAlertAsync(
        Guid alertId,
        CancellationToken cancellationToken);
}
