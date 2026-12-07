using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Services;
using YNarrative.Avalonia.ViewModels;
using YNarrative.Avalonia.ViewModels.Commands;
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
            CharacterService characterService = new(projectStorage);
            SceneService sceneService = new(projectStorage);
            SceneLinkService sceneLinkService = new(projectStorage);
            LineService lineService = new(projectStorage);
            LineLinkService lineLinkService = new(projectStorage);
            
            LogService logService = new();

            MainViewModel viewModel = new(
                filePicker,
                projectSession,
                projectService,
                logService,
                chapterService,
                characterService,
                sceneService,
                sceneLinkService,
                lineService,
                lineLinkService
            );
            
            window.DataContext = viewModel;
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}