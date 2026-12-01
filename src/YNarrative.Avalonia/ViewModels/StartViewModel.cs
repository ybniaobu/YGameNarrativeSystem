using YNarrative.Avalonia.Commands;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class StartViewModel : ViewModelBase
{
    public ProjectCommands Commands { get; }
    
    public StartViewModel() : this(
        new ProjectCommands(
            null,
            new ProjectSession(),
            new ProjectService(new SqliteConnectionManager(), new ProjectRepository()), 
            new LogService()))
    {
        
    }

    public StartViewModel(ProjectCommands commands)
    {
        Commands = commands;
    }
}