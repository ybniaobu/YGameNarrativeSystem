using System;
using System.Collections.Generic;

namespace YNarrative.Avalonia.Models;

public sealed class ProjectInfo : IEntity
{
    public string Name { get; set; } = "未命名项目";
    public string Author { get; set; } = "未知作者";
    public string Version { get; set; } = "0.0.0";
    public Locale DefaultLocale { get; set; } = Locale.ZhCn;
    public OutputFormat OutputFormat { get; set; } = OutputFormat.Json;
    public RuntimeLayout RuntimeLayout { get; set; } = RuntimeLayout.Adjacency;
    public BinaryLayout BinaryLayout { get; set; } = BinaryLayout.EdgeSet;
    public string Description { get; set; } = "暂无描述";
    public DateTimeOffset CreateTime { get; set; } = DateTimeOffset.UtcNow;
    
    public List<Locale> SupportedLocales { get; set; } = [Locale.ZhCn];
}