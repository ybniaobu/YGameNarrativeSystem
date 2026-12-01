using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class DataTableViewModel : ViewModelBase
{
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
    
    [ObservableProperty]
    public partial string? SelectedGlobalTable { get; set; }

    [ObservableProperty]
    public partial string? SelectedChapterTable { get; set; }

    [ObservableProperty]
    public partial string? SelectedTable { get; set; }
    
    public DataTableViewModel()
    {
        SelectedGlobalTable = "project";
    }
    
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
}