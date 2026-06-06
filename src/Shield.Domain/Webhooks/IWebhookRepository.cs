namespace Shield.Domain.Webhooks;

public interface IWebhookRepository
{
    Task AddAsync(WebhookSubscription webhook, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<WebhookSubscription>> ListAsync(CancellationToken cancellationToken);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
