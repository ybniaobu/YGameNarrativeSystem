using CommunityToolkit.Mvvm.ComponentModel;
using YNarrative.Avalonia.Commands;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class StartViewModel : ViewModelBase
{
    private readonly EditorMetaInfo _editorMetaInfo;
    
    public ProjectCommands Commands { get; }
    
    public StartViewModel() : this(
        new ProjectSession(),
        new ProjectCommands(
            new AvaloniaFilePicker(),
            new ProjectService(new ProjectStorage(), new ProjectSession()), 
            new LogService()))
    {
        
    }

    public StartViewModel(ProjectSession session, ProjectCommands commands)
    {
        _editorMetaInfo = session.EditorMetaInfo;
        
        Commands = commands;
        
        _editorMetaInfo.ProjectStateChanged += OnProjectStateChanged;
    }
    
    public bool IsProjectOpen => _editorMetaInfo.IsProjectOpen;
    
    private void OnProjectStateChanged()
    {
        OnPropertyChanged(nameof(IsProjectOpen));
    }
}