using System;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class ProjectSession
{
    public TableData<ProjectInfo> ProjectContext { get; } = new(1);
    public KeyedTableData<ChapterInfo> ChapterContext { get; } = new();
    public KeyedTableData<CharacterInfo> CharacterContext { get; } = new();
    
    public TableData<EditorMetaInfo> EditorMetaContext { get; } = new(1);
    
    
    // ================================================================================
    // 事件
    // ================================================================================
    
    public bool IsProjectOpened { get; private set; } = false;
    
    public event Action? ProjectOpened;
    public event Action? ProjectClosed;
    
    public void NotifyOpenProject()
    {
        IsProjectOpened = true;
        ProjectOpened?.Invoke();
    }
    
    public void NotifyCloseProject()
    {
        IsProjectOpened = false;
        ProjectClosed?.Invoke();
    }
    
    public void ClearAllContexts()
    {
        ProjectContext.Clear();
        EditorMetaContext.Clear();
        ChapterContext.Clear();
        CharacterContext.Clear();
    }
}