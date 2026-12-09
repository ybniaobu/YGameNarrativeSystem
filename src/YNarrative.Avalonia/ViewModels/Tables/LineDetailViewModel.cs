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

public partial class LineDetailViewModel : ViewModelBase
{
    private readonly LineTableViewModel _lineTable;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly KeyedTableData<CharacterInfo> _characterContext;
    private readonly KeyedTableData<LineInfo> _lineContext;
    private readonly LineDataService _lineDataService;
    private readonly LogService _logService;

    public LineDetailViewModel(
        LineTableViewModel lineTable,
        ProjectSessionService projectSessionService,
        LineDataService lineDataService,
        LogService logService)
    {
        _lineTable = lineTable;
        _lineTable.PropertyChanged += OnLineTablePropertyChanged;
        _sceneContext = projectSessionService.SceneData;
        _characterContext = projectSessionService.CharacterData;
        _lineContext = projectSessionService.LineData;
        _lineDataService = lineDataService;
        _logService = logService;
    }

    public LineTableRow? SelectedRow => _lineTable.SelectedRow;
    public bool HasSelectedRow => _lineTable.HasSelectedRow;
    public long Uid => SelectedRow?.Uid ?? 0;
    public long? ChapterUid => SelectedRow?.ChapterUid;
    public long? SceneUid => SelectedRow?.SceneUid;
    public string SceneId => SelectedRow?.SceneId ?? string.Empty;

    public ObservableCollection<StringOption> SceneOptions { get; } = new();

    [ObservableProperty]
    public partial StringOption? SelectedSceneOption { get; set; }

    public IReadOnlyList<EnumOption<LineDisplayType>> DisplayTypeOptions { get; } =
    [
        new(LineDisplayType.Common, LineDisplayType.Common.ToDisplayName()),
        new(LineDisplayType.Option, LineDisplayType.Option.ToDisplayName()),
        new(LineDisplayType.Stage, LineDisplayType.Stage.ToDisplayName()),
        new(LineDisplayType.Event, LineDisplayType.Event.ToDisplayName()),
        new(LineDisplayType.Comment, LineDisplayType.Comment.ToDisplayName())
    ];

    public IReadOnlyList<EnumOption<LineFlowType>> FlowTypeOptions { get; } =
    [
        new(LineFlowType.Next, LineFlowType.Next.ToDisplayName()),
        new(LineFlowType.Choice, LineFlowType.Choice.ToDisplayName()),
        new(LineFlowType.Random, LineFlowType.Random.ToDisplayName()),
        new(LineFlowType.End, LineFlowType.End.ToDisplayName())
    ];

    public IReadOnlyList<EnumOption<Status>> StatusOptions { get; } =
    [
        new(Status.Draft, Status.Draft.ToDisplayName()),
        new(Status.Review, Status.Review.ToDisplayName()),
        new(Status.Pending, Status.Pending.ToDisplayName()),
        new(Status.Done, Status.Done.ToDisplayName())
    ];

    public ObservableCollection<StringOption> CharacterOptions { get; } = new();

    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;

    [ObservableProperty]
    public partial EnumOption<LineDisplayType>? DisplayTypeOption { get; set; }

    [ObservableProperty]
    public partial EnumOption<LineFlowType>? FlowTypeOption { get; set; }

    [ObservableProperty]
    public partial StringOption? SelectedCharacterOption { get; set; }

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
    public partial EnumOption<Status>? StatusOption { get; set; }

    [RelayCommand]
    private void Save()
    {
        LineTableRow? selected = SelectedRow;

        if (selected is null)
        {
            return;
        }

        LineInfo? line = _lineContext[selected.Id];

        if (line is null)
        {
            _logService.Error("保存失败：未找到台词");
            return;
        }

        long? characterUid = null;

        if (!string.IsNullOrWhiteSpace(SelectedCharacterOption?.Id))
        {
            CharacterInfo? character = _characterContext[SelectedCharacterOption.Id];

            if (character is null)
            {
                _logService.Error("保存失败：角色不存在");
                return;
            }

            characterUid = character.Uid;
        }

        try
        {
            string oldId = line.Id;

            SceneInfo? scene = SelectedSceneOption?.Id is string sceneId &&
                               sceneId != OptionIds.Unassigned
                ? _sceneContext[sceneId]
                : null;

            line.SceneUid = scene?.Uid;
            line.ChapterUid = scene?.ChapterUid;

            line.Id = Id.Trim();
            line.DisplayType = DisplayTypeOption?.Value ?? LineDisplayType.Common;
            line.FlowType = FlowTypeOption?.Value ?? LineFlowType.Next;
            line.CharacterUid = characterUid;
            line.DefaultText = DefaultText;
            line.Once = Once;
            line.VisibleIf = VisibleIf.Trim();
            line.EnabledIf = EnabledIf.Trim();
            line.Note = Note.Trim();
            line.Color = Color.Trim();
            line.PosX = PosX;
            line.PosY = PosY;
            line.Status = StatusOption?.Value ?? Status.Draft;

            _lineDataService.UpdateLine(line);
            _lineContext.UpdateKey(line, oldId);
            selected.Update(line, _sceneContext, _characterContext);

            _logService.Info("已保存");
        }
        catch (Exception e)
        {
            _logService.Error($"保存失败：{e.Message}");
        }
    }

    private void OnLineTablePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(LineTableViewModel.SelectedRow))
        {
            return;
        }

        OnPropertyChanged(nameof(SelectedRow));
        OnPropertyChanged(nameof(HasSelectedRow));
        OnPropertyChanged(nameof(Uid));
        OnPropertyChanged(nameof(ChapterUid));
        OnPropertyChanged(nameof(SceneUid));
        OnPropertyChanged(nameof(SceneId));

        LoadFromSelection();
    }

    private void LoadFromSelection()
    {
        LineTableRow? selected = SelectedRow;

        RefreshCharacterOptions();
        RefreshSceneOptions(selected?.SceneUid);

        if (selected is null)
        {
            Id = string.Empty;
            DisplayTypeOption = null;
            FlowTypeOption = null;
            SelectedCharacterOption = CharacterOptions[0];
            DefaultText = string.Empty;
            Once = false;
            VisibleIf = string.Empty;
            EnabledIf = string.Empty;
            Note = string.Empty;
            Color = string.Empty;
            PosX = 0;
            PosY = 0;
            StatusOption = null;
            return;
        }

        Id = selected.Id;
        DisplayTypeOption = DisplayTypeOptions.FirstOrDefault(option => option.Value == selected.DisplayType);
        FlowTypeOption = FlowTypeOptions.FirstOrDefault(option => option.Value == selected.FlowType);
        SelectedCharacterOption = CharacterOptions.FirstOrDefault(
            option => option.Id == selected.CharacterId)
            ?? CharacterOptions[0];
        DefaultText = selected.DefaultText;
        Once = selected.Once;
        VisibleIf = selected.VisibleIf;
        EnabledIf = selected.EnabledIf;
        Note = selected.Note;
        Color = selected.Color;
        PosX = selected.PosX;
        PosY = selected.PosY;
        StatusOption = StatusOptions.FirstOrDefault(option => option.Value == selected.Status);
    }

    private void RefreshCharacterOptions()
    {
        CharacterOptions.Clear();
        CharacterOptions.Add(new StringOption(null, "无"));

        for (int i = 0; i < _characterContext.Count; i++)
        {
            CharacterInfo character = _characterContext[i];
            CharacterOptions.Add(new StringOption(character.Id, character.Name));
        }
    }

    private void RefreshSceneOptions(long? sceneUid)
    {
        SceneOptions.Clear();
        SceneOptions.Add(new StringOption(OptionIds.Unassigned, "未归档场景"));

        for (int i = 0; i < _sceneContext.Count; i++)
        {
            SceneInfo scene = _sceneContext[i];
            SceneOptions.Add(new StringOption(scene.Id, $"{scene.Id} {scene.Title}"));
        }

        string selectedId = sceneUid is long uid
            ? _sceneContext.Items.FirstOrDefault(scene => scene.Uid == uid)?.Id
              ?? OptionIds.Unassigned
            : OptionIds.Unassigned;

        SelectedSceneOption = SceneOptions.FirstOrDefault(
            option => option.Id == selectedId) ?? SceneOptions[0];
    }
}
