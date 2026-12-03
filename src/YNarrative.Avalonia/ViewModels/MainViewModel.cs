using YNarrative.Avalonia.Commands;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // ================================================================================
    // 子 ViewModel
    // ================================================================================
    
    public ProjectCommands ProjectCommands { get; }
    
    public TabSelectionViewModel TabSelection { get; }
    
    
    public ConsoleViewModel Console { get; }
    public StatusBarViewModel StatusBar { get; }
    
    public StartViewModel Start { get; }
    
    public ProjectViewModel Project { get; }
    public DataTableViewModel DataTable { get; }
    
    
    // ================================================================================
    // 构造
    // ================================================================================
    
    public MainViewModel() : this(
        new ProjectCommands(new AvaloniaFilePicker(), new ProjectService(new ProjectStorage(), new ProjectSession()), new LogService()),
        new TabSelectionViewModel(),
        new ConsoleViewModel(new LogService()),
        new StatusBarViewModel(),
        new StartViewModel(new ProjectSession(), new ProjectCommands(new AvaloniaFilePicker(), new ProjectService(new ProjectStorage(), new ProjectSession()), new LogService())),
        new ProjectViewModel(new ProjectSession(), new ProjectService(new ProjectStorage(), new ProjectSession()), new LogService()),
        new DataTableViewModel(new ChapterService(new ProjectStorage())))
    {
    }

    public MainViewModel(
        ProjectCommands projectCommands,
        TabSelectionViewModel tabSelection,
        ConsoleViewModel console,
        StatusBarViewModel statusBar,
        StartViewModel start,
        ProjectViewModel project,
        DataTableViewModel dataTable)
    {
        ProjectCommands = projectCommands;
        TabSelection = tabSelection;
        
        Console = console;
        StatusBar = statusBar;
        
        
        Start = start;
        
        Project = project;
        DataTable = dataTable;
    }
}