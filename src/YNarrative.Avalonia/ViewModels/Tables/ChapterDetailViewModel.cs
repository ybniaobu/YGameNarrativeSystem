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
    
    public ChapterTableRow? SelectedChapter => _chapterTable.SelectedChapter;
    public bool HasSelectedChapter => _chapterTable.HasSelectedChapter;
    
    public IReadOnlyList<EnumOption<Status>> StatusOptions { get; } =
    [
        new(Status.Draft, Status.Draft.ToDisplayName()),
        new(Status.Review, Status.Review.ToDisplayName()),
        new(Status.Pending, Status.Pending.ToDisplayName()),
        new(Status.Done, Status.Done.ToDisplayName())
    ];
    
    public long Uid => SelectedChapter?.Uid ?? 0;

    public string UpdatedAt => SelectedChapter?.UpdatedAt ?? string.Empty;
    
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
    
    [RelayCommand]
    private void Save()
    {
        if (!HasSelectedChapter) return;
        
        ChapterInfo? chapter = _chapterContext[SelectedChapter!.Id];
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
            
            _chapterService.UpdateChapter(chapter);
            
            _chapterContext.UpdateKey(chapter, oldId);
            SelectedChapter.Update(chapter);
            OnPropertyChanged(nameof(UpdatedAt));
            
            _logService.Info("已保存");
        }
        catch (Exception e)
        {
            _logService.Error($"保存失败：{e.Message}");
        }
    }
    
    private void OnChapterTablePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ChapterTableViewModel.SelectedChapter))
        {
            OnPropertyChanged(nameof(SelectedChapter));
            OnPropertyChanged(nameof(HasSelectedChapter));
            OnPropertyChanged(nameof(Uid));
            OnPropertyChanged(nameof(UpdatedAt));
            
            LoadFromSelection();
        }
    }
    
    private void LoadFromSelection()
    {
        ChapterTableRow? selected = SelectedChapter;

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