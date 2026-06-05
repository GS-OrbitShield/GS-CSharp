namespace Shield.Application.Propagation;

public sealed record PropagationConfig
{
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public TimeSpan Step { get; init; }

    public static PropagationConfig Default(DateTime now) => new()
    {
        StartTime = now,
        EndTime = now.AddDays(4),
        Step = TimeSpan.FromSeconds(10)
    };
}
