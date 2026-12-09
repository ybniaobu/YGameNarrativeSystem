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
/// 表示 <c>line_links</c> 表格中的一行显示数据。
/// </summary>
public partial class LineLinkTableRow : ObservableObject
{
    public long Uid { get; }
    public long? ChapterUid { get; }
    public long? SceneUid { get; }
    public long FromLine { get; private set; }
    public long ToLine { get; private set; }

    [ObservableProperty]
    public partial string FromLineId { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ToLineId { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int Seq { get; set; }

    [ObservableProperty]
    public partial string Label { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Note { get; set; } = string.Empty;

    public LineLinkTableRow(
        LineLinkInfo lineLink,
        KeyedTableData<LineInfo> lineContext)
    {
        Uid = lineLink.Uid;
        ChapterUid = lineLink.ChapterUid;
        SceneUid = lineLink.SceneUid;
        Update(lineLink, lineContext);
    }

    public void Update(
        LineLinkInfo lineLink,
        KeyedTableData<LineInfo> lineContext)
    {
        FromLine = lineLink.FromLine;
        ToLine = lineLink.ToLine;
        FromLineId = lineContext.Items
            .FirstOrDefault(line => line.Uid == lineLink.FromLine)?.Id
            ?? lineLink.FromLine.ToString();
        ToLineId = lineContext.Items
            .FirstOrDefault(line => line.Uid == lineLink.ToLine)?.Id
            ?? lineLink.ToLine.ToString();
        Seq = lineLink.Seq;
        Label = lineLink.Label;
        Note = lineLink.Note;
    }
}

/// <summary>
/// 管理 <c>line_links</c> 表格的章节/场景筛选和连线增删操作。
/// </summary>
public partial class LineLinkTableViewModel : ViewModelBase
{
    private readonly ProjectSessionService _projectSessionService;
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly KeyedTableData<LineInfo> _lineContext;
    private readonly TableData<LineLinkInfo> _lineLinkContext;
    private readonly LineLinkDataService _lineLinkDataService;

    public LineLinkTableViewModel(
        ProjectSessionService projectSessionService,
        LineLinkDataService lineLinkDataService)
    {
        _projectSessionService = projectSessionService;
        _chapterContext = projectSessionService.ChapterData;
        _sceneContext = projectSessionService.SceneData;
        _lineContext = projectSessionService.LineData;
        _lineLinkContext = projectSessionService.LineLinkData;
        _lineLinkDataService = lineLinkDataService;

        _projectSessionService.ProjectOpened += OnProjectOpened;
        _projectSessionService.ProjectClosed += OnProjectClosed;
    }

    public ObservableCollection<LineLinkTableRow> Rows { get; } = new();
    public ObservableCollection<StringOption> ChapterOptions { get; } = new();
    public ObservableCollection<StringOption> SceneOptions { get; } = new();

    [ObservableProperty]
    public partial StringOption? SelectedChapterOption { get; set; }

    [ObservableProperty]
    public partial StringOption? SelectedSceneOption { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRow))]
    public partial LineLinkTableRow? SelectedRow { get; set; }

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
    private void AddLineLink()
    {
        string? sceneId = SelectedSceneOption?.Id;
        bool unassignedScene = string.IsNullOrWhiteSpace(sceneId) ||
                               sceneId == OptionIds.Unassigned;
        bool unassignedChapter = SelectedChapterOption?.Id == OptionIds.Unassigned;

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

        LineInfo[] lines = _lineContext.Items
            .Where(line =>
                unassignedChapter
                    ? line.ChapterUid is null
                    : scene is null || line.SceneUid == scene.Uid)
            .OrderBy(line => line.Id)
            .Take(2)
            .ToArray();

        if (lines.Length < 2)
        {
            return;
        }

        LineLinkInfo lineLink = new()
        {
            Uid = UidGenerator.CreateUid(),
            ChapterUid = chapter?.Uid,
            SceneUid = scene?.Uid,
            FromLine = lines[0].Uid,
            ToLine = lines[1].Uid,
            Seq = NextSeq(lines[0].Uid),
            Label = string.Empty,
            Note = string.Empty
        };

        _lineLinkDataService.AddLineLink(lineLink); // TODO：加入保存功能后，移出

        _lineLinkContext.Add(lineLink);

        LineLinkTableRow row = new(lineLink, _lineContext);
        Rows.Add(row);
        SelectedRowIndex = Rows.Count - 1;
    }

    [RelayCommand]
    private void DeleteLineLink()
    {
        LineLinkTableRow? selected = SelectedRow;

        if (selected is null)
        {
            return;
        }

        LineLinkInfo? lineLink = _lineLinkContext.Items
            .FirstOrDefault(item => item.Uid == selected.Uid);

        if (lineLink is null)
        {
            return;
        }

        int index = Rows.IndexOf(selected);

        _lineLinkDataService.DeleteLineLink(lineLink);
        _lineLinkContext.Remove(lineLink);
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

        for (int i = 0; i < _lineLinkContext.Count; i++)
        {
            LineLinkInfo lineLink = _lineLinkContext[i];

            if (unassignedChapter && lineLink.ChapterUid is not null)
            {
                continue;
            }

            if (chapter is not null && lineLink.ChapterUid != chapter.Uid)
            {
                continue;
            }

            if (unassignedScene && lineLink.SceneUid is not null)
            {
                continue;
            }

            if (scene is not null && lineLink.SceneUid != scene.Uid)
            {
                continue;
            }

            Rows.Add(new LineLinkTableRow(lineLink, _lineContext));
        }
    }

    private int NextSeq(long fromLineUid)
    {
        int maxSeq = 0;

        for (int i = 0; i < _lineLinkContext.Count; i++)
        {
            LineLinkInfo lineLink = _lineLinkContext[i];

            if (lineLink.FromLine == fromLineUid)
            {
                maxSeq = Math.Max(maxSeq, lineLink.Seq);
            }
        }

        return maxSeq + 1;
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
