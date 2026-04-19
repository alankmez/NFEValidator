namespace NFEValidator.Worker;

public record PathOptions
{
    public string Input { get; init; } = string.Empty;
    public string Output { get; init; } = string.Empty;
}
