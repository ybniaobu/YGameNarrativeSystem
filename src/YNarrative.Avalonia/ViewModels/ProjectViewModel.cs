using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels;

public partial class ProjectViewModel : ViewModelBase
{
    private readonly ProjectSession _projectSession;
    
    private readonly ProjectService _projectService;
    private readonly LogService _logService;
    
    public ProjectViewModel(
        ProjectSession projectSession,
        ProjectService projectService, 
        LogService logService)
    {
        _projectSession = projectSession;
        _projectService = projectService;
        _logService = logService;
        
        _projectSession.CurrentProjectChanged += OnCurrentProjectChanged;
        OnCurrentProjectChanged();
    }
    
    // ================================================================================
    // 选项
    // ================================================================================
    
    public IReadOnlyList<EnumOption<Locale>> LocaleOptions { get; } =
    [
        new(Locale.ZhCn, "简体中文"),
        new(Locale.ZhTw, "繁体中文"),
        new(Locale.EnUs, "English"),
        new(Locale.JaJp, "日本語"),
        new(Locale.KoKr, "한국어")
    ];
    
    public IReadOnlyList<EnumOption<OutputFormat>> OutputFormatOptions { get; } =
    [
        new(OutputFormat.Json, "JSON"),
        new(OutputFormat.Sqlite, "SQLite"),
        new(OutputFormat.Binary, "Binary")
    ];

    public IReadOnlyList<EnumOption<RuntimeLayout>> RuntimeLayoutOptions { get; } =
    [
        new(RuntimeLayout.Adjacency, "Adjacency"),
        new(RuntimeLayout.Csr, "CSR")
    ];

    public IReadOnlyList<EnumOption<BinaryLayout>> BinaryLayoutOptions { get; } =
    [
        new(BinaryLayout.EdgeSet, "Edge Set"),
        new(BinaryLayout.Csr, "CSR")
    ];
    
    // ================================================================================
    // 项目状态
    // ================================================================================
    
    [ObservableProperty]
    public partial bool IsProjectOpen { get; set; }
    
    [ObservableProperty]
    public partial ProjectInfo? CurrentProject { get; set; }
    
    // ================================================================================
    // 编辑状态
    // ================================================================================
    
    [ObservableProperty]
    public partial string CurrentProjectName { get; set; } = "未打开项目";
    
    [ObservableProperty]
    public partial ProjectLocation? CurrentLocation { get; set; }
    
    [ObservableProperty]
    public partial string EditName { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string EditAuthor { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string EditVersion { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial EnumOption<Locale>? SelectedLocale { get; set; }
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsBinaryLayoutEnabled))]
    public partial EnumOption<OutputFormat>? SelectedOutputFormat { get; set; }

    [ObservableProperty]
    public partial EnumOption<RuntimeLayout>? SelectedRuntimeLayout { get; set; }

    [ObservableProperty]
    public partial EnumOption<BinaryLayout>? SelectedBinaryLayout { get; set; }

    public bool IsBinaryLayoutEnabled =>
        SelectedOutputFormat?.Value == OutputFormat.Binary;
    
    [ObservableProperty]
    public partial string EditDescription { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string StatusText { get; set; } = "未打开项目";
    
    // ================================================================================
    // 命令
    // ================================================================================
    
    [RelayCommand]
    private void SaveProject()
    {
        if (CurrentProject is null)
        {
            StatusText = "没有打开项目";
            return;
        }
        
        if (CurrentLocation is null)
        {
            StatusText = "项目位置不存在";
            return;
        }

        if (string.IsNullOrWhiteSpace(EditName))
        {
            StatusText = "项目名称不能为空";
            return;
        }
        
        if (string.IsNullOrWhiteSpace(EditVersion))
        {
            StatusText = "项目版本不能为空";
            return;
        }
        
        if (SelectedLocale is null)
        {
            StatusText = "请选择默认语言";
            return;
        }
        
        if (SelectedOutputFormat is null)
        {
            StatusText = "请选择输出格式";
            return;
        }

        if (SelectedRuntimeLayout is null)
        {
            StatusText = "请选择运行时布局";
            return;
        }

        if (SelectedBinaryLayout is null)
        {
            StatusText = "请选择 Binary 布局";
            return;
        }

        try
        {
            ProjectInfo updated = CurrentProject with
            {
                Name = EditName.Trim(),
                Author = string.IsNullOrWhiteSpace(EditAuthor)
                    ? null
                    : EditAuthor.Trim(),
                Version = EditVersion.Trim(),
                Description = string.IsNullOrWhiteSpace(EditDescription)
                    ? null
                    : EditDescription.Trim(),
                DefaultLocale = SelectedLocale.Value,
                OutputFormat = SelectedOutputFormat.Value,
                RuntimeLayout = SelectedRuntimeLayout.Value,
                BinaryLayout = SelectedBinaryLayout.Value
            };

            _projectService.SaveProject(updated, CurrentLocation);

            CurrentProject = updated;
            CurrentProjectName = updated.Name;
            _projectSession.SetProject(new ProjectContext
            {
                Info = updated,
                Location = CurrentLocation
            });
            StatusText = "项目已保存";
            _logService.Info($"项目已保存：{updated.Name}");
        }
        catch (Exception e)
        {
            StatusText = $"保存失败：{e.Message}";
            _logService.Error($"保存失败：{e.Message}");
        }
    }

    private void OnCurrentProjectChanged()
    {
        ProjectContext? context = _projectSession.CurrentContext;

        if (context is null)
        {
            IsProjectOpen = false;
            CurrentProject = null;
            CurrentLocation = null;
            CurrentProjectName = "未打开项目";
            EditName = string.Empty;
            EditAuthor = string.Empty;
            EditVersion = string.Empty;
            SelectedLocale = null;
            SelectedOutputFormat = null;
            SelectedRuntimeLayout = null;
            SelectedBinaryLayout = null;
            EditDescription = string.Empty;
            StatusText = "未打开项目";
            return;
        }

        ProjectInfo project = context.Info;
        CurrentProject = project;
        CurrentLocation = context.Location;
        CurrentProjectName = project.Name;
        EditName = project.Name;
        EditAuthor = project.Author ?? string.Empty;
        EditVersion = project.Version;
        SelectedLocale = FindOption(LocaleOptions, project.DefaultLocale);
        SelectedOutputFormat = FindOption(OutputFormatOptions, project.OutputFormat);
        SelectedRuntimeLayout = FindOption(RuntimeLayoutOptions, project.RuntimeLayout);
        SelectedBinaryLayout = FindOption(BinaryLayoutOptions, project.BinaryLayout);
        EditDescription = project.Description ?? string.Empty;
        IsProjectOpen = true;
        StatusText = $"项目已打开：{project.Name}";
    }
    
    private static EnumOption<T>? FindOption<T>(
        IReadOnlyList<EnumOption<T>> options,
        T value)
        where T : struct, Enum
    {
        foreach (EnumOption<T> option in options)
        {
            if (EqualityComparer<T>.Default.Equals(option.Value, value))
            {
                return option;
            }
        }

        return null;
    }
}