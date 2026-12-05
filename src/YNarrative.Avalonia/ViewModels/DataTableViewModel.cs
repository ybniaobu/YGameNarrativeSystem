using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;
using YNarrative.Avalonia.ViewModels.Tables;

namespace YNarrative.Avalonia.ViewModels;

public partial class DataTableViewModel : ViewModelBase
{
    public ChapterTableViewModel ChapterTable { get; }
    public ChapterDetailViewModel ChapterDetail { get; }
    
    public DataTableViewModel() : this(
        new ProjectSession(),
        new ChapterService(new ProjectStorage()),
        new LogService())
    {
    }
    
    public DataTableViewModel(ProjectSession projectSession, ChapterService chapterService, LogService logService)
    {
        ChapterTable = new ChapterTableViewModel(projectSession, chapterService);
        ChapterDetail = new ChapterDetailViewModel(ChapterTable, projectSession, chapterService, logService);
        
        SelectedGlobalTable = "chapters";
    }
    
    // ================================================================================
    // 选项
    // ================================================================================
    
    public IReadOnlyList<string> GlobalTables { get; } =
    [
        "chapters",
        "characters",
        "variables",
        "conditions",
        "effects"
    ];
    
    public IReadOnlyList<string> ChapterTables { get; } =
    [
        "scenes",
        "scene_links",
        "lines",
        "line_links",
        "line_locale"
    ];
    
    // ================================================================================
    // 数据表状态
    // ================================================================================
    
    [ObservableProperty]
    public partial string? SelectedGlobalTable { get; set; }

    [ObservableProperty]
    public partial string? SelectedChapterTable { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsChaptersTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsOtherTableSelected))]
    [NotifyPropertyChangedFor(nameof(CurrentDetail))]
    [NotifyPropertyChangedFor(nameof(HasCurrentDetail))]
    public partial string? SelectedTable { get; set; }
    
    public bool IsChaptersTableSelected => SelectedTable == "chapters";
    public bool IsOtherTableSelected => !IsChaptersTableSelected;
    
    partial void OnSelectedGlobalTableChanged(string? value)
    {
        if (value is null) return;
        
        SelectedChapterTable = null;
        SelectedTable = value;
    }

    partial void OnSelectedChapterTableChanged(string? value)
    {
        if (value is null) return;

        SelectedGlobalTable = null;
        SelectedTable = value;
    }
    
    // ================================================================================
    // 侧边栏状态
    // ================================================================================
    
    public object? CurrentDetail => IsChaptersTableSelected ? ChapterDetail : null;
    
    public bool HasCurrentDetail => CurrentDetail is not null;
}