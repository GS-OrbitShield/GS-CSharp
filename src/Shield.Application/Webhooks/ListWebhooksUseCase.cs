using Shield.Domain.Webhooks;

namespace Shield.Application.Webhooks;

public sealed class ListWebhooksUseCase(IWebhookRepository webhookRepository)
{
    public Task<IReadOnlyCollection<WebhookSubscription>> ExecuteAsync(CancellationToken cancellationToken)
    {
        return webhookRepository.ListAsync(cancellationToken);
    }
}
