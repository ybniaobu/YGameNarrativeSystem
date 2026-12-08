using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

/// <summary>
/// 表示角色详情的 ViewModel，编辑角色信息时使用。
/// </summary>
public partial class CharacterDetailViewModel : ViewModelBase
{
    private readonly CharacterTableViewModel _characterTable;
    
    private readonly KeyedTableData<CharacterInfo> _characterContext;
    
    private readonly CharacterDataService _characterDataService;
    private readonly LogService _logService;
    
    public CharacterDetailViewModel(
        CharacterTableViewModel characterTable,
        ProjectSessionService projectSessionService,
        CharacterDataService characterDataService,
        LogService logService)
    {
        _characterTable = characterTable;
        _characterTable.PropertyChanged += OnCharacterTablePropertyChanged;

        _characterContext = projectSessionService.CharacterData;
        
        _characterDataService = characterDataService;
        _logService = logService;
    }
    
    // ================================================================================
    // 观察字段
    // ================================================================================
    
    public CharacterTableRow? SelectedRow => _characterTable.SelectedRow;
    public bool HasSelectedRow => _characterTable.HasSelectedRow;
    
    public IReadOnlyList<EnumOption<CharacterType>> TypeOptions { get; } =
    [
        new(CharacterType.Player, CharacterType.Player.ToDisplayName()),
        new(CharacterType.Main, CharacterType.Main.ToDisplayName()),
        new(CharacterType.Supporting, CharacterType.Supporting.ToDisplayName()),
        new(CharacterType.Npc, CharacterType.Npc.ToDisplayName()),
        new(CharacterType.Extra, CharacterType.Extra.ToDisplayName()),
        new(CharacterType.Narrator, CharacterType.Narrator.ToDisplayName()),
        new(CharacterType.System, CharacterType.System.ToDisplayName())
    ];
    
    public long Uid => SelectedRow?.Uid ?? 0;
    
    [ObservableProperty]
    public partial string Id { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Color { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial EnumOption<CharacterType>? CharacterTypeOption { get; set; }
    
    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Note { get; set; } = string.Empty;
    
    // ================================================================================
    // 命令
    // ================================================================================

    /// <summary>
    /// 保存当前角色的编辑内容。
    /// </summary>
    /// <remarks>
    /// 保存至项目数据库成功后，更新角色上下文和选中角色的显示内容。
    /// </remarks>
    [RelayCommand]
    private void Save()
    {
        if (!HasSelectedRow) return;

        CharacterInfo? character = _characterContext[SelectedRow!.Id];
        if (character is null)
        {
            _logService.Error("保存失败：未找到角色信息");
            return;
        }

        try
        {
            string oldId = character.Id;

            character.Id = Id.Trim();
            character.Name = Name.Trim();
            character.Color = Color.Trim();
            character.Type = CharacterTypeOption?.Value ?? CharacterType.Npc;
            character.Description = Description.Trim();
            character.Note = Note.Trim();

            _characterDataService.UpdateCharacter(character);  // TODO：加入保存功能后，移出
            
            _characterContext.UpdateKey(character, oldId);
            SelectedRow.Update(character);

            _logService.Info("已保存");
        }
        catch (Exception e)
        {
            _logService.Error($"保存失败：{e.Message}");
        }
    }
    
    // ================================================================================
    // 私有方法
    // ================================================================================

    /// <summary>
    /// 当角色表格的属性发生变化时触发。
    /// </summary>
    private void OnCharacterTablePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CharacterTableViewModel.SelectedRow))
        {
            OnPropertyChanged(nameof(SelectedRow));
            OnPropertyChanged(nameof(HasSelectedRow));
            OnPropertyChanged(nameof(Uid));

            LoadFromSelection();
        }
    }

    /// <summary>
    /// 根据当前选中的角色表格行加载角色详情。
    /// </summary>
    private void LoadFromSelection()
    {
        CharacterTableRow? selected = SelectedRow;

        if (selected is null)
        {
            Id = string.Empty;
            Name = string.Empty;
            Color = string.Empty;
            CharacterTypeOption = null;
            Description = string.Empty;
            Note = string.Empty;
            return;
        }

        Id = selected.Id;
        Name = selected.Name;
        Color = selected.Color;
        CharacterTypeOption = TypeOptions.FirstOrDefault(option => option.Value == selected.Type);
        Description = selected.Description;
        Note = selected.Note;
    }
}
