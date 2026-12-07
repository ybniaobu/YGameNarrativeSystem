namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>lines</c> 表中的一个台词节点。
/// </summary>
/// <remarks>
/// 台词属于章节和场景，是剧情图的基本节点。
/// 数据库读写由仓储负责，表格显示使用 <c>LineTableRow</c>。
/// </remarks>
public sealed class LineInfo : IKeyedEntity
{
    /// <summary>
    /// 获取或设置台词的运行时唯一标识。
    /// </summary>
    public long Uid { get; set; }

    /// <summary>
    /// 获取或设置台词业务 ID。
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置台词所属章节的 UID。
    /// </summary>
    public long ChapterUid { get; set; }

    /// <summary>
    /// 获取或设置台词所属场景的 UID。
    /// </summary>
    public long SceneUid { get; set; }

    /// <summary>
    /// 获取或设置台词显示类型。
    /// </summary>
    public LineDisplayType DisplayType { get; set; } = LineDisplayType.Common;

    /// <summary>
    /// 获取或设置台词流向类型。
    /// </summary>
    public LineFlowType FlowType { get; set; } = LineFlowType.Next;

    /// <summary>
    /// 获取或设置发言角色 UID；为空表示旁白。
    /// </summary>
    public long? CharacterUid { get; set; }

    /// <summary>
    /// 获取或设置默认语言的台词文本。
    /// </summary>
    public string DefaultText { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置是否只播放一次。
    /// </summary>
    public bool Once { get; set; }

    /// <summary>
    /// 获取或设置显示条件 ID。
    /// </summary>
    public string VisibleIf { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置启用条件 ID。
    /// </summary>
    public string EnabledIf { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置策划备注。
    /// </summary>
    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置节点颜色。
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置节点横坐标。
    /// </summary>
    public double PosX { get; set; }

    /// <summary>
    /// 获取或设置节点纵坐标。
    /// </summary>
    public double PosY { get; set; }

    /// <summary>
    /// 获取或设置台词编辑状态。
    /// </summary>
    public Status Status { get; set; } = Status.Draft;
}
