using Microsoft.AspNetCore.Mvc;
using Shield.Api.Contracts;
using Shield.Api.Validation;
using Shield.Application.AnalysisTargets;

namespace Shield.Api.Controllers;

[ApiController]
[Route("targets")]
public sealed class AnalysisTargetsController(
    CreateAnalysisTargetUseCase createAnalysisTarget,
    ListAnalysisTargetsUseCase listAnalysisTargets,
    DeleteAnalysisTargetUseCase deleteAnalysisTarget) : ControllerBase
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await deleteAnalysisTarget.ExecuteAsync(id, cancellationToken);

        return NoContent();
    }
}
