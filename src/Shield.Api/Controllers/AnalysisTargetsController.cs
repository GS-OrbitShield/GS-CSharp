using Microsoft.AspNetCore.Mvc;
using Shield.Api.Contracts;
using Shield.Api.Validation;
using Shield.Application.AnalysisTargets;
using Shield.Application.OrbitalAnalysis;
using Shield.Application.Propagation;

namespace Shield.Api.Controllers;

[ApiController]
[Route("targets")]
public sealed class AnalysisTargetsController(
    CreateAnalysisTargetUseCase createAnalysisTarget,
    ListAnalysisTargetsUseCase listAnalysisTargets,
    DeleteAnalysisTargetUseCase deleteAnalysisTarget,
    SyntheticTleFactory syntheticTleFactory,
    IOrbitPropagationService orbitPropagation) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisTargetResponse>> CreateAsync(
        CreateAnalysisTargetRequest request,
        CancellationToken cancellationToken)
    {
        var errors = CreateAnalysisTargetRequestValidator.Validate(request);
        if (errors.Count > 0)
        {
            return ApiValidationProblem.BadRequest(
                this,
                "Invalid analysis target.",
                errors);
        }

        var target = await createAnalysisTarget.ExecuteAsync(new CreateAnalysisTargetCommand
        {
            Name = request.Name,
            EpochUtc = request.EpochUtc,
            InclinationDeg = request.InclinationDeg,
            Eccentricity = request.Eccentricity,
            MeanMotionRevPerDay = request.MeanMotionRevPerDay,
            RaanDeg = request.RaanDeg,
            ArgumentOfPerigeeDeg = request.ArgumentOfPerigeeDeg,
            MeanAnomalyDeg = request.MeanAnomalyDeg
        }, cancellationToken);

        return Created($"/targets/{target.Id}", AnalysisTargetResponse.FromTarget(target));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AnalysisTargetResponse>>> ListAsync(
        CancellationToken cancellationToken)
    {
        var targets = await listAnalysisTargets.ExecuteAsync(cancellationToken);
        var response = targets
            .Select(AnalysisTargetResponse.FromTarget)
            .ToArray();

        return Ok(response);
    }

    [HttpGet("positions")]
    public async Task<ActionResult<IReadOnlyCollection<TargetPositionResponse>>> ListPositionsAsync(
        [FromQuery] DateTime? time,
        CancellationToken cancellationToken)
    {
        var positionTime = NormalizeUtc(time ?? DateTime.UtcNow);
        var targets = await listAnalysisTargets.ExecuteAsync(cancellationToken);
        var positions = new List<TargetPositionResponse>(targets.Count);

        foreach (var target in targets)
        {
            var tle = syntheticTleFactory.Create(new SyntheticTargetOptions
            {
                Name = target.Name,
                EpochUtc = target.EpochUtc,
                InclinationDeg = target.InclinationDeg,
                Eccentricity = target.Eccentricity,
                MeanMotionRevPerDay = target.MeanMotionRevPerDay,
                RaanDeg = target.RaanDeg,
                ArgumentOfPerigeeDeg = target.ArgumentOfPerigeeDeg,
                MeanAnomalyDeg = target.MeanAnomalyDeg
            });
            var states = await orbitPropagation.PropagateAsync(tle, new PropagationConfig
            {
                StartTime = positionTime,
                EndTime = positionTime,
                Step = TimeSpan.FromMinutes(1)
            }, cancellationToken);
            var state = states.FirstOrDefault();

            if (state is not null)
            {
                positions.Add(TargetPositionResponse.FromState(target, state));
            }
        }

        return Ok(positions);
    }

    [HttpGet("orbits")]
    public async Task<ActionResult<IReadOnlyCollection<TargetOrbitResponse>>> ListOrbitsAsync(
        [FromQuery] DateTime? time,
        [FromQuery] double? stepMinutes,
        CancellationToken cancellationToken)
    {
        var startTime = NormalizeUtc(time ?? DateTime.UtcNow);
        var step = TimeSpan.FromMinutes(Math.Clamp(stepMinutes ?? 2, 0.25, 30));
        var targets = await listAnalysisTargets.ExecuteAsync(cancellationToken);
        var orbits = new List<TargetOrbitResponse>(targets.Count);

        foreach (var target in targets)
        {
            var tle = CreateSyntheticTle(target);
            var orbitalPeriodMinutes = 1440 / target.MeanMotionRevPerDay;
            var endTime = startTime.AddMinutes(Math.Clamp(orbitalPeriodMinutes, 10, 1440));
            var states = await orbitPropagation.PropagateAsync(tle, new PropagationConfig
            {
                StartTime = startTime,
                EndTime = endTime,
                Step = step
            }, cancellationToken);

            orbits.Add(TargetOrbitResponse.FromStates(target, startTime, endTime, states));
        }

        return Ok(orbits);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await deleteAnalysisTarget.ExecuteAsync(id, cancellationToken);

        return NoContent();
    }

    private static DateTime NormalizeUtc(DateTime time)
    {
        return time.Kind switch
        {
            DateTimeKind.Utc => time,
            DateTimeKind.Local => time.ToUniversalTime(),
            _ => DateTime.SpecifyKind(time, DateTimeKind.Utc)
        };
    }

    private Shield.Domain.Catalog.Tle CreateSyntheticTle(Shield.Domain.Analysis.AnalysisTarget target)
    {
        return syntheticTleFactory.Create(new SyntheticTargetOptions
        {
            Name = target.Name,
            EpochUtc = target.EpochUtc,
            InclinationDeg = target.InclinationDeg,
            Eccentricity = target.Eccentricity,
            MeanMotionRevPerDay = target.MeanMotionRevPerDay,
            RaanDeg = target.RaanDeg,
            ArgumentOfPerigeeDeg = target.ArgumentOfPerigeeDeg,
            MeanAnomalyDeg = target.MeanAnomalyDeg
        });
    }
}
