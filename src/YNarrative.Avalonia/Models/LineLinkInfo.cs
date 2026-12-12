namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>line_links</c> 表中的一条台词连线。
/// </summary>
/// <remarks>
/// 该类型是台词连线表的领域数据，保存在 ProjectSessionService 的台词连线数据中。
/// </remarks>
public sealed class LineLinkInfo : IUidEntity
{
    public long Uid { get; init; }
    public long? ChapterUid { get; set; }
    public long? SceneUid { get; set; }
    public long? FromLine { get; set; }
    public long? ToLine { get; set; }
    public int Seq { get; set; } = 1;
    public string Label { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public LinkStyle Style { get; set; } = LinkStyle.Solid;
}
