using System;
using Microsoft.Data.Sqlite;

namespace YNarrative.Avalonia.Data;

public sealed class ProjectStorage
{
    public ProjectDbFactory DbFactory { get; } = new ();
    
    public ProjectRepository ProjectRepository { get; } = new ();
    public ChapterRepository ChapterRepository { get; } = new ();
}