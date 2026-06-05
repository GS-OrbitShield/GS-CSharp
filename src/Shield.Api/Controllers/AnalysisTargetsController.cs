using Microsoft.AspNetCore.Mvc;
using Shield.Api.Contracts;
using Shield.Application.OrbitalAnalysis;
using Shield.Domain.Analysis;

namespace Shield.Api.Controllers;

[ApiController]
[Route("targets")]
public sealed class AnalysisTargetsController(
    IAnalysisTargetRepository targetRepository,
    SyntheticTleFactory syntheticTleFactory) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AnalysisTargetResponse>> CreateAsync(
        CreateAnalysisTargetRequest request,
        CancellationToken cancellationToken)
    {
        var target = new AnalysisTarget
        {
            Name = request.Name,
            EpochUtc = request.EpochUtc,
            InclinationDeg = request.InclinationDeg,
            Eccentricity = request.Eccentricity,
            MeanMotionRevPerDay = request.MeanMotionRevPerDay,
            RaanDeg = request.RaanDeg,
            ArgumentOfPerigeeDeg = request.ArgumentOfPerigeeDeg,
            MeanAnomalyDeg = request.MeanAnomalyDeg,
            CreatedAt = DateTime.UtcNow
        };

        syntheticTleFactory.Create(new SyntheticTargetOptions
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

        await targetRepository.AddAsync(target, cancellationToken);

        return Created("/targets", AnalysisTargetResponse.FromTarget(target));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AnalysisTargetResponse>>> ListAsync(
        CancellationToken cancellationToken)
    {
        var targets = await targetRepository.ListAsync(cancellationToken);
        var response = targets
            .Select(AnalysisTargetResponse.FromTarget)
            .ToArray();

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await targetRepository.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
