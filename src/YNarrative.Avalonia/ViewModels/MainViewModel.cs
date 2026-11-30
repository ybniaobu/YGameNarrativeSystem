using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // ================================================================================
    // 子 ViewModel
    // ================================================================================
    
    public ProjectViewModel Project { get; }
    
    
    public TabSelectionViewModel TabSelection { get; }
    
    
    public ConsoleViewModel Console { get; }
    public StatusBarViewModel StatusBar { get; }
    
    public StartViewModel Start { get; }
    
    
    // ================================================================================
    // 构造
    // ================================================================================
    
    public MainViewModel() : this(new ProjectService(), null) { }

    public MainViewModel(ProjectService projectService, IFolderPicker? folderPicker)
    {
        Project = new ProjectViewModel(projectService, folderPicker);
        
        TabSelection = new TabSelectionViewModel();
        
        Console = new ConsoleViewModel();
        StatusBar = new StatusBarViewModel();
        
        
        Start = new StartViewModel(Project);
    }
}