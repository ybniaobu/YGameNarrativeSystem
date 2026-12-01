using System;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class ProjectSession
{
    public ProjectContext? CurrentContext { get; private set; }

    public ProjectInfo? CurrentProject => CurrentContext?.Info;

    public ProjectLocation? CurrentLocation => CurrentContext?.Location;

    public string? DatabasePath => CurrentContext?.Location.DatabasePath;

    public event Action? CurrentProjectChanged;

    public void SetProject(ProjectContext? context)
    {
        CurrentContext = context;
        CurrentProjectChanged?.Invoke();
    }
}