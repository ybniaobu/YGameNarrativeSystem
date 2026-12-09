using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Models.Utilities;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

public partial class LineTableRow : ObservableObject
{
    public long Uid { get; }

    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;
    
    public long? ChapterUid { get; private set; }
    public long? SceneUid { get; private set; }

    [ObservableProperty]
    public partial string SceneId { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string? CharacterId { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string CharacterName { get; set; } = string.Empty;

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
    public partial double PosX { get; set; }

    [ObservableProperty]
    public partial double PosY { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    public partial Status Status { get; set; }

    public string StatusText => Status.ToDisplayName();

    public LineTableRow(
        LineInfo line,
        KeyedTableData<SceneInfo> sceneContext,
        KeyedTableData<CharacterInfo> characterContext)
    {
        Uid = line.Uid;
        ChapterUid = line.ChapterUid;
        SceneUid = line.SceneUid;
        Update(line, sceneContext, characterContext);
    }

    public void Update(
        LineInfo line,
        KeyedTableData<SceneInfo> sceneContext,
        KeyedTableData<CharacterInfo> characterContext)
    {
        ChapterUid = line.ChapterUid;
        SceneUid = line.SceneUid;
        Id = line.Id;
        SceneId = sceneContext.Items
            .FirstOrDefault(scene => scene.Uid == line.SceneUid)?.Id
            ?? string.Empty;
        CharacterInfo? character = line.CharacterUid is long characterUid
            ? characterContext.Items.FirstOrDefault(item => item.Uid == characterUid)
            : null;
        CharacterId = character?.Id ?? string.Empty;
        CharacterName = character?.Name ?? string.Empty;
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

public partial class LineTableViewModel : ViewModelBase
{
    private readonly ProjectSessionService _projectSessionService;
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly KeyedTableData<CharacterInfo> _characterContext;
    private readonly KeyedTableData<LineInfo> _lineContext;
    private readonly LineDataService _lineDataService;

    public LineTableViewModel(ProjectSessionService projectSessionService, LineDataService lineDataService)
    {
        _projectSessionService = projectSessionService;
        _chapterContext = projectSessionService.ChapterData;
        _sceneContext = projectSessionService.SceneData;
        _characterContext = projectSessionService.CharacterData;
        _lineContext = projectSessionService.LineData;
        _lineDataService = lineDataService;

        _projectSessionService.ProjectOpened += OnProjectOpened;
        _projectSessionService.ProjectClosed += OnProjectClosed;
    }

    public ObservableCollection<LineTableRow> Rows { get; } = new();
    public ObservableCollection<StringOption> ChapterOptions { get; } = new();
    public ObservableCollection<StringOption> SceneOptions { get; } = new();

    [ObservableProperty]
    public partial StringOption? SelectedChapterOption { get; set; }

    [ObservableProperty]
    public partial StringOption? SelectedSceneOption { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRow))]
    public partial LineTableRow? SelectedRow { get; set; }

    [ObservableProperty]
    public partial int SelectedRowIndex { get; set; } = -1;

    public bool HasSelectedRow => SelectedRow is not null;

    public void RefreshChapterOptions()
    {
        string? selectedChapterId = SelectedChapterOption?.Id;

        ChapterOptions.Clear();
        ChapterOptions.Add(new StringOption(null, "全部章节"));
        ChapterOptions.Add(new StringOption(OptionIds.Unassigned, "未归档"));

        for (int i = 0; i < _chapterContext.Count; i++)
        {
            ChapterInfo chapter = _chapterContext[i];
            ChapterOptions.Add(new StringOption(chapter.Id, $"{chapter.Id} {chapter.Title}"));
        }

        SelectedChapterOption = ChapterOptions.FirstOrDefault(option => option.Id == selectedChapterId)
            ?? ChapterOptions[0];

        RefreshSceneOptions();
    }

    [RelayCommand]
    private void AddLine()
    {
        string? sceneId = SelectedSceneOption?.Id;
        bool unassignedScene = string.IsNullOrWhiteSpace(sceneId) ||
                               sceneId == OptionIds.Unassigned;

        SceneInfo? scene = unassignedScene
            ? null
            : _sceneContext[sceneId!];

        if (!unassignedScene && scene is null)
        {
            return;
        }

        ChapterInfo? chapter = scene?.ChapterUid is long chapterUid
            ? _chapterContext.Items.FirstOrDefault(item => item.Uid == chapterUid)
            : null;

        LineInfo line = new()
        {
            Uid = UidGenerator.CreateUid(),
            Id = NextLineId(scene?.Id),
            ChapterUid = chapter?.Uid,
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

        _lineContext.Add(line);

        LineTableRow row = new(line, _sceneContext, _characterContext);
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

        LineInfo? line = _lineContext[selected.Id];

        if (line is null)
        {
            return;
        }

        int index = Rows.IndexOf(selected);

        _lineDataService.DeleteLine(line);
        _lineContext.Remove(line);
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

    private void RefreshSceneOptions()
    {
        string? selectedSceneId = SelectedSceneOption?.Id;
        string? chapterId = SelectedChapterOption?.Id;
        bool unassignedChapter = chapterId == OptionIds.Unassigned;

        ChapterInfo? chapter = string.IsNullOrWhiteSpace(chapterId) || unassignedChapter
            ? null
            : _chapterContext[chapterId];

        SceneOptions.Clear();
        SceneOptions.Add(new StringOption(null, "全部场景"));
        SceneOptions.Add(new StringOption(OptionIds.Unassigned, "未归档场景"));

        for (int i = 0; i < _sceneContext.Count; i++)
        {
            SceneInfo scene = _sceneContext[i];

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
            : _chapterContext[chapterId];
        SceneInfo? scene = string.IsNullOrWhiteSpace(sceneId) || unassignedScene
            ? null
            : _sceneContext[sceneId];

        SelectedRow = null;
        SelectedRowIndex = -1;
        Rows.Clear();

        for (int i = 0; i < _lineContext.Count; i++)
        {
            LineInfo line = _lineContext[i];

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

            Rows.Add(new LineTableRow(line, _sceneContext, _characterContext));
        }
    }

    private string NextLineId(string? sceneId)
    {
        string prefix = string.IsNullOrWhiteSpace(sceneId)
            ? "ch00_s0000_l"
            : $"{sceneId}_l";
        int maxNumber = 0;

        for (int i = 0; i < _lineContext.Count; i++)
        {
            LineInfo line = _lineContext[i];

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
