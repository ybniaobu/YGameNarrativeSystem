using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class ConsoleViewModel : ViewModelBase
{
    private readonly LogService _logService;
    
    public ConsoleViewModel(LogService logService)
    {
        _logService = logService;
    }
    
    public ObservableCollection<ConsoleEntry> Entries => _logService.Entries;
    
    [RelayCommand]
    private void Clear()
    {
        _logService.Clear();
    }
}