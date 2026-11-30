using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.ViewModels;

public partial class ConsoleViewModel : ViewModelBase
{
    public ObservableCollection<ConsoleEntry> Entries { get; } = new();
    
    [RelayCommand]
    private void Clear()
    {
        Entries.Clear();
    }
}