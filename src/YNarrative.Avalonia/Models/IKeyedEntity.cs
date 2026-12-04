namespace YNarrative.Avalonia.Models;

public interface IKeyedEntity : IEntity
{
    string Id { get; }
}