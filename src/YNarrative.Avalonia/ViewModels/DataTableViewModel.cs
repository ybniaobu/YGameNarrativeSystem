using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class DataTableViewModel : ViewModelBase
{
    private readonly ChapterService _chapterService;
    
    public DataTableViewModel() : this(
        new ChapterService(new ProjectStorage()))
    {
    }
    
    public DataTableViewModel(ChapterService chapterService)
    {
        _chapterService = chapterService;
        
        SelectedTable = "project"; // 默认选中 "project" 表，触发 LoadChapters() 方法加载章节数据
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
    
    public ObservableCollection<ChapterInfo> Chapters { get; } = new();
    
    [ObservableProperty]
    public partial string? SelectedGlobalTable { get; set; }

    [ObservableProperty]
    public partial string? SelectedChapterTable { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsChaptersSelected))]
    public partial string? SelectedTable { get; set; }
    
    public bool IsChaptersSelected => SelectedTable == "chapters";
    
    partial void OnSelectedGlobalTableChanged(string? value)
    {
        if (value is null)
        {
            return;
        }

        SelectedChapterTable = null;
        SelectedTable = value;
    }

    partial void OnSelectedChapterTableChanged(string? value)
    {
        if (value is null)
        {
            return;
        }

        SelectedGlobalTable = null;
        SelectedTable = value;
    }
    
    partial void OnSelectedTableChanged(string? value)
    {
        LoadChapters();
    }
    
    private void LoadChapters()
    {
        Chapters.Clear();

        if (!IsChaptersSelected)
        {
            return;
        }

        try
        {
            foreach (ChapterInfo chapter in _chapterService.GetChapters())
            {
                Chapters.Add(chapter);
            }
        }
        catch
        {
            Chapters.Clear();
        }
    }
}