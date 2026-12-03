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
    private readonly ProjectInfo _projectInfo;
    
    private readonly ProjectService _projectService;
    private readonly LogService _logService;
    
    public ProjectViewModel(
        ProjectSession projectSession,
        ProjectService projectService, 
        LogService logService)
    {
        _projectInfo = projectSession.ProjectInfo;
        
        _projectService = projectService;
        _logService = logService;
        
        _projectInfo.Changed += OnProjectInfoChanged;
        OnProjectInfoChanged();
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
        new(Models.OutputFormat.Json, "JSON"),
        new(Models.OutputFormat.Sqlite, "SQLite"),
        new(Models.OutputFormat.Binary, "Binary")
    ];

    public IReadOnlyList<EnumOption<RuntimeLayout>> RuntimeLayoutOptions { get; } =
    [
        new(Models.RuntimeLayout.Adjacency, "Adjacency"),
        new(Models.RuntimeLayout.Csr, "CSR")
    ];

    public IReadOnlyList<EnumOption<BinaryLayout>> BinaryLayoutOptions { get; } =
    [
        new(Models.BinaryLayout.EdgeSet, "Edge Set"),
        new(Models.BinaryLayout.Csr, "CSR")
    ];
    
    // ================================================================================
    // 编辑字段
    // ================================================================================
    
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Author { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial string Version { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial EnumOption<Locale>? DefaultLocale { get; set; }
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsBinaryEnabled))]
    public partial EnumOption<OutputFormat>? OutputFormat { get; set; }

    [ObservableProperty]
    public partial EnumOption<RuntimeLayout>? RuntimeLayout { get; set; }

    [ObservableProperty]
    public partial EnumOption<BinaryLayout>? BinaryLayout { get; set; }

    public bool IsBinaryEnabled => OutputFormat?.Value == Models.OutputFormat.Binary;
    
    [ObservableProperty]
    public partial string Description { get; set; } = string.Empty;
    
    public DateTimeOffset CreateTime => _projectInfo.CreateTime;
    
    [ObservableProperty]
    public partial string StatusText { get; set; } = "未打开项目";
    
    // ================================================================================
    // 命令
    // ================================================================================
    
    [RelayCommand]
    private void SaveProject()
    {
        try
        {
            _projectInfo.Name = Name.Trim();
            _projectInfo.Author = Author.Trim();
            _projectInfo.Version = Version.Trim();
            _projectInfo.DefaultLocale = DefaultLocale!.Value;
            _projectInfo.OutputFormat = OutputFormat!.Value;
            _projectInfo.RuntimeLayout = RuntimeLayout!.Value;
            _projectInfo.BinaryLayout = BinaryLayout!.Value;
            _projectInfo.Description = Description.Trim();

            _projectService.SaveProject(_projectInfo);
            StatusText = "项目已保存";
        }
        catch (Exception e)
        {
            StatusText = $"保存失败：{e.Message}";
            _logService.Error($"保存失败：{e.Message}");
        }
    }
    
    private void OnProjectInfoChanged()
    {
        Name = _projectInfo.Name;
        Author = _projectInfo.Author;
        Version = _projectInfo.Version;
        DefaultLocale = FindOption(LocaleOptions, _projectInfo.DefaultLocale);
        OutputFormat = FindOption(OutputFormatOptions, _projectInfo.OutputFormat);
        RuntimeLayout = FindOption(RuntimeLayoutOptions, _projectInfo.RuntimeLayout);
        BinaryLayout = FindOption(BinaryLayoutOptions, _projectInfo.BinaryLayout);
        Description = _projectInfo.Description;
        
        OnPropertyChanged(nameof(CreateTime));
        
        StatusText = $"项目已打开：{_projectInfo.Name}";
    }

    private static EnumOption<T> FindOption<T>(IReadOnlyList<EnumOption<T>> options, T value) where T : struct, Enum
    {
        foreach (EnumOption<T> option in options)
        {
            if (EqualityComparer<T>.Default.Equals(option.Value, value))
            {
                return option;
            }
        }
        
        throw new InvalidOperationException($"没有找到枚举选项：{value}");
    }
}