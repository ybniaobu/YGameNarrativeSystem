using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace YNarrative.Avalonia.ViewModels;

public partial class TabSelectionViewModel : ViewModelBase
{
    // ================================================================================
    // Tab 数据
    // ================================================================================
    
    public IReadOnlyList<string> TabTitles { get; } = ["项目", "数据表", "场景图", "节点图", "本地化", "烘焙"];
    
    // ================================================================================
    // Tab 状态
    // ================================================================================

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentTabTitle))]
    [NotifyPropertyChangedFor(nameof(IsProjectTabSelected))]
    public partial int SelectedTabIndex { get; set; }
    
    public string CurrentTabTitle => SelectedTabIndex == -1 ? "项目" : TabTitles[SelectedTabIndex];
    
    public bool IsProjectTabSelected => SelectedTabIndex == 0;
    
}