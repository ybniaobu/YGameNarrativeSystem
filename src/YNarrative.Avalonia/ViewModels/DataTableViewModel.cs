using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;
using YNarrative.Avalonia.ViewModels.Tables;

namespace YNarrative.Avalonia.ViewModels;

public partial class DataTableViewModel : ViewModelBase
{
    public ProjectTableViewModel ProjectTable { get; }
    public ChapterTableViewModel ChapterTable { get; }
    
    public DataTableViewModel() : this(
        new ProjectSession(),
        new ChapterService(new ProjectStorage()))
    {
    }
    
    public DataTableViewModel(ProjectSession projectSession, ChapterService chapterService)
    {
        ProjectTable = new ProjectTableViewModel(projectSession);
        ChapterTable = new ChapterTableViewModel(chapterService, projectSession);
        
        SelectedGlobalTable = "project";
    }
    
    // ================================================================================
    // 选项
    // ================================================================================
    
    public IReadOnlyList<string> GlobalTables { get; } =
    [
        "project",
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
    // 状态
    // ================================================================================
    
    [ObservableProperty]
    public partial string? SelectedGlobalTable { get; set; }

    [ObservableProperty]
    public partial string? SelectedChapterTable { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsProjectTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsChaptersTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsOtherTableSelected))]
    public partial string? SelectedTable { get; set; }
    
    public bool IsProjectTableSelected => SelectedTable == "project";
    public bool IsChaptersTableSelected => SelectedTable == "chapters";
    public bool IsOtherTableSelected => !IsProjectTableSelected && !IsChaptersTableSelected;
    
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
}