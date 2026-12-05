namespace YNarrative.Avalonia.Models;

public sealed class CharacterInfo : IKeyedEntity
{
    public long Uid { get; set; }
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}