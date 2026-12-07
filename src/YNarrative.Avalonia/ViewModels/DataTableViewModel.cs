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
    
    public CharacterTableViewModel CharacterTable { get; }
    public CharacterDetailViewModel CharacterDetail { get; }
    
    public SceneTableViewModel SceneTable { get; }
    public SceneDetailViewModel SceneDetail { get; }
    
    public SceneLinkTableViewModel SceneLinkTable { get; }
    public SceneLinkDetailViewModel SceneLinkDetail { get; }
    
    public LineTableViewModel LineTable { get; }
    public LineDetailViewModel LineDetail { get; }
    
    public LineLinkTableViewModel LineLinkTable { get; }
    public LineLinkDetailViewModel LineLinkDetail { get; }
    
    public DataTableViewModel() : this(
        new ProjectSession(),
        new ChapterService(new ProjectStorage()),
        new CharacterService(new ProjectStorage()),
        new SceneService(new ProjectStorage()),
        new SceneLinkService(new ProjectStorage()),
        new LineService(new ProjectStorage()),
        new LineLinkService(new ProjectStorage()),
        new LogService())
    {
    }
    
    public DataTableViewModel(
        ProjectSession projectSession,
        ChapterService chapterService,
        CharacterService characterService,
        SceneService sceneService,
        SceneLinkService sceneLinkService,
        LineService lineService,
        LineLinkService lineLinkService,
        LogService logService)
    {
        ChapterTable = new ChapterTableViewModel(projectSession, chapterService);
        ChapterDetail = new ChapterDetailViewModel(ChapterTable, projectSession, chapterService, logService);
        
        CharacterTable = new CharacterTableViewModel(projectSession, characterService);
        CharacterDetail = new CharacterDetailViewModel(CharacterTable, projectSession, characterService, logService);
        
        SceneTable = new SceneTableViewModel(projectSession, sceneService);
        SceneDetail = new SceneDetailViewModel(SceneTable, projectSession, sceneService, logService);
        
        SceneLinkTable = new SceneLinkTableViewModel(projectSession, sceneLinkService);
        SceneLinkDetail = new SceneLinkDetailViewModel(
            SceneLinkTable,
            projectSession,
            sceneLinkService,
            logService);
        
        LineTable = new LineTableViewModel(projectSession, lineService);
        LineDetail = new LineDetailViewModel(
            LineTable,
            projectSession,
            lineService,
            logService);
        
        LineLinkTable = new LineLinkTableViewModel(projectSession, lineLinkService);
        LineLinkDetail = new LineLinkDetailViewModel(
            LineLinkTable,
            projectSession,
            lineLinkService,
            logService);
        
        SelectedGlobalTable = "chapters";
    }
    
    // ================================================================================
    // 选项
    // ================================================================================
    
    public string[] GlobalTables { get; } =
    [
        "chapters",
        "characters",
        "variables",
        "conditions",
        "effects"
    ];
    
    public string[] ChapterTables { get; } =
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
    [NotifyPropertyChangedFor(nameof(IsCharactersTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsScenesTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsSceneLinksTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsLinesTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsLineLinksTableSelected))]
    [NotifyPropertyChangedFor(nameof(IsOtherTableSelected))]
    [NotifyPropertyChangedFor(nameof(CurrentDetail))]
    [NotifyPropertyChangedFor(nameof(HasCurrentDetail))]
    public partial string? SelectedTable { get; set; }
    
    public bool IsChaptersTableSelected => SelectedTable == "chapters";
    public bool IsCharactersTableSelected => SelectedTable == "characters";
    public bool IsScenesTableSelected => SelectedTable == "scenes";
    public bool IsSceneLinksTableSelected => SelectedTable == "scene_links";
    public bool IsLinesTableSelected => SelectedTable == "lines";
    public bool IsLineLinksTableSelected => SelectedTable == "line_links";
    public bool IsOtherTableSelected =>
        !IsChaptersTableSelected &&
        !IsCharactersTableSelected &&
        !IsScenesTableSelected &&
        !IsSceneLinksTableSelected &&
        !IsLinesTableSelected &&
        !IsLineLinksTableSelected;
    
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

    partial void OnSelectedTableChanged(string? value)
    {
        if (value == "scenes")
        {
            SceneTable.RefreshChapterOptions();
        }
        else if (value == "scene_links")
        {
            SceneLinkTable.RefreshChapterOptions();
        }
        else if (value == "lines")
        {
            LineTable.RefreshChapterOptions();
        }
        else if (value == "line_links")
        {
            LineLinkTable.RefreshChapterOptions();
        }
    }
    
    // ================================================================================
    // 侧边栏状态
    // ================================================================================
    
    public object? CurrentDetail => SelectedTable switch
    {
        "chapters" => ChapterDetail,
        "characters" => CharacterDetail,
        "scenes" => SceneDetail,
        "scene_links" => SceneLinkDetail,
        "lines" => LineDetail,
        "line_links" => LineLinkDetail,
        _ => null
    };
    
    public bool HasCurrentDetail => CurrentDetail is not null;
}