using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // ================================================================================
    // 构造
    // ================================================================================
    
    public StartViewModel Start { get; }
    
    public MainViewModel() : this(null) { }
    
    public MainViewModel(IFolderPicker? folderPicker)
    {
        _folderPicker = folderPicker;
        
        Start = new StartViewModel();
        
        Start.NewProjectRequested += CreateProjectFromPickerAsync;
        Start.OpenProjectRequested += OpenProjectFromPickerAsync;
        Start.ImportRequested += ImportPreview;
    }
    
    // ================================================================================
    // 服务
    // ================================================================================
    
    private const string TestProjectFolder = @"C:\Users\Administrator\Desktop\YNarrativeTest";

    private readonly ProjectService _projectService = new();
    private readonly IFolderPicker? _folderPicker;
    
    // ================================================================================
    // 属性
    // ================================================================================
    
    // ------------------------- 项目状态 -------------------------
    
    [ObservableProperty]
    public partial bool IsProjectOpen { get; set; }
    
    [ObservableProperty]
    public partial string CurrentProjectName { get; set; } = "未打开项目";
    
    // ------------------------- 菜单栏 -------------------------
    
    
    // ------------------------- Tab 栏 -------------------------
    
    public IReadOnlyList<string> Tabs { get; } = new List<string> { "项目", "数据表", "场景图", "节点图", "本地化", "烘焙" };
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentTabTitle))]
    public partial int SelectedTabIndex { get; set; }
    
    public string CurrentTabTitle => SelectedTabIndex == -1 ? "项目" : Tabs[SelectedTabIndex];
    
    // ------------------------- 状态栏 -------------------------
    
    [ObservableProperty]
    public partial string StatusText { get; set; } = "未打开项目";
    
    [ObservableProperty]
    public partial string MemoryText { get; set; } = "内存 0 MB";
    
    [ObservableProperty]
    public partial string VersionText { get; set; } = "v0.1.0";
    
    // ================================================================================
    // 命令
    // ================================================================================
    
    // ------------------------- 菜单命令 -------------------------
    
    [RelayCommand]
    private async Task NewProject()
    {
        await CreateProjectFromPickerAsync();
    }

    [RelayCommand]
    private async Task OpenProject()
    {
        await OpenProjectFromPickerAsync();
    }

    [RelayCommand]
    private void ImportFiles()
    {
        ImportPreview();
    }

    [RelayCommand]
    private void CloseProject()
    {
        IsProjectOpen = false;
        CurrentProjectName = "未打开项目";
        SelectedTabIndex = 0;
        StatusText = "未打开项目";
    }
    
    // ================================================================================
    // 私有方法
    // ================================================================================
    
    private async Task CreateProjectFromPickerAsync()
    {
        if (_folderPicker is null)
        {
            StatusText = "当前无法打开文件夹选择器";
            return;
        }

        string? folder = await _folderPicker.PickFolderAsync("选择新项目文件夹");

        if (string.IsNullOrWhiteSpace(folder))
        {
            StatusText = "已取消新建项目";
            return;
        }

        try
        {
            ProjectInfo project = _projectService.CreateProject(folder);
            EnterEditor(project, "项目已创建");
        }
        catch (Exception ex)
        {
            StatusText = $"创建失败：{ex.Message}";
        }
    }

    private async Task OpenProjectFromPickerAsync()
    {
        if (_folderPicker is null)
        {
            StatusText = "当前无法打开文件夹选择器";
            return;
        }

        string? folder = await _folderPicker.PickFolderAsync("选择项目文件夹");

        if (string.IsNullOrWhiteSpace(folder))
        {
            StatusText = "已取消打开项目";
            return;
        }

        try
        {
            ProjectInfo project = _projectService.OpenProject(folder);
            EnterEditor(project, "项目已打开");
        }
        catch (Exception ex)
        {
            StatusText = $"打开失败：{ex.Message}";
        }
    }

    private void ImportPreview()
    {
        StatusText = "M0：导入 Excel / CSV 占位";
    }
    
    private void EnterEditor(ProjectInfo project, string action)
    {
        CurrentProjectName = project.Name;
        IsProjectOpen = true;
        SelectedTabIndex = 0;
        StatusText = $"{action}：{project.Name}";
    }
}