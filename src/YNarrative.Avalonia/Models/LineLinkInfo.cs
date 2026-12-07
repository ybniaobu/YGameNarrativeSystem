namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>line_links</c> 表中的一条台词连线。
/// </summary>
/// <remarks>
/// 台词连线描述同一场景中台词节点之间的推进关系。
/// </remarks>
public sealed class LineLinkInfo : IEntity
{
    /// <summary>
    /// 获取或设置连线的运行时唯一标识。
    /// </summary>
    public long Uid { get; set; }

    /// <summary>
    /// 获取或设置连线所属章节的 UID。
    /// </summary>
    public long ChapterUid { get; set; }

    /// <summary>
    /// 获取或设置连线所属场景的 UID。
    /// </summary>
    public long SceneUid { get; set; }

    /// <summary>
    /// 获取或设置起点台词 UID。
    /// </summary>
    public long FromLine { get; set; }

    /// <summary>
    /// 获取或设置终点台词 UID。
    /// </summary>
    public long ToLine { get; set; }

    /// <summary>
    /// 获取或设置同一台词下的分支顺序。
    /// </summary>
    public int Seq { get; set; }

    /// <summary>
    /// 获取或设置连线标签。
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线备注。
    /// </summary>
    public string Note { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线样式。
    /// </summary>
    public LinkStyle Style { get; set; } = LinkStyle.Solid;
}
