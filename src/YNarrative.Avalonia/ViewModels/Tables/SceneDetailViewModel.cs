using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

/// <summary>
/// 编辑当前选中场景的详情。
/// </summary>
/// <remarks>
/// 场景的 UID、所属章节和入口台词为只读；
/// 标题、类型、状态、简介、备注、颜色和坐标可编辑。
/// 保存时写入数据库，并同步场景上下文和表格行。
/// </remarks>
public partial class SceneDetailViewModel : ViewModelBase
{
    private readonly SceneTableViewModel _sceneTable;
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly SceneDataService _sceneDataService;
    private readonly LogService _logService;
    
    public SceneDetailViewModel(
        SceneTableViewModel sceneTable,
        ProjectSessionService projectSessionService,
        SceneDataService sceneDataService,
        LogService logService)
    {
        _sceneTable = sceneTable;
        _sceneTable.PropertyChanged += OnSceneTablePropertyChanged;

        _chapterContext = projectSessionService.ChapterData;
        _sceneContext = projectSessionService.SceneData;
        _sceneDataService = sceneDataService;
        _logService = logService;
    }

    
    public SceneTableRow? SelectedRow => _sceneTable.SelectedRow;
    public bool HasSelectedRow => _sceneTable.HasSelectedRow;

    
    public long Uid => SelectedRow?.Uid ?? 0;
    public long? ChapterUid => SelectedRow?.ChapterUid;

    public ObservableCollection<StringOption> ChapterOptions { get; } = new();

    [ObservableProperty]
    public partial StringOption? SelectedChapterOption { get; set; }
    public string EntryLineText => SelectedRow?.EntryLine?.ToString() ?? string.Empty;
    
    public IReadOnlyList<EnumOption<SceneType>> TypeOptions { get; } =
    [
        new(SceneType.Main, SceneType.Main.ToDisplayName()),
        new(SceneType.Side, SceneType.Side.ToDisplayName()),
        new(SceneType.Bond, SceneType.Bond.ToDisplayName()),
        new(SceneType.Event, SceneType.Event.ToDisplayName()),
        new(SceneType.Ambient, SceneType.Ambient.ToDisplayName()),
        new(SceneType.Passerby, SceneType.Passerby.ToDisplayName()),
        new(SceneType.Shop, SceneType.Shop.ToDisplayName()),
        new(SceneType.Tutorial, SceneType.Tutorial.ToDisplayName()),
        new(SceneType.Cutscene, SceneType.Cutscene.ToDisplayName())
    ];
    
    public IReadOnlyList<EnumOption<Status>> StatusOptions { get; } =
    [
        new(Status.Draft, Status.Draft.ToDisplayName()),
        new(Status.Review, Status.Review.ToDisplayName()),
        new(Status.Pending, Status.Pending.ToDisplayName()),
        new(Status.Done, Status.Done.ToDisplayName())
    ];
    
    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Title { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial EnumOption<SceneType>? SceneTypeOption { get; set; }
    
    [ObservableProperty]
    public partial EnumOption<Status>? StatusOption { get; set; }
    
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

    /// <summary>
    /// 保存当前场景的编辑内容。
    /// </summary>
    /// <remarks>
    /// 保存成功后更新场景数据库、上下文中的 Id 索引和当前表格行。
    /// </remarks>
    [RelayCommand]
    private void Save()
    {
        if (!HasSelectedRow)
        {
            return;
        }

        SceneInfo? scene = _sceneContext[SelectedRow!.Id];

        if (scene is null)
        {
            _logService.Error("保存失败：未找到场景信息");
            return;
        }

        try
        {
            string oldId = scene.Id;

            scene.ChapterUid = SelectedChapterOption?.Id is string chapterId &&
                               chapterId != OptionIds.Unassigned
                ? _chapterContext[chapterId]?.Uid
                : null;

            scene.Id = Id.Trim();
            scene.Title = Title.Trim();
            scene.Type = SceneTypeOption?.Value ?? SceneType.Main;
            scene.Status = StatusOption?.Value ?? Status.Draft;
            scene.Description = Description.Trim();
            scene.Note = Note.Trim();
            scene.Color = Color.Trim();
            scene.PosX = PosX;
            scene.PosY = PosY;

            _sceneDataService.UpdateScene(scene);
            _sceneContext.UpdateKey(scene, oldId);
            SelectedRow.Update(scene);

            _logService.Info("已保存");
        }
        catch (Exception e)
        {
            _logService.Error($"保存失败：{e.Message}");
        }
    }

    /// <summary>
    /// 处理场景表格选中行变化。
    /// </summary>
    /// <param name="sender">事件源。</param>
    /// <param name="e">属性变化参数。</param>
    private void OnSceneTablePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(SceneTableViewModel.SelectedRow))
        {
            return;
        }

        OnPropertyChanged(nameof(SelectedRow));
        OnPropertyChanged(nameof(HasSelectedRow));
        OnPropertyChanged(nameof(Uid));
        OnPropertyChanged(nameof(ChapterUid));
        OnPropertyChanged(nameof(EntryLineText));

        LoadFromSelection();
    }

    /// <summary>
    /// 将当前选中行的数据加载到编辑字段。
    /// </summary>
    private void LoadFromSelection()
    {
        SceneTableRow? selected = SelectedRow;

        if (selected is null)
        {
            Id = string.Empty;
            Title = string.Empty;
            SceneTypeOption = null;
            StatusOption = null;
            Description = string.Empty;
            Note = string.Empty;
            Color = string.Empty;
            PosX = 0;
            PosY = 0;
            ChapterOptions.Clear();
            SelectedChapterOption = null;
            return;
        }

        RefreshChapterOptions(selected.ChapterUid);
        Id = selected.Id;
        Title = selected.Title;
        SceneTypeOption = TypeOptions.FirstOrDefault(
            option => option.Value == selected.Type);
        StatusOption = StatusOptions.FirstOrDefault(
            option => option.Value == selected.Status);
        Description = selected.Description;
        Note = selected.Note;
        Color = selected.Color;
        PosX = selected.PosX;
        PosY = selected.PosY;
    }

    private void RefreshChapterOptions(long? chapterUid)
    {
        ChapterOptions.Clear();
        ChapterOptions.Add(new StringOption(OptionIds.Unassigned, "未归档"));

        for (int i = 0; i < _chapterContext.Count; i++)
        {
            ChapterInfo chapter = _chapterContext[i];
            ChapterOptions.Add(new StringOption(chapter.Id, $"{chapter.Id} {chapter.Title}"));
        }

        string selectedId = chapterUid is long uid
            ? _chapterContext.Items.FirstOrDefault(chapter => chapter.Uid == uid)?.Id
              ?? OptionIds.Unassigned
            : OptionIds.Unassigned;

        SelectedChapterOption = ChapterOptions.FirstOrDefault(
            option => option.Id == selectedId) ?? ChapterOptions[0];
    }
}
