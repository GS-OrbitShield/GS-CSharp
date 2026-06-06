using Shield.Domain.Webhooks;

namespace Shield.Application.Webhooks;

public sealed class CreateWebhookUseCase(IWebhookRepository webhookRepository)
{
    public async Task<WebhookSubscription> ExecuteAsync(
        CreateWebhookCommand command,
        CancellationToken cancellationToken)
    {
        var webhook = new WebhookSubscription
        {
            Name = command.Name.Trim(),
            Url = new Uri(command.Url.Trim(), UriKind.Absolute).ToString(),
            CreatedAt = DateTime.UtcNow
        };

        await webhookRepository.AddAsync(webhook, cancellationToken);

        return webhook;
    }
}
