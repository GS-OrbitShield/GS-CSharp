namespace Shield.Application.Webhooks;

public sealed record CreateWebhookCommand
{
    public required string Name { get; init; }
    public required string Url { get; init; }
}
