using System.Net.Http.Json;
using Shield.Domain.Analysis;
using Shield.Domain.Webhooks;

namespace Shield.Worker.Analysis;

public sealed class WebhookDispatcher(
    IWebhookRepository webhookRepository,
    HttpClient httpClient,
    ILogger<WebhookDispatcher> logger)
{
    public async Task DispatchAlertAsync(
        AnalysisAlert alert,
        CancellationToken cancellationToken)
    {
        var webhooks = await webhookRepository.ListAsync(cancellationToken);
        if (webhooks.Count == 0)
        {
            return;
        }

        var payload = WebhookAlertPayload.FromAlert(alert);
        foreach (var webhook in webhooks)
        {
            try
            {
                using var response = await httpClient.PostAsJsonAsync(
                    webhook.Url,
                    payload,
                    cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning(
                        "Webhook delivery failed webhook={WebhookId} url={Url} status={StatusCode}",
                        webhook.Id,
                        webhook.Url,
                        (int)response.StatusCode);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Webhook delivery failed webhook={WebhookId} url={Url}",
                    webhook.Id,
                    webhook.Url);
            }
        }
    }
}
