namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>scene_links</c> 表中的一条场景连线。
/// </summary>
/// <remarks>
/// 场景连线只用于编辑器中的剧情规划，不参与运行时和烘焙。
/// </remarks>
public sealed class SceneLinkInfo : IEntity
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
    /// 获取或设置起点场景 UID。
    /// </summary>
    public long FromScene { get; set; }

    /// <summary>
    /// 获取或设置终点场景 UID。
    /// </summary>
    public long ToScene { get; set; }

    /// <summary>
    /// 获取或设置连线标签。
    /// </summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线说明。
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线颜色。
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线样式。
    /// </summary>
    public LinkStyle Style { get; set; } = LinkStyle.Solid;
}
