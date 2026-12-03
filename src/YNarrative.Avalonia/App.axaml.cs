using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using YNarrative.Avalonia.Commands;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;
using YNarrative.Avalonia.ViewModels;
using YNarrative.Avalonia.Views;

namespace YNarrative.Avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            MainWindow window = new();
            AvaloniaFilePicker filePicker = new(window);
            
            ProjectStorage projectStorage = new();
            ProjectSession projectSession = new();
            
            ProjectService projectService = new(projectStorage, projectSession);
            ChapterService chapterService = new(projectStorage);
            
            LogService logService = new();
            
            ProjectCommands projectCommands = new(filePicker, projectService, logService);
            
            TabSelectionViewModel tabSelection = new();
            ConsoleViewModel console = new(logService);
            StatusBarViewModel statusBar = new();
            
            StartViewModel start = new(projectSession, projectCommands);
            ProjectViewModel project = new(projectSession, projectService, logService);
            DataTableViewModel dataTable = new(chapterService);

            MainViewModel viewModel = new(
                projectCommands,
                tabSelection,
                console,
                statusBar,
                start,
                project,
                dataTable
            );
            
            window.DataContext = viewModel;
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}