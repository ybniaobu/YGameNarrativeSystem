using CommunityToolkit.Mvvm.ComponentModel;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.ViewModels;

public partial class LocaleSelectionViewModel : ObservableObject
{
    public Locale Value { get; }
    public string DisplayName { get; }
    
    [ObservableProperty]
    public partial bool IsSelected { get; set; }
    
    [ObservableProperty]
    public partial bool IsDefault { get; set; }
    
    public LocaleSelectionViewModel(Locale value, string displayName)
    {
        Value = value;
        DisplayName = displayName;
    }
}