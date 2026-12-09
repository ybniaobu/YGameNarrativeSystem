namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>lines</c> 表中的一个台词节点。
/// </summary>
/// <remarks>
/// 该类型是台词表的领域数据，保存在 ProjectSessionService 的台词数据中。
/// </remarks>
public sealed class LineInfo : IKeyedEntity
{
    public long Uid { get; init; }
    public string Id { get; set; } = string.Empty;
    public long? ChapterUid { get; set; }
    public long? SceneUid { get; set; }
    public long? CharacterUid { get; set; }
    public LineDisplayType DisplayType { get; set; } = LineDisplayType.Common;
    public LineFlowType FlowType { get; set; } = LineFlowType.Next;
    public string DefaultText { get; set; } = string.Empty;
    public bool Once { get; set; }
    public string VisibleIf { get; set; } = string.Empty;
    public string EnabledIf { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public double PosX { get; set; }
    public double PosY { get; set; }
    public Status Status { get; set; } = Status.Draft;
}
