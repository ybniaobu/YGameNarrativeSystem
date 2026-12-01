using YNarrative.Avalonia.Commands;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // ================================================================================
    // 子 ViewModel
    // ================================================================================
    
    public ProjectCommands Commands { get; }
    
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
        null, 
        new ProjectSession(), 
        new ProjectService(new SqliteConnectionManager(), new ProjectRepository()), 
        new ChapterService(new SqliteConnectionManager(), new ChapterRepository(), new ProjectSession()), 
        new LogService())
    {
    }

    public MainViewModel(
        IFilePicker? filePicker,
        ProjectSession projectSession,
        ProjectService projectService, 
        ChapterService chapterService, 
        LogService logService
        )
    {
        Commands = new ProjectCommands(filePicker, projectSession, projectService, logService);
            
        Project = new ProjectViewModel(projectSession, projectService, logService);
        DataTable = new DataTableViewModel();
        
        TabSelection = new TabSelectionViewModel();
        
        Console = new ConsoleViewModel(logService);
        StatusBar = new StatusBarViewModel();
        
        
        Start = new StartViewModel(Commands); // TODO: 改为不依赖 ProjectViewModel
    }
}