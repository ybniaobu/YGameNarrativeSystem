namespace YNarrative.Avalonia.Models;

public sealed record ProjectLocation
{
    public required string FolderPath { get; init; }

    public required string DatabasePath { get; init; }
}