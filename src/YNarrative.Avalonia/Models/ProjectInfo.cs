using System;

namespace YNarrative.Avalonia.Models;

public sealed class ProjectInfo
{
    // ================================================================================
    // 字段
    // ================================================================================
    
    public string Name { get; set; } = "未命名项目";
    public string Author { get; set; } = "未知作者";
    public string Version { get; set; } = "0.0.0";
    public Locale DefaultLocale { get; set; } = Locale.ZhCn;
    public OutputFormat OutputFormat { get; set; } = OutputFormat.Json;
    public RuntimeLayout RuntimeLayout { get; set; } = RuntimeLayout.Adjacency;
    public BinaryLayout BinaryLayout { get; set; } = BinaryLayout.EdgeSet;
    public string Description { get; set; } = "暂无描述";
    public DateTimeOffset CreateTime { get; set; } = DateTimeOffset.UtcNow;
    
    /// <summary>
    /// 新建项目时重置默认值
    /// </summary>
    public void Reset()
    {
        Name = "未命名项目";
        Author = "未知作者";
        Version = "0.0.0";
        DefaultLocale = Locale.ZhCn;
        OutputFormat = OutputFormat.Json;
        RuntimeLayout = RuntimeLayout.Adjacency;
        BinaryLayout = BinaryLayout.EdgeSet;
        Description = "暂无描述";
        CreateTime = DateTimeOffset.UtcNow;
    }
    
    // ================================================================================
    // 事件
    // ================================================================================
    
    public event Action? Changed;
    
    public void NotifyChanged()
    {
        Changed?.Invoke();
    }
}