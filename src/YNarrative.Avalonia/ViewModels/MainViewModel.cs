using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;
using YNarrative.Avalonia.ViewModels.Commands;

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
    public SceneGraphViewModel SceneGraph { get; }
    public NodeGraphViewModel NodeGraph { get; }

    public MainViewModel() : this(
        new AvaloniaFilePicker(),
        new ProjectSession(),
        new ProjectService(new ProjectStorage(), new ProjectSession()),
        new LogService(),
        new ChapterService(new ProjectStorage()),
        new CharacterService(new ProjectStorage()),
        new SceneService(new ProjectStorage()),
        new SceneLinkService(new ProjectStorage()),
        new LineService(new ProjectStorage()),
        new LineLinkService(new ProjectStorage())
    )
    {
        
    }

    public MainViewModel(
        AvaloniaFilePicker filePicker,
        ProjectSession projectSession,
        ProjectService projectService,
        LogService logService,
        ChapterService chapterService,
        CharacterService characterService,
        SceneService sceneService,
        SceneLinkService sceneLinkService,
        LineService lineService,
        LineLinkService lineLinkService)
    {
        ProjectCommands = new(filePicker, projectService, logService);
            
        TabSelection = new();
        Console = new(logService);
        StatusBar = new();
        
        Start = new(ProjectCommands);
        Project = new(projectSession, projectService, logService);
        DataTable = new(
            projectSession,
            chapterService,
            characterService,
            sceneService,
            sceneLinkService,
            lineService,
            lineLinkService,
            logService);
        SceneGraph = new(projectSession, sceneService, sceneLinkService, logService);
        NodeGraph = new(projectSession, lineService, lineLinkService, logService);
        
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