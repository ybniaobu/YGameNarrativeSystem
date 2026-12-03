using System;

namespace YNarrative.Avalonia.Models;

public sealed class EditorMetaInfo
{
    public string? DatabasePath { get; set; }
    
    public bool IsProjectOpen => DatabasePath is not null;
    
    /// <summary>
    /// 清除编辑器元信息
    /// </summary>
    public void Clear()
    {
        DatabasePath = null;
    }
    
    /// <summary>
    /// 项目打开或关闭状态发生变化时触发的事件
    /// </summary>
    public event Action? ProjectStateChanged;
    
    public void NotifyProjectStateChanged()
    {
        ProjectStateChanged?.Invoke();
    }
}