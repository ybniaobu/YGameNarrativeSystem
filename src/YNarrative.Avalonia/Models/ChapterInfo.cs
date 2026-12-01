using System;

namespace YNarrative.Avalonia.Models;

public sealed record ChapterInfo
{
    public required long Uid { get; init; }

    public required string Id { get; init; }

    public required string Title { get; init; }

    public string? Description { get; init; }

    public string? Note { get; init; }

    public required string Status { get; init; }

    public required DateTimeOffset UpdatedAt { get; init; }
}