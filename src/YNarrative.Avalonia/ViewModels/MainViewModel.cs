using Microsoft.Extensions.DependencyInjection;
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
        new ProjectCommands(new AvaloniaFilePicker(), new ProjectSessionService(new ProjectStorage()), new LogService()),
        new TabSelectionViewModel(),
        new ConsoleViewModel(new LogService()),
        new StatusBarViewModel(),
        new StartViewModel(new ProjectCommands(new AvaloniaFilePicker(), new ProjectSessionService(new ProjectStorage()), new LogService())),
        new ProjectViewModel(
            new ProjectSessionService(new ProjectStorage()),
            new ProjectDataService(new ProjectStorage()),
            new LogService()),
        new DataTableViewModel(),
        new SceneGraphViewModel(
            new ProjectSessionService(new ProjectStorage()),
            new SceneDataService(new ProjectStorage()),
            new SceneLinkDataService(new ProjectStorage()),
            new LogService()),
        new NodeGraphViewModel(new ProjectSessionService(new ProjectStorage()),
            new LineDataService(new ProjectStorage()),
            new LineLinkDataService(new ProjectStorage()),
            new LogService()),
        new ProjectSessionService(new ProjectStorage()))
    {
        
    }

    [ActivatorUtilitiesConstructor]
    public MainViewModel(
        ProjectCommands projectCommands,
        TabSelectionViewModel tabSelection,
        ConsoleViewModel console,
        StatusBarViewModel statusBar,
        StartViewModel start,
        ProjectViewModel project,
        DataTableViewModel dataTable,
        SceneGraphViewModel sceneGraph,
        NodeGraphViewModel nodeGraph,
        ProjectSessionService projectSessionService)
    {
        ProjectCommands = projectCommands;
        TabSelection = tabSelection;
        Console = console;
        StatusBar = statusBar;
        Start = start;
        Project = project;
        DataTable = dataTable;
        SceneGraph = sceneGraph;
        NodeGraph = nodeGraph;
        
        _projectSessionService = projectSessionService;
        _projectSessionService.ProjectOpened += OnProjectOpened;
        _projectSessionService.ProjectClosed += OnProjectClosed;
    }
    
    // ================================================================================
    // 状态
    // ================================================================================
    
    private readonly ProjectSessionService _projectSessionService;
    
    public bool IsProjectOpen => _projectSessionService.IsProjectOpened;
    
    private void OnProjectOpened()
    {
        OnPropertyChanged(nameof(IsProjectOpen));
    }
    
    private void OnProjectClosed()
    {
        OnPropertyChanged(nameof(IsProjectOpen));
    }
}