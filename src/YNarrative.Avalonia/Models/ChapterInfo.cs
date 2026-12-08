using System;

namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示 <c>chapters</c> 表中的一条章节记录。
/// </summary>
/// <remarks>
/// 该类型是章节的领域数据，保存在 ProjectSessionService 的章节上下文中。
/// 表格显示使用 <c>ChapterTableRow</c>，数据库读写由仓储负责。
/// </remarks>
public sealed class ChapterInfo : IKeyedEntity
{
    public long Uid { get; init; }
    public string Id { get; set; } = String.Empty;
    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public string Note { get; set; } = String.Empty;
    public Status Status { get; set; } = Status.Draft;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}