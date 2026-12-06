using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

/// <summary>
/// 表示章节详情的 ViewModel，编辑章节信息时使用。
/// </summary>
public partial class ChapterDetailViewModel : ViewModelBase
{
    private readonly ChapterTableViewModel _chapterTable;
    
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    private readonly ChapterService _chapterService;
    
    private readonly LogService _logService;
    
    public ChapterDetailViewModel(
        ChapterTableViewModel chapterTable, 
        ProjectSession projectSession, 
        ChapterService chapterService, 
        LogService logService)
    {
        _chapterTable = chapterTable;
        _chapterTable.PropertyChanged += OnChapterTablePropertyChanged;
        
        _chapterContext = projectSession.ChapterContext;
        
        _chapterService = chapterService;
        
        _logService = logService;
    }
    
    // ================================================================================
    // 观察字段
    // ================================================================================
    
    public ChapterTableRow? SelectedRow => _chapterTable.SelectedRow;
    public bool HasSelectedRow => _chapterTable.HasSelectedRow;
    
    public IReadOnlyList<EnumOption<Status>> StatusOptions { get; } =
    [
        new(Status.Draft, Status.Draft.ToDisplayName()),
        new(Status.Review, Status.Review.ToDisplayName()),
        new(Status.Pending, Status.Pending.ToDisplayName()),
        new(Status.Done, Status.Done.ToDisplayName())
    ];
    
    public long Uid => SelectedRow?.Uid ?? 0;

    public string UpdatedAt => SelectedRow?.UpdatedAt ?? string.Empty;
    
    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Title { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Note { get; set; } = string.Empty;

    [ObservableProperty]
    public partial EnumOption<Status>? ChapterStatus { get; set; }
    
    // ================================================================================
    // 命令
    // ================================================================================
    
    /// <summary>
    /// 保存选中章节的编辑内容。
    /// </summary>
    /// <remarks>
    /// 保存至项目数据库成功后，更新章节上下文和选中章节的显示内容。
    /// </remarks>
    [RelayCommand]
    private void Save()
    {
        if (!HasSelectedRow) return;
        
        ChapterInfo? chapter = _chapterContext[SelectedRow!.Id];
        if (chapter is null)
        {
            _logService.Error("保存失败：未找到章节信息");
            return;
        }

        try
        {
            string oldId = chapter.Id;
            
            chapter.Id = Id.Trim();
            chapter.Title = Title.Trim();
            chapter.Description = Description.Trim();
            chapter.Note = Note.Trim();
            chapter.Status = ChapterStatus?.Value ?? Status.Draft;
            chapter.UpdatedAt = DateTimeOffset.UtcNow;
            
            _chapterService.UpdateChapter(chapter); // TODO：加入保存功能后，移出
            
            _chapterContext.UpdateKey(chapter, oldId);
            SelectedRow.Update(chapter);
            OnPropertyChanged(nameof(UpdatedAt));
            
            _logService.Info("已保存");
        }
        catch (Exception e)
        {
            _logService.Error($"保存失败：{e.Message}");
        }
    }
    
    // ================================================================================
    // 私有方法
    // ================================================================================
    
    /// <summary>
    /// 当章节表格的属性发生变化时触发。
    /// </summary>
    /// <param name="sender">触发事件的对象。</param>
    /// <param name="e">属性变化的事件参数。</param>
    private void OnChapterTablePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ChapterTableViewModel.SelectedRow))
        {
            OnPropertyChanged(nameof(SelectedRow));
            OnPropertyChanged(nameof(HasSelectedRow));
            OnPropertyChanged(nameof(Uid));
            OnPropertyChanged(nameof(UpdatedAt));
            
            LoadFromSelection();
        }
    }
    
    /// <summary>
    /// 根据当前选中的章节表格行加载章节详情。
    /// </summary>
    private void LoadFromSelection()
    {
        ChapterTableRow? selected = SelectedRow;

        if (selected is null)
        {
            Id = string.Empty;
            Title = string.Empty;
            Description = string.Empty;
            Note = string.Empty;
            ChapterStatus = null;
            return;
        }

        Id = selected.Id;
        Title = selected.Title;
        Description = selected.Description;
        Note = selected.Note;
        ChapterStatus = StatusOptions.FirstOrDefault(option => option.Value == selected.Status);
    }
}