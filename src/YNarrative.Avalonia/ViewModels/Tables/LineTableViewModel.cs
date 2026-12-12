using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Models.Utilities;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

/// <summary>
/// 表示 <c>lines</c> 表格中的一行显示数据，供 TableView 绑定。
/// </summary>
/// <remarks>
/// 该类只负责显示，数据仍以 <see cref="LineInfo"/> 为准
/// TODO: 未来大型表格可能需要使用虚拟化技术来优化性能。
/// </remarks>
public partial class LineTableRow : ObservableObject
{
    public long Uid { get; }

    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial long? ChapterUid { get; set; }
    
    [ObservableProperty]
    public partial long? SceneUid { get; set; }
    
    [ObservableProperty]
    public partial long? CharacterUid { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayTypeText))]
    public partial LineDisplayType DisplayType { get; set; }

    public string DisplayTypeText => DisplayType.ToDisplayName();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FlowTypeText))]
    public partial LineFlowType FlowType { get; set; }

    public string FlowTypeText => FlowType.ToDisplayName();

    [ObservableProperty]
    public partial string DefaultText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool Once { get; set; }

    [ObservableProperty]
    public partial string VisibleIf { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EnabledIf { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Note { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Color { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PositionText))]
    public partial float PosX { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PositionText))]
    public partial float PosY { get; set; }
    
    public string PositionText => $"({PosX:F2}, {PosY:F2})";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    public partial Status Status { get; set; }

    public string StatusText => Status.ToDisplayName();

    /// <summary>
    /// 使用台词数据初始化表格行。
    /// </summary>
    /// <param name="line">台词数据。</param>
    public LineTableRow(LineInfo line)
    {
        Uid = line.Uid;
        Update(line);
    }

    /// <summary>
    /// 使用最新的场景连线数据更新当前行。
    /// </summary>
    /// <param name="line">最新的场景连线数据。</param>
    public void Update(LineInfo line)
    {
        Id = line.Id;
        ChapterUid = line.ChapterUid;
        SceneUid = line.SceneUid;
        CharacterUid = line.CharacterUid;
        DisplayType = line.DisplayType;
        FlowType = line.FlowType;
        DefaultText = line.DefaultText;
        Once = line.Once;
        VisibleIf = line.VisibleIf;
        EnabledIf = line.EnabledIf;
        Note = line.Note;
        Color = line.Color;
        PosX = line.PosX;
        PosY = line.PosY;
        Status = line.Status;
    }
}

/// <summary>
/// 表示 <c>lines</c> 表格的 ViewModel，负责管理表格行的显示和操作。
/// </summary>
public partial class LineTableViewModel : ViewModelBase
{
    private readonly KeyedTableData<ChapterInfo> _chapterData;
    private readonly KeyedTableData<CharacterInfo> _characterData;
    private readonly KeyedTableData<SceneInfo> _sceneData;
    private readonly KeyedTableData<LineInfo> _lineData;
    
    private readonly ProjectSessionService _projectSessionService;
    private readonly LineDataService _lineDataService;
    private readonly LogService _logService;

    public LineTableViewModel(
        ProjectSessionService projectSessionService, 
        LineDataService lineDataService, 
        LogService logService)
    {
        _chapterData = projectSessionService.ChapterData;
        _characterData = projectSessionService.CharacterData;
        _sceneData = projectSessionService.SceneData;
        _lineData = projectSessionService.LineData;
        
        _projectSessionService = projectSessionService;
        _lineDataService = lineDataService;
        _logService = logService;

        _projectSessionService.ProjectOpened += OnProjectOpened;
        _projectSessionService.ProjectClosed += OnProjectClosed;
    }
    
    // ================================================================================
    // 观察字段
    // ================================================================================

    public ObservableCollection<LineTableRow> Rows { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRow))]
    public partial LineTableRow? SelectedRow { get; set; }

    [ObservableProperty]
    public partial int SelectedRowIndex { get; set; } = -1;

    public bool HasSelectedRow => SelectedRow is not null;
    
    public ObservableCollection<StringOption> ChapterOptions { get; } = new();
    public ObservableCollection<StringOption> SceneOptions { get; } = new();
    
    [ObservableProperty]
    public partial StringOption? SelectedChapterOption { get; set; }

    [ObservableProperty]
    public partial StringOption? SelectedSceneOption { get; set; }
    
    // ================================================================================
    // 命令
    // ================================================================================

    /// <summary>
    /// 添加新台词。
    /// </summary>
    /// <remarks>
    /// 选中场景时自动生成 <c>ch*_s*_l*</c> 格式的业务 ID，全部或未归档时生成 <c>ch00_s0000_l000000</c>。
    /// 写入数据库后同步写入 <see cref="ProjectSessionService.LineData"/> 和 <see cref="Rows"/>，并选中新行。
    /// </remarks>
    [RelayCommand]
    private void AddLine()
    {
        if (SelectedSceneOption is null) return;
        if (SelectedChapterOption is null) return;
        
        string sceneId = SelectedSceneOption.Id;
        string chapterId = SelectedChapterOption.Id;
        bool sceneUnassigned = sceneId == OptionIds.Unassigned || sceneId == OptionIds.All;
        bool chapterUnassigned = chapterId == OptionIds.Unassigned || chapterId == OptionIds.All;
        SceneInfo? scene = sceneUnassigned ? null : _sceneData[sceneId];
        ChapterInfo? chapter = chapterUnassigned ? null : _chapterData[chapterId];

        LineInfo line = new()
        {
            Uid = UidGenerator.CreateUid(),
            Id = NextLineId(scene?.Id), // 【书签】加入场景未选择但章节已选择的情况
            ChapterUid = sceneUnassigned ? chapter?.Uid : scene?.ChapterUid,
            SceneUid = scene?.Uid,
            DisplayType = LineDisplayType.Common,
            FlowType = LineFlowType.Next,
            CharacterUid = null,
            DefaultText = string.Empty,
            Once = false,
            VisibleIf = string.Empty,
            EnabledIf = string.Empty,
            Note = string.Empty,
            Color = string.Empty,
            PosX = 0,
            PosY = 0,
            Status = Status.Draft
        };

        _lineDataService.AddLine(line); // TODO：加入保存功能后，移出

        _lineData.Add(line);

        LineTableRow row = new(line);
        Rows.Add(row);
        SelectedRowIndex = Rows.Count - 1;
    }

    [RelayCommand]
    private void DeleteLine()
    {
        LineTableRow? selected = SelectedRow;

        if (selected is null)
        {
            return;
        }

        LineInfo? line = _lineData[selected.Id];

        if (line is null)
        {
            return;
        }

        int index = Rows.IndexOf(selected);

        _lineDataService.DeleteLine(line);
        _lineData.Remove(line);
        Rows.RemoveAt(index);

        SelectedRowIndex = Rows.Count == 0
            ? -1
            : Math.Min(index, Rows.Count - 1);
    }

    private void OnProjectOpened()
    {
        RefreshChapterOptions();
    }

    private void OnProjectClosed()
    {
        SelectedRow = null;
        SelectedRowIndex = -1;
        Rows.Clear();
        ChapterOptions.Clear();
        SceneOptions.Clear();
        SelectedChapterOption = null;
        SelectedSceneOption = null;
    }
    
    public void RefreshChapterOptions()
    {
        string? selectedChapterId = SelectedChapterOption?.Id;

        ChapterOptions.Clear();
        ChapterOptions.Add(new StringOption(null, "全部章节"));
        ChapterOptions.Add(new StringOption(OptionIds.Unassigned, "未归档"));

        for (int i = 0; i < _chapterData.Count; i++)
        {
            ChapterInfo chapter = _chapterData[i];
            ChapterOptions.Add(new StringOption(chapter.Id, $"{chapter.Id} {chapter.Title}"));
        }

        SelectedChapterOption = ChapterOptions.FirstOrDefault(option => option.Id == selectedChapterId)
                                ?? ChapterOptions[0];

        RefreshSceneOptions();
    }

    private void RefreshSceneOptions()
    {
        string? selectedSceneId = SelectedSceneOption?.Id;
        string? chapterId = SelectedChapterOption?.Id;
        bool unassignedChapter = chapterId == OptionIds.Unassigned;

        ChapterInfo? chapter = string.IsNullOrWhiteSpace(chapterId) || unassignedChapter
            ? null
            : _chapterData[chapterId];

        SceneOptions.Clear();
        SceneOptions.Add(new StringOption(null, "全部场景"));
        SceneOptions.Add(new StringOption(OptionIds.Unassigned, "未归档场景"));

        for (int i = 0; i < _sceneData.Count; i++)
        {
            SceneInfo scene = _sceneData[i];

            if (unassignedChapter && scene.ChapterUid is not null)
            {
                continue;
            }

            if (chapter is not null && scene.ChapterUid != chapter.Uid)
            {
                continue;
            }

            SceneOptions.Add(new StringOption(scene.Id, $"{scene.Id} {scene.Title}"));
        }

        SelectedSceneOption = SceneOptions.FirstOrDefault(option => option.Id == selectedSceneId)
            ?? SceneOptions[0];

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string? chapterId = SelectedChapterOption?.Id;
        string? sceneId = SelectedSceneOption?.Id;
        bool unassignedChapter = chapterId == OptionIds.Unassigned;
        bool unassignedScene = sceneId == OptionIds.Unassigned;

        ChapterInfo? chapter = string.IsNullOrWhiteSpace(chapterId) || unassignedChapter
            ? null
            : _chapterData[chapterId];
        SceneInfo? scene = string.IsNullOrWhiteSpace(sceneId) || unassignedScene
            ? null
            : _sceneData[sceneId];

        SelectedRow = null;
        SelectedRowIndex = -1;
        Rows.Clear();

        for (int i = 0; i < _lineData.Count; i++)
        {
            LineInfo line = _lineData[i];

            if (unassignedChapter && line.ChapterUid is not null)
            {
                continue;
            }

            if (chapter is not null && line.ChapterUid != chapter.Uid)
            {
                continue;
            }

            if (unassignedScene && line.SceneUid is not null)
            {
                continue;
            }

            if (scene is not null && line.SceneUid != scene.Uid)
            {
                continue;
            }

            Rows.Add(new LineTableRow(line));
        }
    }

    private string NextLineId(string? sceneId)
    {
        string prefix = string.IsNullOrWhiteSpace(sceneId)
            ? "ch00_s0000_l"
            : $"{sceneId}_l";
        int maxNumber = 0;

        for (int i = 0; i < _lineData.Count; i++)
        {
            LineInfo line = _lineData[i];

            if (!line.Id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (int.TryParse(line.Id.AsSpan(prefix.Length), out int number))
            {
                maxNumber = Math.Max(maxNumber, number);
            }
        }

        return $"{prefix}{maxNumber + 1:000000}";
    }

    partial void OnSelectedChapterOptionChanged(StringOption? value)
    {
        RefreshSceneOptions();
    }

    partial void OnSelectedSceneOptionChanged(StringOption? value)
    {
        ApplyFilter();
    }
}
