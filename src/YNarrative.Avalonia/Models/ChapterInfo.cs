using System;

namespace YNarrative.Avalonia.Models;

public sealed class ChapterInfo : IKeyedEntity
{
    public long Uid { get; set; } = 0L;
    public string Id { get; set; } = String.Empty;
    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public string Note { get; set; } = String.Empty;
    public Status Status { get; set; } = Status.Draft;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}