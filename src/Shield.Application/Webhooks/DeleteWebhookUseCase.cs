using Shield.Domain.Webhooks;

namespace Shield.Application.Webhooks;

public sealed class DeleteWebhookUseCase(IWebhookRepository webhookRepository)
{
    public Task ExecuteAsync(Guid id, CancellationToken cancellationToken)
    {
        return webhookRepository.DeleteAsync(id, cancellationToken);
    }
}
