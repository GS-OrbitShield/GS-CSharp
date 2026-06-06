using Microsoft.AspNetCore.Mvc;
using Shield.Api.Contracts;
using Shield.Domain.Webhooks;

namespace Shield.Api.Controllers;

[ApiController]
[Route("webhooks")]
public sealed class WebhooksController(IWebhookRepository webhookRepository) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<WebhookResponse>> CreateAsync(
        CreateWebhookRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest("Webhook name is required.");
        }

        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https"))
        {
            return BadRequest("Webhook URL must be an absolute HTTP or HTTPS URL.");
        }

        var webhook = new WebhookSubscription
        {
            Name = request.Name,
            Url = uri.ToString(),
            CreatedAt = DateTime.UtcNow
        };

        await webhookRepository.AddAsync(webhook, cancellationToken);

        return Created("/webhooks", WebhookResponse.FromWebhook(webhook));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WebhookResponse>>> ListAsync(
        CancellationToken cancellationToken)
    {
        var webhooks = await webhookRepository.ListAsync(cancellationToken);
        var response = webhooks
            .Select(WebhookResponse.FromWebhook)
            .ToArray();

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await webhookRepository.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
