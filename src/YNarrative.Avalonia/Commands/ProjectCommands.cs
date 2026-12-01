using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.Commands;

public sealed partial class ProjectCommands
{
    private readonly IFilePicker? _filePicker;

    private readonly ProjectSession _projectSession;

    private readonly ProjectService _projectService;
    private readonly LogService _logService;

    public ProjectCommands(
        IFilePicker? filePicker,
        ProjectSession projectSession,
        ProjectService projectService,
        LogService logService)
    {
        _filePicker = filePicker;
        _projectSession = projectSession;
        _projectService = projectService;
        _logService = logService;
    }

    [RelayCommand]
    private async Task NewProject()
    {
        if (_filePicker is null)
        {
            return;
        }

        string? folder =
            await _filePicker.PickFolderAsync("选择新项目文件夹");

        if (string.IsNullOrWhiteSpace(folder))
        {
            return;
        }

        try
        {
            ProjectContext context = _projectService.CreateProject(folder);
            _projectSession.SetProject(context);
            _logService.Info($"项目已创建：{context.Info.Name}");
        }
        catch (Exception e)
        {
            _logService.Error($"创建失败：{e.Message}");
        }
    }

    [RelayCommand]
    private async Task OpenProject()
    {
        if (_filePicker is null)
        {
            return;
        }

        string? databasePath =
            await _filePicker.PickProjectDatabaseAsync();

        if (string.IsNullOrWhiteSpace(databasePath))
        {
            return;
        }

        try
        {
            ProjectContext context =
                _projectService.OpenProject(databasePath);

            _projectSession.SetProject(context);
            _logService.Info($"项目已打开：{context.Info.Name}");
        }
        catch (Exception e)
        {
            _logService.Error($"打开失败：{e.Message}");
        }
    }

    [RelayCommand]
    private void CloseProject()
    {
        _projectSession.SetProject(null);
        _logService.Info("项目已关闭");
    }
}
