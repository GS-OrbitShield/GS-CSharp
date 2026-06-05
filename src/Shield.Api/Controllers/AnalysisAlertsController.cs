using Microsoft.AspNetCore.Mvc;
using Shield.Api.Contracts;
using Shield.Domain.Analysis;

namespace Shield.Api.Controllers;

[ApiController]
[Route("alerts")]
public sealed class AnalysisAlertsController(IAnalysisAlertRepository alertRepository) : ControllerBase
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
}
