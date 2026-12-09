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
/// 表示 <c>scene_links</c> 表格中的一行显示数据。
/// </summary>
/// <remarks>
/// 场景连线只用于编辑器规划，不参与运行时和烘焙。
/// </remarks>
public partial class SceneLinkTableRow : ObservableObject
{
    public long Uid { get; }
    public long? ChapterUid { get; }
    public long FromScene { get; private set; }
    public long ToScene { get; private set; }
    
    [ObservableProperty]
    public partial string FromSceneId { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string ToSceneId { get; set; } = string.Empty;
    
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
    /// <param name="sceneContext">用于解析场景业务 ID 的场景上下文。</param>
    public SceneLinkTableRow(
        SceneLinkInfo sceneLink,
        KeyedTableData<SceneInfo> sceneContext)
    {
        Uid = sceneLink.Uid;
        ChapterUid = sceneLink.ChapterUid;
        Update(sceneLink, sceneContext);
    }

    /// <summary>
    /// 使用最新的场景连线数据更新当前行。
    /// </summary>
    /// <param name="sceneLink">最新的场景连线。</param>
    /// <param name="sceneContext">用于解析场景业务 ID 的场景上下文。</param>
    public void Update(
        SceneLinkInfo sceneLink,
        KeyedTableData<SceneInfo> sceneContext)
    {
        FromScene = sceneLink.FromScene;
        ToScene = sceneLink.ToScene;
        FromSceneId = sceneContext.Items
            .FirstOrDefault(scene => scene.Uid == sceneLink.FromScene)?.Id
            ?? sceneLink.FromScene.ToString();
        ToSceneId = sceneContext.Items
            .FirstOrDefault(scene => scene.Uid == sceneLink.ToScene)?.Id
            ?? sceneLink.ToScene.ToString();
        Label = sceneLink.Label;
        Description = sceneLink.Description;
        Color = sceneLink.Color;
        Style = sceneLink.Style;
    }
}

/// <summary>
/// 管理 <c>scene_links</c> 表格的章节筛选、显示行和连线增删操作。
/// </summary>
public partial class SceneLinkTableViewModel : ViewModelBase
{
    private readonly ProjectSessionService _projectSessionService;
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly TableData<SceneLinkInfo> _sceneLinkContext;
    private readonly SceneLinkDataService _sceneLinkDataService;

    /// <summary>
    /// 初始化场景连线表格视图模型。
    /// </summary>
    /// <param name="projectSessionService">当前项目会话。</param>
    /// <param name="sceneLinkDataService">场景连线持久化服务。</param>
    public SceneLinkTableViewModel(
        ProjectSessionService projectSessionService,
        SceneLinkDataService sceneLinkDataService)
    {
        _projectSessionService = projectSessionService;
        _chapterContext = projectSessionService.ChapterData;
        _sceneContext = projectSessionService.SceneData;
        _sceneLinkContext = projectSessionService.SceneLinkData;
        _sceneLinkDataService = sceneLinkDataService;

        _projectSessionService.ProjectOpened += OnProjectOpened;
        _projectSessionService.ProjectClosed += OnProjectClosed;
    }

    /// <summary>
    /// 获取当前表格显示的连线行集合。
    /// </summary>
    public ObservableCollection<SceneLinkTableRow> Rows { get; } = new();

    /// <summary>
    /// 获取章节筛选选项。
    /// </summary>
    public ObservableCollection<StringOption> ChapterOptions { get; } = new();

    /// <summary>
    /// 获取或设置当前章节筛选。
    /// </summary>
    [ObservableProperty]
    public partial StringOption? SelectedChapterOption { get; set; }

    /// <summary>
    /// 获取或设置当前选中的连线行。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRow))]
    public partial SceneLinkTableRow? SelectedRow { get; set; }

    /// <summary>
    /// 获取或设置当前选中行在 <see cref="Rows"/> 中的索引。
    /// </summary>
    [ObservableProperty]
    public partial int SelectedRowIndex { get; set; } = -1;

    /// <summary>
    /// 获取是否选中了连线行。
    /// </summary>
    public bool HasSelectedRow => SelectedRow is not null;

    /// <summary>
    /// 重新生成章节筛选选项并保留当前筛选章节。
    /// </summary>
    public void RefreshChapterOptions()
    {
        string? selectedChapterId = SelectedChapterOption?.Id;

        ChapterOptions.Clear();
        ChapterOptions.Add(new StringOption(null, "全部章节"));
        ChapterOptions.Add(new StringOption(OptionIds.Unassigned, "未归档"));

        for (int i = 0; i < _chapterContext.Count; i++)
        {
            ChapterInfo chapter = _chapterContext[i];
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
            : _chapterContext[chapterId];

        if (!unassigned && !string.IsNullOrWhiteSpace(chapterId) && chapter is null)
        {
            return;
        }

        SceneInfo[] scenes = _sceneContext.Items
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

        _sceneLinkContext.Add(sceneLink);

        SceneLinkTableRow row = new(sceneLink, _sceneContext);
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

        SceneLinkInfo? sceneLink = _sceneLinkContext.Items
            .FirstOrDefault(item => item.Uid == selected.Uid);

        if (sceneLink is null)
        {
            return;
        }

        int index = Rows.IndexOf(selected);

        _sceneLinkDataService.DeleteSceneLink(sceneLink);
        _sceneLinkContext.Remove(sceneLink);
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
            : _chapterContext[chapterId];

        SelectedRow = null;
        SelectedRowIndex = -1;
        Rows.Clear();

        for (int i = 0; i < _sceneLinkContext.Count; i++)
        {
            SceneLinkInfo sceneLink = _sceneLinkContext[i];

            if (unassigned && sceneLink.ChapterUid is not null)
            {
                continue;
            }

            if (chapter is not null && sceneLink.ChapterUid != chapter.Uid)
            {
                continue;
            }

            Rows.Add(new SceneLinkTableRow(sceneLink, _sceneContext));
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
