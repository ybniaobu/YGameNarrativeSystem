using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using YNarrative.Avalonia.ViewModels;
using YNarrative.Avalonia.Views;
using YNarrative.Avalonia.Services;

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
            
            ProjectService projectService = new();
            AvaloniaFolderPicker folderPicker = new(window);

            MainViewModel viewModel = new(projectService, folderPicker);

            window.DataContext = viewModel;
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}