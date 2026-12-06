using YNarrative.Avalonia.Commands;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ProjectCommands ProjectCommands { get; }
    
    public TabSelectionViewModel TabSelection { get; }
    
    public ConsoleViewModel Console { get; }
    public StatusBarViewModel StatusBar { get; }
    
    public StartViewModel Start { get; }
    
    public ProjectViewModel Project { get; }
    public DataTableViewModel DataTable { get; }

    public MainViewModel() : this(
        new AvaloniaFilePicker(),
        new ProjectSession(),
        new ProjectService(new ProjectStorage(), new ProjectSession()),
        new LogService(),
        new ChapterService(new ProjectStorage())
    )
    {
        
    }

    public MainViewModel(
        AvaloniaFilePicker filePicker,
        ProjectSession projectSession,
        ProjectService projectService,
        LogService logService,
        ChapterService chapterService)
    {
        ProjectCommands = new(filePicker, projectService, logService);
            
        TabSelection = new();
        Console = new(logService);
        StatusBar = new();
        
        Start = new(ProjectCommands);
        Project = new(projectSession, projectService, logService);
        DataTable = new(projectSession, chapterService, logService);
        
        _projectSession = projectSession;
        _projectSession.ProjectOpened += OnProjectOpened;
        _projectSession.ProjectClosed += OnProjectClosed;
    }
    
    // ================================================================================
    // 状态
    // ================================================================================
    
    private readonly ProjectSession _projectSession;
    
    public bool IsProjectOpen => _projectSession.IsProjectOpened;
    
    private void OnProjectOpened()
    {
        OnPropertyChanged(nameof(IsProjectOpen));
    }
    
    private void OnProjectClosed()
    {
        OnPropertyChanged(nameof(IsProjectOpen));
    }
}