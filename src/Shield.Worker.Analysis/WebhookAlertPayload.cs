using Shield.Domain.Analysis;

namespace Shield.Worker.Analysis;

public sealed record WebhookAlertPayload
{
    public string EventType { get; init; } = "analysis.alert.generated";
    public required WebhookAlert Alert { get; init; }

    public static WebhookAlertPayload FromAlert(AnalysisAlert alert)
    {
        return new WebhookAlertPayload
        {
            Alert = new WebhookAlert
            {
                Id = alert.Id,
                TargetId = alert.TargetId,
                TargetName = alert.TargetName,
                CandidateGroup = alert.CandidateGroup,
                CandidateNoradId = alert.CandidateNoradId,
                CandidateName = alert.CandidateName,
                DistanceKm = alert.DistanceKm,
                ApproachTime = alert.ApproachTime,
                Severity = alert.Severity.ToString(),
                CreatedAt = alert.CreatedAt
            }
        };
    }
}

public sealed record WebhookAlert
{
    public Guid Id { get; init; }
    public Guid TargetId { get; init; }
    public required string TargetName { get; init; }
    public required string CandidateGroup { get; init; }
    public required string CandidateNoradId { get; init; }
    public required string CandidateName { get; init; }
    public double DistanceKm { get; init; }
    public DateTime ApproachTime { get; init; }
    public required string Severity { get; init; }
    public DateTime CreatedAt { get; init; }
}
