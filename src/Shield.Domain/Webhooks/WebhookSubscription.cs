namespace Shield.Domain.Webhooks;

public sealed record WebhookSubscription
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public required string Url { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
}
