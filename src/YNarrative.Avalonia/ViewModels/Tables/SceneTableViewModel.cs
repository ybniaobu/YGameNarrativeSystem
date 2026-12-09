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
/// 表示 <c>scenes</c> 表格中的一行显示数据，供 TableView 绑定。
/// </summary>
/// <remarks>
/// 该类只负责显示，数据仍以 <see cref="SceneInfo"/> 为准
/// TODO: 未来大型表格可能需要使用虚拟化技术来优化性能。
/// </remarks>
public partial class SceneTableRow : ObservableObject
{
    public long Uid { get; }
    
    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial long? ChapterUid { get; set; }
    
    [ObservableProperty]
    public partial long? EntryLine { get; set; }
    
    [ObservableProperty]
    public partial string Title { get; set; } = string.Empty;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TypeText))]
    public partial SceneType Type { get; set; } = SceneType.Main;
    
    public string TypeText => Type.ToDisplayName();
    
    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Note { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Color { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial float PosX { get; set; }
    
    [ObservableProperty]
    public partial float PosY { get; set; }
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    public partial Status Status { get; set; } = Status.Draft;
    
    public string StatusText => Status.ToDisplayName();

    /// <summary>
    /// 使用场景数据初始化表格行。
    /// </summary>
    /// <param name="scene">场景数据。</param>
    public SceneTableRow(SceneInfo scene)
    {
        Uid = scene.Uid;
        Update(scene);
    }

    /// <summary>
    /// 使用最新的场景数据更新当前行。
    /// </summary>
    /// <param name="scene">最新的场景数据。</param>
    public void Update(SceneInfo scene)
    {
        ChapterUid = scene.ChapterUid;
        Id = scene.Id;
        EntryLine = scene.EntryLine;
        Title = scene.Title;
        Type = scene.Type;
        Description = scene.Description;
        Note = scene.Note;
        Color = scene.Color;
        PosX = scene.PosX;
        PosY = scene.PosY;
        Status = scene.Status;
    }
}

/// <summary>
/// 管理 <c>scenes</c> 表格的章节筛选、显示行、选中状态和场景增删操作。
/// </summary>
public partial class SceneTableViewModel : ViewModelBase
{
    private readonly ProjectSessionService _projectSessionService;
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly SceneDataService _sceneDataService;

    /// <summary>
    /// 初始化场景表格视图模型。
    /// </summary>
    /// <param name="projectSessionService">当前项目会话。</param>
    /// <param name="sceneDataService">场景持久化服务。</param>
    public SceneTableViewModel(
        ProjectSessionService projectSessionService,
        SceneDataService sceneDataService)
    {
        _projectSessionService = projectSessionService;
        _chapterContext = projectSessionService.ChapterData;
        _sceneContext = projectSessionService.SceneData;
        _sceneDataService = sceneDataService;

        _projectSessionService.ProjectOpened += OnProjectOpened;
        _projectSessionService.ProjectClosed += OnProjectClosed;
    }

    /// <summary>
    /// 获取当前表格显示的场景行集合。
    /// </summary>
    public ObservableCollection<SceneTableRow> Rows { get; } = new();

    /// <summary>
    /// 获取章节筛选选项。
    /// </summary>
    public ObservableCollection<StringOption> ChapterOptions { get; } = new();

    /// <summary>
    /// 获取或设置当前章节筛选。
    /// </summary>
    /// <remarks>
    /// <see cref="StringOption.Id"/> 为 <see langword="null"/> 时显示全部章节。
    /// </remarks>
    [ObservableProperty]
    public partial StringOption? SelectedChapterOption { get; set; }

    /// <summary>
    /// 获取或设置当前选中的场景行。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelectedRow))]
    public partial SceneTableRow? SelectedRow { get; set; }

    /// <summary>
    /// 获取或设置当前选中行在 <see cref="Rows"/> 中的索引。
    /// </summary>
    [ObservableProperty]
    public partial int SelectedRowIndex { get; set; } = -1;

    /// <summary>
    /// 获取是否选中了场景行。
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
    /// 新增一个场景。
    /// </summary>
    /// <remarks>
    /// 未选择具体章节时创建未归档场景。
    /// 有章节时自动生成 <c>{章节ID}_sXXXX</c>，未归档时生成 <c>sXXXX</c>。
    /// </remarks>
    [RelayCommand]
    private void AddScene()
    {
        string? chapterId = SelectedChapterOption?.Id;
        bool unassigned = string.IsNullOrWhiteSpace(chapterId) ||
                          chapterId == OptionIds.Unassigned;

        ChapterInfo? chapter = unassigned
            ? null
            : _chapterContext[chapterId!];

        if (!unassigned && chapter is null)
        {
            return;
        }

        SceneInfo scene = new()
        {
            Uid = UidGenerator.CreateUid(),
            ChapterUid = chapter?.Uid,
            Id = NextSceneId(chapter?.Id),
            EntryLine = null,
            Title = "新场景",
            Type = SceneType.Main,
            Description = string.Empty,
            Note = string.Empty,
            Color = string.Empty,
            PosX = 0,
            PosY = 0,
            Status = Status.Draft
        };

        _sceneDataService.AddScene(scene); // TODO：加入保存功能后，移出

        _sceneContext.Add(scene);

        SceneTableRow row = new(scene);
        Rows.Add(row);
        SelectedRowIndex = Rows.Count - 1;
    }

    /// <summary>
    /// 删除当前选中的场景。
    /// </summary>
    /// <remarks>
    /// 删除顺序为数据库、上下文、表格行。
    /// 删除后优先选中原位置的行；如果删除的是最后一行，则选中前一行。
    /// </remarks>
    [RelayCommand]
    private void DeleteScene()
    {
        SceneTableRow? selected = SelectedRow;

        if (selected is null)
        {
            return;
        }

        SceneInfo? scene = _sceneContext[selected.Id];

        if (scene is null)
        {
            return;
        }

        int index = Rows.IndexOf(selected);

        _sceneDataService.DeleteScene(scene);
        _sceneContext.Remove(scene);
        Rows.RemoveAt(index);

        SelectedRowIndex = Rows.Count == 0
            ? -1
            : Math.Min(index, Rows.Count - 1);
    }

    /// <summary>
    /// 项目打开后初始化章节筛选和场景表格。
    /// </summary>
    private void OnProjectOpened()
    {
        RefreshChapterOptions();
    }

    /// <summary>
    /// 项目关闭后清空场景表格。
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
    /// 按当前章节筛选重建场景表格行。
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

        for (int i = 0; i < _sceneContext.Count; i++)
        {
            SceneInfo scene = _sceneContext[i];

            if (unassigned && scene.ChapterUid is not null)
            {
                continue;
            }

            if (chapter is not null && scene.ChapterUid != chapter.Uid)
            {
                continue;
            }

            Rows.Add(new SceneTableRow(scene));
        }
    }

    /// <summary>
    /// 生成指定章节的下一个场景业务 ID。
    /// </summary>
    /// <param name="chapterId">所属章节 ID。</param>
    /// <returns>形如 <c>ch01_s0001</c> 的场景业务 ID。</returns>
    private string NextSceneId(string? chapterId)
    {
        string prefix = string.IsNullOrWhiteSpace(chapterId)
            ? "ch00_s"
            : $"{chapterId}_s";
        int maxNumber = string.IsNullOrWhiteSpace(chapterId) ? -1 : 0;

        for (int i = 0; i < _sceneContext.Count; i++)
        {
            SceneInfo scene = _sceneContext[i];

            if (!scene.Id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (int.TryParse(scene.Id.AsSpan(prefix.Length), out int number))
            {
                maxNumber = Math.Max(maxNumber, number);
            }
        }

        return $"{prefix}{maxNumber + 1:0000}";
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
