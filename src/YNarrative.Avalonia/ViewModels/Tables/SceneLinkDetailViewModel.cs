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
/// 编辑当前选中场景连线的详情。
/// </summary>
/// <remarks>
/// 连线的起点、终点、标签、说明、颜色和样式可编辑。
/// 保存时写入数据库，并同步场景连线上下文和表格行。
/// </remarks>
public partial class SceneLinkDetailViewModel : ViewModelBase
{
    private readonly SceneLinkTableViewModel _sceneLinkTable;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly TableData<SceneLinkInfo> _sceneLinkContext;
    private readonly SceneLinkDataService _sceneLinkDataService;
    private readonly LogService _logService;

    /// <summary>
    /// 初始化场景连线详情视图模型。
    /// </summary>
    /// <param name="sceneLinkTable">场景连线表格视图模型。</param>
    /// <param name="projectSessionService">当前项目会话。</param>
    /// <param name="sceneLinkDataService">场景连线持久化服务。</param>
    /// <param name="logService">日志服务。</param>
    public SceneLinkDetailViewModel(
        SceneLinkTableViewModel sceneLinkTable,
        ProjectSessionService projectSessionService,
        SceneLinkDataService sceneLinkDataService,
        LogService logService)
    {
        _sceneLinkTable = sceneLinkTable;
        _sceneLinkTable.PropertyChanged += OnSceneLinkTablePropertyChanged;

        _sceneContext = projectSessionService.SceneData;
        _sceneLinkContext = projectSessionService.SceneLinkData;
        _sceneLinkDataService = sceneLinkDataService;
        _logService = logService;
    }

    /// <summary>
    /// 获取当前选中的场景连线行。
    /// </summary>
    public SceneLinkTableRow? SelectedRow => _sceneLinkTable.SelectedRow;

    /// <summary>
    /// 获取是否选中了场景连线行。
    /// </summary>
    public bool HasSelectedRow => _sceneLinkTable.HasSelectedRow;

    /// <summary>
    /// 获取当前连线的运行时唯一标识。
    /// </summary>
    public long Uid => SelectedRow?.Uid ?? 0;

    /// <summary>
    /// 获取当前连线所属章节的 UID。
    /// </summary>
    public long ChapterUid => SelectedRow?.ChapterUid ?? 0;

    /// <summary>
    /// 获取可选的起点场景。
    /// </summary>
    public ObservableCollection<StringOption> FromSceneOptions { get; } = new();

    /// <summary>
    /// 获取可选的终点场景。
    /// </summary>
    public ObservableCollection<StringOption> ToSceneOptions { get; } = new();

    /// <summary>
    /// 获取连线样式的下拉选项。
    /// </summary>
    public IReadOnlyList<EnumOption<LinkStyle>> StyleOptions { get; } =
    [
        new(LinkStyle.Solid, LinkStyle.Solid.ToDisplayName()),
        new(LinkStyle.Dashed, LinkStyle.Dashed.ToDisplayName()),
        new(LinkStyle.Dotted, LinkStyle.Dotted.ToDisplayName())
    ];

    /// <summary>
    /// 获取或设置起点场景。
    /// </summary>
    [ObservableProperty]
    public partial StringOption? SelectedFromScene { get; set; }

    /// <summary>
    /// 获取或设置终点场景。
    /// </summary>
    [ObservableProperty]
    public partial StringOption? SelectedToScene { get; set; }

    /// <summary>
    /// 获取或设置连线标签。
    /// </summary>
    [ObservableProperty]
    public partial string Label { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线说明。
    /// </summary>
    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线颜色。
    /// </summary>
    [ObservableProperty]
    public partial string Color { get; set; } = string.Empty;

    /// <summary>
    /// 获取或设置连线样式。
    /// </summary>
    [ObservableProperty]
    public partial EnumOption<LinkStyle>? StyleOption { get; set; }

    /// <summary>
    /// 保存当前场景连线的编辑内容。
    /// </summary>
    [RelayCommand]
    private void Save()
    {
        SceneLinkTableRow? selectedRow = SelectedRow;

        if (selectedRow is null)
        {
            return;
        }

        if (SelectedFromScene?.Id is not string fromId ||
            SelectedToScene?.Id is not string toId)
        {
            _logService.Error("保存失败：必须选择起点和终点场景");
            return;
        }

        SceneInfo? fromScene = _sceneContext[fromId];
        SceneInfo? toScene = _sceneContext[toId];

        if (fromScene is null || toScene is null)
        {
            _logService.Error("保存失败：场景不存在");
            return;
        }

        if (fromScene.Uid == toScene.Uid)
        {
            _logService.Error("保存失败：起点和终点不能相同");
            return;
        }

        SceneLinkInfo? sceneLink = _sceneLinkContext.Items
            .FirstOrDefault(item => item.Uid == selectedRow.Uid);

        if (sceneLink is null)
        {
            _logService.Error("保存失败：未找到场景连线");
            return;
        }

        try
        {
            sceneLink.FromScene = fromScene.Uid;
            sceneLink.ToScene = toScene.Uid;
            sceneLink.Label = Label.Trim();
            sceneLink.Description = Description.Trim();
            sceneLink.Color = Color.Trim();
            sceneLink.Style = StyleOption?.Value ?? LinkStyle.Solid;

            _sceneLinkDataService.UpdateSceneLink(sceneLink);
            selectedRow.Update(sceneLink);

            _logService.Info("已保存");
        }
        catch (Exception e)
        {
            _logService.Error($"保存失败：{e.Message}");
        }
    }

    /// <summary>
    /// 处理场景连线表格选中行变化。
    /// </summary>
    /// <param name="sender">事件源。</param>
    /// <param name="e">属性变化参数。</param>
    private void OnSceneLinkTablePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(SceneLinkTableViewModel.SelectedRow))
        {
            return;
        }

        OnPropertyChanged(nameof(SelectedRow));
        OnPropertyChanged(nameof(HasSelectedRow));
        OnPropertyChanged(nameof(Uid));
        OnPropertyChanged(nameof(ChapterUid));

        LoadFromSelection();
    }

    /// <summary>
    /// 将当前选中行的数据加载到编辑字段。
    /// </summary>
    private void LoadFromSelection()
    {
        SceneLinkTableRow? selected = SelectedRow;

        FromSceneOptions.Clear();
        ToSceneOptions.Clear();

        if (selected is null)
        {
            SelectedFromScene = null;
            SelectedToScene = null;
            Label = string.Empty;
            Description = string.Empty;
            Color = string.Empty;
            StyleOption = null;
            return;
        }

        SceneInfo[] scenes = _sceneContext.Items
            .Where(scene => scene.ChapterUid == selected.ChapterUid)
            .OrderBy(scene => scene.Id)
            .ToArray();

        foreach (SceneInfo scene in scenes)
        {
            FromSceneOptions.Add(new StringOption(scene.Id, $"{scene.Id} {scene.Title}"));
            ToSceneOptions.Add(new StringOption(scene.Id, $"{scene.Id} {scene.Title}"));
        }

        SelectedFromScene = FromSceneOptions.FirstOrDefault(
            option => option.Id == _sceneContext[selected.FromScene].Id);
        SelectedToScene = ToSceneOptions.FirstOrDefault(
            option => option.Id == _sceneContext[selected.ToScene].Id);
        Label = selected.Label;
        Description = selected.Description;
        Color = selected.Color;
        StyleOption = StyleOptions.FirstOrDefault(
            option => option.Value == selected.Style);
    }
}
