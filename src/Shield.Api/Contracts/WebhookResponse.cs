using Shield.Domain.Webhooks;

namespace Shield.Api.Contracts;

public sealed record WebhookResponse
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Url { get; init; }
    public DateTime CreatedAt { get; init; }

    public static WebhookResponse FromWebhook(WebhookSubscription webhook)
    {
        return new WebhookResponse
        {
            Id = webhook.Id,
            Name = webhook.Name,
            Url = webhook.Url,
            CreatedAt = webhook.CreatedAt
        };
    }
}
