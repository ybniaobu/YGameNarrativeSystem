using System;

namespace YNarrative.Avalonia.Models;

public sealed class ChapterInfo : IKeyedEntity
{
    public long Uid { get; set; }
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Note { get; set; }
    public string Status { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}