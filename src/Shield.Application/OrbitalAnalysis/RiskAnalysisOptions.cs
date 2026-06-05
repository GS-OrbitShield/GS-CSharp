namespace Shield.Application.OrbitalAnalysis;

public sealed record RiskAnalysisOptions : RiskAnalysisRequest
{
    public TimeSpan Interval { get; init; } = TimeSpan.FromHours(2);
}
