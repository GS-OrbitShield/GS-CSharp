namespace Shield.Domain.Catalog;

public sealed record Tle
{
    public required string Group { get; init; }
    public required string NoradId { get; init; }
    public required string Name { get; init; }
    public required string Line1 { get; init; }
    public required string Line2 { get; init; }
    public double Inclination { get; init; }
    public double Eccentricity { get; init; }
    public double MeanMotion { get; init; }
}
