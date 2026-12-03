using System;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class ProjectSession
{
    public ProjectContext ProjectContext { get; } = new();
    public EditorContext EditorContext { get; } = new();
    
    
    
    public ProjectInfo ProjectInfo => ProjectContext.ProjectInfo;

    public EditorMetaInfo EditorMetaInfo => EditorContext.EditorMetaInfo;
}