using SGPdotNET.Propagation;
using Shield.Application.Propagation;
using DomainTle = Shield.Domain.Catalog.Tle;
using SgpTle = SGPdotNET.TLE.Tle;

namespace Shield.Infrastructure.Propagation;

public sealed class Sgp4OrbitPropagationService : IOrbitPropagationService
{
    public Task<IReadOnlyCollection<OrbitState>> PropagateAsync(
        DomainTle tle,
        PropagationConfig config,
        CancellationToken cancellationToken)
    {
        Validate(config);

        var sgpTle = new SgpTle(tle.Name, tle.Line1, tle.Line2);
        var propagator = new Sgp4(sgpTle);
        var states = new List<OrbitState>();

        for (var current = config.StartTime; current <= config.EndTime; current = current.Add(config.Step))
        {
            cancellationToken.ThrowIfCancellationRequested();

            var position = propagator.FindPosition(DateTime.SpecifyKind(current, DateTimeKind.Utc));
            states.Add(new OrbitState
            {
                Time = current,
                PositionX = position.Position.X,
                PositionY = position.Position.Y,
                PositionZ = position.Position.Z,
                VelocityX = position.Velocity.X,
                VelocityY = position.Velocity.Y,
                VelocityZ = position.Velocity.Z
            });
        }

        return Task.FromResult<IReadOnlyCollection<OrbitState>>(states);
    }

    private static void Validate(PropagationConfig config)
    {
        if (config.Step <= TimeSpan.Zero)
        {
            throw new InvalidOperationException("Propagation step must be greater than zero.");
        }

        if (config.EndTime < config.StartTime)
        {
            throw new InvalidOperationException("Propagation end time must be after start time.");
        }
    }
}
