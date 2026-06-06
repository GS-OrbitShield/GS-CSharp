using Shield.Api.Contracts;

namespace Shield.Api.Validation;

public static class CreateWebhookRequestValidator
{
    public static IReadOnlyCollection<string> Validate(CreateWebhookRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add("Webhook name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Url))
        {
            errors.Add("Webhook URL is required.");
        }
        else if (!Uri.TryCreate(request.Url.Trim(), UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https"))
        {
            errors.Add("Webhook URL must be an absolute HTTP or HTTPS URL.");
        }

        return errors;
    }
}
