using System;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 项目服务，负责项目的创建、打开、保存和关闭。
/// </summary>
/// <remarks>
/// 通过 <see cref="ProjectStorage"/> 访问项目数据库，
/// 并将当前项目状态更新到 <see cref="ProjectSession"/>。
/// </remarks>
public sealed class ProjectService
{
    private readonly ProjectDbFactory _dbFactory;
    
    private readonly ChapterRepository _chapterRepository;
    private readonly ProjectRepository _projectRepository;
    private readonly CharacterRepository _characterRepository;
    private readonly SceneRepository _sceneRepository;
    private readonly SceneLinkRepository _sceneLinkRepository;
    private readonly LineRepository _lineRepository;
    private readonly LineLinkRepository _lineLinkRepository;
    
    private readonly ProjectSession _projectSession;
    private readonly TableData<ProjectInfo> _projectContext;
    private readonly TableData<EditorMetaInfo> _editorMetaContext;
    private readonly KeyedTableData<ChapterInfo> _chapterContext;
    private readonly KeyedTableData<CharacterInfo> _characterContext;
    private readonly KeyedTableData<SceneInfo> _sceneContext;
    private readonly TableData<SceneLinkInfo> _sceneLinkContext;
    private readonly KeyedTableData<LineInfo> _lineContext;
    private readonly TableData<LineLinkInfo> _lineLinkContext;
    
    public ProjectService(
        ProjectStorage projectStorage,
        ProjectSession projectSession)
    {
        _dbFactory = projectStorage.DbFactory;
        
        _projectRepository = projectStorage.ProjectRepository;
        _chapterRepository = projectStorage.ChapterRepository;
        _characterRepository = projectStorage.CharacterRepository;
        _sceneRepository = projectStorage.SceneRepository;
        _sceneLinkRepository = projectStorage.SceneLinkRepository;
        _lineRepository = projectStorage.LineRepository;
        _lineLinkRepository = projectStorage.LineLinkRepository;
        
        _projectSession = projectSession;
        _projectContext = projectSession.ProjectContext;
        _editorMetaContext = projectSession.EditorMetaContext;
        _chapterContext = projectSession.ChapterContext;
        _characterContext = projectSession.CharacterContext;
        _sceneContext = projectSession.SceneContext;
        _sceneLinkContext = projectSession.SceneLinkContext;
        _lineContext = projectSession.LineContext;
        _lineLinkContext = projectSession.LineLinkContext;
    }
    
    /// <summary>
    /// 创建新项目数据库并初始化项目数据。
    /// </summary>
    /// <param name="dbPath">项目数据库文件路径</param>
    public void CreateProject(string dbPath)
    {
        // 如果数据库文件已存在，则删除它及相关的 WAL、SHM、journal 文件
        if (File.Exists(dbPath))
        {
            _dbFactory.DeleteDbFiles(dbPath);
        }

        // 创建数据库文件并初始化模式对象
        using SqliteConnection connection = _dbFactory.OpenConnection(dbPath, SqliteOpenMode.ReadWriteCreate);
        _dbFactory.SetProjectDbPath(dbPath);
        _dbFactory.CreateSchema(connection);
        
        // 初始化项目数据
        _projectSession.ClearAllContexts();
        _projectRepository.Create(connection, _projectContext);
        
        // 通知事件发生
        _projectSession.NotifyOpenProject();
    }

    /// <summary>
    /// 打开现有项目数据库并加载项目数据。
    /// </summary>
    /// <param name="dbPath">项目数据库文件路径</param>
    /// <exception cref="InvalidOperationException">不是有效的项目数据库，或缺少 project 记录。</exception>
    public void OpenProject(string dbPath)
    {
        // 打开数据库连接并验证是否为项目数据库
        using SqliteConnection connection = _dbFactory.OpenConnection(dbPath, SqliteOpenMode.ReadWrite);
        _dbFactory.ValidateDb(connection);
        _dbFactory.SetProjectDbPath(dbPath);
        
        // 设置项目数据
        _projectSession.ClearAllContexts();
        _projectRepository.Load(connection, _projectContext);
        _chapterRepository.Load(connection, _chapterContext);
        _characterRepository.Load(connection, _characterContext);
        _sceneRepository.Load(connection, _sceneContext);
        _sceneLinkRepository.Load(connection, _sceneLinkContext);
        _lineRepository.Load(connection, _lineContext);
        _lineLinkRepository.Load(connection, _lineLinkContext);
        
        // 通知事件发生
        _projectSession.NotifyOpenProject();
    }
    
    /// <summary>
    /// 将当前项目数据保存到数据库。
    /// </summary>
    /// <exception cref="InvalidOperationException">项目数据库缺少 project 记录</exception>
    public void SaveProject()
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _projectRepository.Update(connection, _projectContext);
    }
    
    /// <summary>
    /// 关闭当前项目并清理项目会话。
    /// </summary>
    public void CloseProject()
    {
        // 关闭前优化数据库以减少碎片和提高查询性能
        _dbFactory.OptimizeDb();
        
        // 关闭数据库连接并重置项目数据库路径
        _dbFactory.SetProjectDbPath(null);
        
        // 通知事件发生
        _projectSession.NotifyCloseProject();
    }
}