using Shield.Domain.Analysis;

namespace Shield.Api.Contracts;

public sealed record AnalysisAlertResponse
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

    public static AnalysisAlertResponse FromAlert(AnalysisAlert alert)
    {
        return new AnalysisAlertResponse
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
        };
    }
}
