using System;
using System.Linq;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

/// <summary>
/// 表示 <c>chapters</c> 表格中的一行显示数据，供 TableView 绑定。
/// </summary>
/// <remarks>
/// <see cref="ChapterTableRow"/> 只负责显示，数据仍以 <see cref="ChapterInfo"/> 为准
/// TODO: 未来大型表格可能需要使用虚拟化技术来优化性能。
/// </remarks>
public partial class ChapterTableRow : ObservableObject
{
    [ObservableProperty]
    public partial long Uid { get; set; }
    
    [ObservableProperty]
    public partial string Id { get; set; }
    
    [ObservableProperty]
    public partial string Title { get; set; }
    
    [ObservableProperty]
    public partial string Description { get; set; }
    
    [ObservableProperty]
    public partial string Note { get; set; }
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    public partial Status Status { get; set; }
    
    [ObservableProperty]
    public partial string UpdatedAt { get; set; }
    
    public string StatusText => Status.ToDisplayName();
    
    /// <summary>
    /// 使用章节数据初始化表格行。
    /// </summary>
    /// <param name="chapter">章节数据。</param>
    public ChapterTableRow(ChapterInfo chapter)
    {
        Uid = chapter.Uid;
        Update(chapter);
    }
    
    /// <summary>
    /// 使用最新的章节数据更新当前行。
    /// </summary>
    /// <param name="chapter">最新的章节数据。</param>
    public void Update(ChapterInfo chapter)
    {
        Id = chapter.Id;
        Title = chapter.Title;
        Description = chapter.Description;
        Note = chapter.Note;
        Status = chapter.Status;
        UpdatedAt = chapter.UpdatedAt
            .ToLocalTime()
            .ToString("yyyy-MM-dd HH:mm:ss");
    }
}

/// <summary>
/// 表示章节表格的 ViewModel，负责管理表格行的显示和操作。
/// </summary>
public partial class ChapterTableViewModel : ViewModelBase
{
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    
    private readonly ChapterService _chapterService;
    
    public ChapterTableViewModel(ProjectSession projectSession, ChapterService chapterService)
    {
        _chapterContext = projectSession.ChapterContext;
        
        _chapterService = chapterService;
        
        projectSession.ProjectOpened += OnProjectOpened;
    }
    
    // ================================================================================
    // 观察字段
    // ================================================================================
    
    public ObservableCollection<ChapterTableRow> Rows { get; } = new();
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRow))]
    public partial ChapterTableRow? SelectedRow { get; set; }
    
    [ObservableProperty]
    public partial int SelectedRowIndex { get; set; } = -1;
    
    public bool HasSelectedRow => SelectedRow is not null;
    
    // ================================================================================
    // 命令
    // ================================================================================
    
    /// <summary>
    /// 添加新章节。
    /// </summary>
    /// <remarks>
    /// 自动生成 <c>Uid</c> 和 <c>ch*</c> 格式的业务 ID，
    /// 写入数据库后同步加入 <see cref="ProjectSession.ChapterContext"/> 和 <see cref="Rows"/>，并选中新行。
    /// </remarks>
    [RelayCommand]
    private void AddChapter()
    {
        ChapterInfo chapter = new()
        {
            Uid = UidGenerator.CreateUid(),
            Id = CreateNextChapterId(),
            Title = "新章节",
            Description = string.Empty,
            Note = string.Empty,
            Status = Status.Draft,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        if (!_chapterService.AddChapter(chapter)) // TODO：加入保存功能后，移出
        {
            return;
        }

        _chapterContext.Add(chapter);
        ChapterTableRow row = new(chapter);
        Rows.Add(row);
        SelectedRowIndex = Rows.Count - 1;
    }
    
    /// <summary>
    /// 删除选中的章节。
    /// </summary>
    /// <remarks>
    /// 删除顺序为数据库、上下文、表格行。
    /// 删除后优先选中原位置的行；如果删除的是最后一行，则选中前一行。
    /// </remarks>
    [RelayCommand]
    private void DeleteChapter()
    {
        ChapterTableRow? selected = SelectedRow;
        if (selected is null) return;
        
        ChapterInfo? chapter = _chapterContext[selected.Id];
        if (chapter is null) return;
        
        int index = Rows.IndexOf(selected);

        _chapterService.DeleteChapter(chapter); // TODO：加入保存功能后，移出
        _chapterContext.Remove(chapter);
        Rows.RemoveAt(index);

        // 如果删除的是最后一行，则选中前一行，否则选中当前行
        SelectedRowIndex = Rows.Count == 0 ? -1 : Math.Min(index, Rows.Count - 1);
    }
    
    // ================================================================================
    // 私有方法
    // ================================================================================
    
    /// <summary>
    /// 项目打开后初始化章节表格。
    /// </summary>
    private void OnProjectOpened()
    {
        SelectedRowIndex = -1;
        InitializeChapters();
    }

    /// <summary>
    /// 根据当前章节上下文重新生成表格行。
    /// </summary>
    private void InitializeChapters()
    {
        Rows.Clear();
        
        for (int i = 0; i < _chapterContext.Count; i++)
        {
            ChapterInfo chapter = _chapterContext[i];
            Rows.Add(new ChapterTableRow(chapter));
        }
    }
    
    /// <summary>
    /// 创建下一个章节业务 ID。
    /// </summary>
    /// <returns>形如 <c>ch01</c> 的下一个章节业务 ID。</returns>
    private string CreateNextChapterId()
    {
        int maxNumber = 0;

        for (int i = 0; i < _chapterContext.Count; i++)
        {
            ChapterInfo row = _chapterContext[i];
            if (!row.Id.StartsWith("ch", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (int.TryParse(row.Id.AsSpan(2), out int number))
            {
                maxNumber = Math.Max(maxNumber, number);
            }
        }

        return $"ch{maxNumber + 1:00}"; // 两位数
    }
}