namespace Shield.Application.Ingestion;

public sealed class CelesTrakGroupNotUpdatedException(string group, string message) : Exception(message)
{
    public string Group { get; } = group;
}
