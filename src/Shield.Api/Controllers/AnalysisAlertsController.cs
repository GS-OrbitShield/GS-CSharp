using Microsoft.AspNetCore.Mvc;
using Shield.Api.Contracts;
using Shield.Domain.Analysis;

namespace Shield.Api.Controllers;

[ApiController]
[Route("alerts")]
public sealed class AnalysisAlertsController(
    IAnalysisAlertRepository alertRepository,
    IAnalysisAlertSimulationRepository simulationRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<AnalysisAlertResponse>>> ListAsync(
        CancellationToken cancellationToken)
    {
        var alerts = await alertRepository.ListAsync(cancellationToken);
        var response = alerts
            .Select(AnalysisAlertResponse.FromAlert)
            .ToArray();

        return Ok(response);
    }

    [HttpGet("{id:guid}/simulation")]
    public async Task<ActionResult<AlertSimulationResponse>> GetSimulationAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var alert = await alertRepository.GetAsync(id, cancellationToken);
        if (alert is null)
        {
            return NotFound();
        }

        var points = await simulationRepository.ListByAlertAsync(id, cancellationToken);

        return Ok(AlertSimulationResponse.FromAlert(alert, points));
    }
}
