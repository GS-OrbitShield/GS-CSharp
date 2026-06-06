using Microsoft.Data.Sqlite;
using Shield.Domain.Webhooks;

namespace Shield.Infrastructure.Persistence;

public sealed class WebhookRepository(SqliteConnectionFactory connectionFactory) : IWebhookRepository
{
    public async Task AddAsync(WebhookSubscription webhook, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
INSERT INTO webhooks (
    id,
    name,
    url,
    created_at
)
VALUES (
    $id,
    $name,
    $url,
    $created_at
);
""";
        command.Parameters.AddWithValue("$id", webhook.Id.ToString());
        command.Parameters.AddWithValue("$name", webhook.Name);
        command.Parameters.AddWithValue("$url", webhook.Url);
        command.Parameters.AddWithValue("$created_at", webhook.CreatedAt.ToUniversalTime().ToString("O"));

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<WebhookSubscription>> ListAsync(CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
SELECT id, name, url, created_at
FROM webhooks
ORDER BY created_at DESC;
""";

        var webhooks = new List<WebhookSubscription>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            webhooks.Add(new WebhookSubscription
            {
                Id = Guid.Parse(reader.GetString(0)),
                Name = reader.GetString(1),
                Url = reader.GetString(2),
                CreatedAt = DateTime.Parse(reader.GetString(3)).ToUniversalTime()
            });
        }

        return webhooks;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM webhooks WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString());

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
