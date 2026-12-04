using System;
using System.Collections.ObjectModel;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;
using YNarrative.Avalonia.Services;

namespace YNarrative.Avalonia.ViewModels.Tables;

public sealed record ProjectTableRow
{
    public required string Name { get; init; }
    public required string Author { get; init; }
    public required string Version { get; init; }
    public required string DefaultLocale { get; init; }
    public required string OutputFormat { get; init; }
    public required string RuntimeLayout { get; init; }
    public required string BinaryLayout { get; init; }
    public required string CreateTime { get; init; }
    public required string Description { get; init; }
}

public partial class ProjectTableViewModel : ViewModelBase
{
    private readonly ProjectInfo _projectInfo;
    
    public ProjectTableViewModel(ProjectSession projectSession)
    {
        _projectInfo = projectSession.ProjectInfo;
        
        _projectInfo.Changed += OnProjectInfoChanged;
    }
    
    // ================================================================================
    // 观察字段
    // ================================================================================
    
    public ObservableCollection<ProjectTableRow> Rows { get; } = new();
    
    // ================================================================================
    // 私有方法
    // ================================================================================
    
    private void OnProjectInfoChanged()
    {
        Refresh();
    }
    
    private void Refresh()
    {
        Rows.Clear();
        
        Rows.Add(new ProjectTableRow
        {
            Name = _projectInfo.Name,
            Author = _projectInfo.Author,
            Version = _projectInfo.Version,
            DefaultLocale = _projectInfo.DefaultLocale.ToDisplayName(),
            OutputFormat = _projectInfo.OutputFormat.ToString(),
            RuntimeLayout = _projectInfo.RuntimeLayout.ToString(),
            BinaryLayout = _projectInfo.BinaryLayout.ToString(),
            CreateTime = _projectInfo.CreateTime
                .ToLocalTime()
                .ToString("yyyy-MM-dd HH:mm:ss"),
            Description = _projectInfo.Description
        });
    }
}