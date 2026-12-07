using System;
using Microsoft.Data.Sqlite;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 项目数据库访问组件的容器。
/// </summary>
/// <remarks>
/// 持有数据库连接工厂和各个表的仓储实例，由应用在启动时创建一次，并注入到项目、章节等服务中。
/// </remarks>
public sealed class ProjectStorage
{
    public ProjectDbFactory DbFactory { get; } = new ();
    
    public ProjectRepository ProjectRepository { get; } = new ();
    public ChapterRepository ChapterRepository { get; } = new ();
    public CharacterRepository CharacterRepository { get; } = new ();
    public SceneRepository SceneRepository { get; } = new ();
    public SceneLinkRepository SceneLinkRepository { get; } = new ();
    public LineRepository LineRepository { get; } = new ();
    public LineLinkRepository LineLinkRepository { get; } = new ();
}