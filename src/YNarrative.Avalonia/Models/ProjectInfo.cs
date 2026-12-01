using System;

namespace YNarrative.Avalonia.Models;

public sealed record ProjectInfo // TODO: 还是想持久化，而不是频繁创建去改变值
{
    public required string Name { get; init; }

    public string? Author { get; init; }

    public required string Version { get; init; }

    public required Locale DefaultLocale { get; init; }

    public required OutputFormat OutputFormat { get; init; }

    public required RuntimeLayout RuntimeLayout { get; init; }

    public required BinaryLayout BinaryLayout { get; init; }

    public string? Description { get; init; }

    public required DateTimeOffset CreateTime { get; init; }
}