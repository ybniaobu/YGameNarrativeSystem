using System;

namespace YNarrative.Avalonia.Models;

public sealed class EditorMetaInfo : IEntity
{
    public string EditorVersion { get; set; } = "0.0.0";
    
    /// <summary>
    /// 清除编辑器元信息
    /// </summary>
    public void Clear()
    {
        EditorVersion = "0.0.0";
    }
}