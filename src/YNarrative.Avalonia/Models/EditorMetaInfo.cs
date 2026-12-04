using System;

namespace YNarrative.Avalonia.Models;

public sealed class EditorMetaInfo
{
    public string? DatabasePath { get; set; }
    
    /// <summary>
    /// 清除编辑器元信息
    /// </summary>
    public void Clear()
    {
        DatabasePath = null;
    }
}