namespace YNarrative.Avalonia.Models;

public sealed record ProjectContext
{
    public required ProjectInfo Info { get; init; }

    public required ProjectLocation Location { get; init; }
}