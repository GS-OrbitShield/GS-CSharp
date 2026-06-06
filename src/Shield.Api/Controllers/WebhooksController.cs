using Microsoft.AspNetCore.Mvc;
using Shield.Api.Contracts;
using Shield.Api.Validation;
using Shield.Application.Webhooks;

namespace Shield.Api.Controllers;

[ApiController]
[Route("webhooks")]
public sealed class WebhooksController(
    CreateWebhookUseCase createWebhook,
    ListWebhooksUseCase listWebhooks,
    DeleteWebhookUseCase deleteWebhook) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<WebhookResponse>> CreateAsync(
        CreateWebhookRequest request,
        CancellationToken cancellationToken)
    {
        var errors = CreateWebhookRequestValidator.Validate(request);
        if (errors.Count > 0)
        {
            return ApiValidationProblem.BadRequest(
                this,
                "Invalid webhook.",
                errors);
        }

        var webhook = await createWebhook.ExecuteAsync(new CreateWebhookCommand
        {
            Name = request.Name,
            Url = request.Url
        }, cancellationToken);

        return Created($"/webhooks/{webhook.Id}", WebhookResponse.FromWebhook(webhook));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WebhookResponse>>> ListAsync(
        CancellationToken cancellationToken)
    {
        var webhooks = await listWebhooks.ExecuteAsync(cancellationToken);
        var response = webhooks
            .Select(WebhookResponse.FromWebhook)
            .ToArray();

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await deleteWebhook.ExecuteAsync(id, cancellationToken);

        return NoContent();
    }
}
