namespace Shield.Api.Contracts;

public sealed record CreateWebhookRequest
{
    public required string Name { get; init; }
    public required string Url { get; init; }
}
