namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>scenes</c> 表中的一条场景记录。
/// </summary>
/// <remarks>
/// 该类型是场景的领域数据，保存在 ProjectSessionService 的场景上下文中。
/// 表格显示使用 <c>SceneTableRow</c>，数据库读写由仓储负责。
/// </remarks>
public sealed class SceneInfo : IKeyedEntity
{
    public long Uid { get; init; }
    public long ChapterUid { get; set; }
    public string Id { get; set; } = string.Empty;
    public long? EntryLine { get; set; }
    public string Title { get; set; } = string.Empty;
    public SceneType Type { get; set; } = SceneType.Main;
    public string Description { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public float PosX { get; set; }
    public float PosY { get; set; }
    public Status Status { get; set; } = Status.Draft;
}
