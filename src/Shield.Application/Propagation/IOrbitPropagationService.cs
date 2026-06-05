using Shield.Domain.Catalog;

namespace Shield.Application.Propagation;

public interface IOrbitPropagationService
{
    Task<IReadOnlyCollection<OrbitState>> PropagateAsync(
        Tle tle,
        PropagationConfig config,
        CancellationToken cancellationToken);
}
