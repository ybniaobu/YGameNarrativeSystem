using System;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.Commands;

public sealed partial class ProjectCommands
{
    private readonly IFilePicker _filePicker;
    
    private readonly ProjectService _projectService;
    private readonly LogService _logService;

    public ProjectCommands(
        IFilePicker filePicker,
        ProjectService projectService,
        LogService logService)
    {
        _filePicker = filePicker;
        _projectService = projectService;
        _logService = logService;
    }
    
    [RelayCommand]
    private async Task NewProject()
    {
        string? dbPath = await _filePicker.PickNewProjectDatabaseAsync();

        if (string.IsNullOrWhiteSpace(dbPath))
        {
            return; // 用户取消选择
        }

        try
        {
            _projectService.CreateProject(dbPath);
            _logService.Info($"项目创建成功：{Path.GetFileName(dbPath)}");
        }
        catch (Exception e)
        {
            _logService.Error($"项目创建失败：{e.Message}");
        }
    }

    [RelayCommand]
    private async Task OpenProject()
    {
        string? dbPath = await _filePicker.PickProjectDatabaseAsync();

        if (string.IsNullOrWhiteSpace(dbPath))
        {
            return; // 用户取消选择
        }

        try
        {
            _projectService.OpenProject(dbPath);
            _logService.Info($"项目打开成功：{Path.GetFileName(dbPath)}");
        }
        catch (Exception e)
        {
            _logService.Error($"项目打开失败：{e.Message}");
        }
    }

    [RelayCommand]
    private void CloseProject()
    {
        _projectService.CloseProject();
        _logService.Info("项目已关闭");
    }
}
