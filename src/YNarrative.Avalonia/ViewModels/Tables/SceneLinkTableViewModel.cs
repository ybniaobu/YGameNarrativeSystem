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
/// 表示 <c>scenes_links</c> 表格中的一行显示数据，供 TableView 绑定。
/// </summary>
/// <remarks>
/// 该类只负责显示，数据仍以 <see cref="SceneLinkInfo"/> 为准
/// TODO: 未来大型表格可能需要使用虚拟化技术来优化性能。
/// </remarks>
public partial class SceneLinkTableRow : ObservableObject
{
    public long Uid { get; }
    
    [ObservableProperty]
    public partial long? ChapterUid { get; set; }
    
    [ObservableProperty]
    public partial long FromScene { get; set; }
    
    [ObservableProperty]
    public partial long ToScene { get; set; }
    
    [ObservableProperty]
    public partial string Label { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Color { get; set; } = string.Empty;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StyleText))]
    public partial LinkStyle Style { get; set; } = LinkStyle.Solid;
    
    public string StyleText => Style.ToDisplayName();

    /// <summary>
    /// 使用场景连线数据初始化表格行。
    /// </summary>
    /// <param name="sceneLink">场景连线。</param>
    public SceneLinkTableRow(SceneLinkInfo sceneLink)
    {
        Uid = sceneLink.Uid;
        Update(sceneLink);
    }

    /// <summary>
    /// 使用最新的场景连线数据更新当前行。
    /// </summary>
    /// <param name="sceneLink">最新的场景连线。</param>
    public void Update(SceneLinkInfo sceneLink)
    {
        ChapterUid = sceneLink.ChapterUid;
        FromScene = sceneLink.FromScene;
        ToScene = sceneLink.ToScene;
        Label = sceneLink.Label;
        Description = sceneLink.Description;
        Color = sceneLink.Color;
        Style = sceneLink.Style;
    }
}

/// <summary>
/// 表示 <c>scene_links</c> 表格的 ViewModel，负责管理表格行的显示和操作。
/// </summary>
public partial class SceneLinkTableViewModel : ViewModelBase
{
    private readonly KeyedTableData<ChapterInfo> _chapterData;
    private readonly KeyedTableData<SceneInfo> _sceneData;
    private readonly TableData<SceneLinkInfo> _sceneLinkData;
    
    private readonly ProjectSessionService _projectSessionService;
    private readonly SceneLinkDataService _sceneLinkDataService;
    private readonly LogService _logService;
    
    public SceneLinkTableViewModel(
        ProjectSessionService projectSessionService,
        SceneLinkDataService sceneLinkDataService,
        LogService logService)
    {
        _chapterData = projectSessionService.ChapterData;
        _sceneData = projectSessionService.SceneData;
        _sceneLinkData = projectSessionService.SceneLinkData;
        
        _projectSessionService = projectSessionService;
        _sceneLinkDataService = sceneLinkDataService;
        _logService = logService;

        _projectSessionService.ProjectOpened += OnProjectOpened;
        _projectSessionService.ProjectClosed += OnProjectClosed;
    }
    
    // ================================================================================
    // 观察字段
    // ================================================================================
    
    public ObservableCollection<SceneLinkTableRow> Rows { get; } = new();
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRow))]
    public partial SceneLinkTableRow? SelectedRow { get; set; }
    
    [ObservableProperty]
    public partial int SelectedRowIndex { get; set; } = -1;
    
    public bool HasSelectedRow => SelectedRow is not null;
    
    public ObservableCollection<StringOption> ChapterOptions { get; } = new();
    
    [ObservableProperty]
    public partial StringOption? SelectedChapterOption { get; set; }
    
    // ================================================================================
    // 命令
    // ================================================================================

    /// <summary>
    /// 重新生成章节筛选选项并保留当前筛选章节。
    /// </summary>
    public void RefreshChapterOptions()
    {
        string? selectedChapterId = SelectedChapterOption?.Id;

        ChapterOptions.Clear();
        ChapterOptions.Add(new StringOption(null, "全部章节"));
        ChapterOptions.Add(new StringOption(OptionIds.Unassigned, "未归档"));

        for (int i = 0; i < _chapterData.Count; i++)
        {
            ChapterInfo chapter = _chapterData[i];
            ChapterOptions.Add(new StringOption(
                chapter.Id,
                $"{chapter.Id} {chapter.Title}"));
        }

        SelectedChapterOption = ChapterOptions.FirstOrDefault(
            option => option.Id == selectedChapterId)
            ?? ChapterOptions[0];

        ApplyFilter();
    }

    /// <summary>
    /// 新增一条场景连线。
    /// </summary>
    /// <remarks>
    /// 选择具体章节时连接该章节的前两个场景；
    /// 未选择具体章节时连接全部场景中的前两个。
    /// </remarks>
    [RelayCommand]
    private void AddSceneLink()
    {
        string? chapterId = SelectedChapterOption?.Id;
        bool unassigned = chapterId == OptionIds.Unassigned;

        ChapterInfo? chapter = string.IsNullOrWhiteSpace(chapterId) || unassigned
            ? null
            : _chapterData[chapterId];

        if (!unassigned && !string.IsNullOrWhiteSpace(chapterId) && chapter is null)
        {
            return;
        }

        SceneInfo[] scenes = _sceneData.Items
            .Where(scene =>
                unassigned
                    ? scene.ChapterUid is null
                    : chapter is null || scene.ChapterUid == chapter.Uid)
            .OrderBy(scene => scene.Id)
            .Take(2)
            .ToArray();

        if (scenes.Length < 2)
        {
            return;
        }

        SceneLinkInfo sceneLink = new()
        {
            Uid = UidGenerator.CreateUid(),
            ChapterUid = chapter?.Uid,
            FromScene = scenes[0].Uid,
            ToScene = scenes[1].Uid,
            Label = string.Empty,
            Description = string.Empty,
            Color = string.Empty,
            Style = LinkStyle.Solid
        };

        _sceneLinkDataService.AddSceneLink(sceneLink); // TODO：加入保存功能后，移出

        _sceneLinkData.Add(sceneLink);

        SceneLinkTableRow row = new(sceneLink);
        Rows.Add(row);
        SelectedRowIndex = Rows.Count - 1;
    }

    /// <summary>
    /// 删除当前选中的场景连线。
    /// </summary>
    [RelayCommand]
    private void DeleteSceneLink()
    {
        SceneLinkTableRow? selected = SelectedRow;

        if (selected is null)
        {
            return;
        }

        SceneLinkInfo? sceneLink = _sceneLinkData.Items
            .FirstOrDefault(item => item.Uid == selected.Uid);

        if (sceneLink is null)
        {
            return;
        }

        int index = Rows.IndexOf(selected);

        _sceneLinkDataService.DeleteSceneLink(sceneLink);
        _sceneLinkData.Remove(sceneLink);
        Rows.RemoveAt(index);

        SelectedRowIndex = Rows.Count == 0
            ? -1
            : Math.Min(index, Rows.Count - 1);
    }

    /// <summary>
    /// 项目打开后初始化章节筛选和连线表格。
    /// </summary>
    private void OnProjectOpened()
    {
        RefreshChapterOptions();
    }

    /// <summary>
    /// 项目关闭后清空连线表格。
    /// </summary>
    private void OnProjectClosed()
    {
        SelectedRow = null;
        SelectedRowIndex = -1;
        Rows.Clear();
        ChapterOptions.Clear();
        SelectedChapterOption = null;
    }

    /// <summary>
    /// 按当前章节筛选重建连线表格行。
    /// </summary>
    private void ApplyFilter()
    {
        string? chapterId = SelectedChapterOption?.Id;
        bool unassigned = chapterId == OptionIds.Unassigned;

        ChapterInfo? chapter = string.IsNullOrWhiteSpace(chapterId) || unassigned
            ? null
            : _chapterData[chapterId];

        SelectedRow = null;
        SelectedRowIndex = -1;
        Rows.Clear();

        for (int i = 0; i < _sceneLinkData.Count; i++)
        {
            SceneLinkInfo sceneLink = _sceneLinkData[i];

            if (unassigned && sceneLink.ChapterUid is not null)
            {
                continue;
            }

            if (chapter is not null && sceneLink.ChapterUid != chapter.Uid)
            {
                continue;
            }

            Rows.Add(new SceneLinkTableRow(sceneLink));
        }
    }

    /// <summary>
    /// 当前章节筛选变化时刷新表格。
    /// </summary>
    /// <param name="value">新的章节筛选。</param>
    partial void OnSelectedChapterOptionChanged(StringOption? value)
    {
        ApplyFilter();
    }
}
