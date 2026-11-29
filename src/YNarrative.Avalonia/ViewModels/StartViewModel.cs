using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YNarrative.Avalonia.ViewModels;

public partial class StartViewModel : ViewModelBase
{
    public event Func<Task>? NewProjectRequested;
    
    public event Func<Task>? OpenProjectRequested;
    
    public event Action? ImportRequested;
    
    [RelayCommand]
    private async Task NewProject()
    {
        if (NewProjectRequested is not null)
        {
            await NewProjectRequested.Invoke();
        }
    }
    
    [RelayCommand]
    private async Task OpenProject()
    {
        if (OpenProjectRequested is not null)
        {
            await OpenProjectRequested.Invoke();
        }
    }
    
    [RelayCommand]
    private void ImportFiles()
    {
        ImportRequested?.Invoke();
    }
}