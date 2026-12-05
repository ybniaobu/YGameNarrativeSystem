using System;
using System.Linq;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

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
    
    public ChapterTableRow(ChapterInfo chapter)
    {
        Uid = chapter.Uid;
        Update(chapter);
    }
    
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
    [NotifyPropertyChangedFor(nameof(HasSelectedChapter))]
    public partial ChapterTableRow? SelectedChapter { get; set; }
    
    public bool HasSelectedChapter => SelectedChapter is not null;
    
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

        if (!_chapterService.AddChapter(chapter))
        {
            return;
        }

        _chapterContext.Add(chapter);
        ChapterTableRow row = new(chapter);
        Rows.Add(row);
        SelectedChapter = row;
    }
    
    // ================================================================================
    // 私有方法
    // ================================================================================
    
    private void OnProjectOpened()
    {
        SelectedChapter = null;
        UpdateChapters();
    }

    private void UpdateChapters()
    {
        Rows.Clear();
        
        for (int i = 0; i < _chapterContext.Count; i++)
        {
            ChapterInfo chapter = _chapterContext[i];
            Rows.Add(new ChapterTableRow(chapter));
        }
    }
    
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

        return $"ch{maxNumber + 1:00}";
    }
}