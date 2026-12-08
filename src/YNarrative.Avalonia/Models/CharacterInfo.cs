namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>characters</c> 表中的一条角色记录。
/// </summary>
/// <remarks>
/// 该类型是角色的领域数据，保存在 ProjectSessionService 的角色上下文中。
/// 表格显示使用 <c>CharacterTableRow</c>，数据库读写由仓储负责。
/// </remarks>
public sealed class CharacterInfo : IKeyedEntity
{
    public long Uid { get; init; }
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public CharacterType Type { get; set; } = CharacterType.Npc;
    public string Description { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}