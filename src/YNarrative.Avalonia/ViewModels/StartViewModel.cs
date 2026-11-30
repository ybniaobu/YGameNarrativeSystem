using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class StartViewModel : ViewModelBase
{
    public ProjectViewModel Project { get; }
    
    public StartViewModel() : this(new ProjectViewModel(new ProjectService(), null))
    {
        
    }

    public StartViewModel(ProjectViewModel project)
    {
        Project = project;
    }
}