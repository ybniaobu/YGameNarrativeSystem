using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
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
            
            ProjectSession projectSession = new();
            
            SqliteConnectionManager connectionManager = new();
            ProjectRepository projectRepository = new();
            ChapterRepository chapterRepository = new();
            
            ProjectService projectService = new(connectionManager, projectRepository);
            ChapterService chapterService = new(connectionManager, chapterRepository, projectSession);
            
            LogService logService = new();

            MainViewModel viewModel = new(filePicker, projectSession, projectService, chapterService, logService);

            window.DataContext = viewModel;
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}