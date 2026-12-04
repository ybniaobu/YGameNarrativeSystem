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
    private readonly ProjectRepository _repository;
    
    private readonly ProjectSession _projectSession;
    private readonly ProjectContext _projectContext;
    private readonly ProjectInfo _projectInfo;
    private readonly EditorMetaInfo _editorMetaInfo;
    
    public ProjectService(
        ProjectStorage projectStorage,
        ProjectSession projectSession)
    {
        _dbFactory = projectStorage.DbFactory;
        
        _repository = projectStorage.ProjectRepository;
        
        _projectSession = projectSession;
        _projectContext = projectSession.ProjectContext;
        _projectInfo = _projectContext.ProjectInfo;
        _editorMetaInfo = projectSession.EditorContext.EditorMetaInfo;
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
        
        // 设置项目数据
        _projectInfo.Reset();
        _repository.Initialize(connection, _projectInfo);
        
        _editorMetaInfo.Clear();
        _editorMetaInfo.DatabasePath = dbPath;
        
        _projectContext.ClearChapters();
        
        // 通知事件发生
        _projectSession.NotifyOpenProject();
        _projectInfo.NotifyChanged();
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
        _repository.Load(connection, _projectInfo);
        
        _editorMetaInfo.DatabasePath = dbPath;
        
        
        // 通知事件发生
        _projectSession.NotifyOpenProject();
        _projectInfo.NotifyChanged();
    }
    
    /// <summary>
    /// 将当前项目数据保存到数据库。
    /// </summary>
    /// <param name="info">要保存的项目信息。</param>
    /// <exception cref="InvalidOperationException">项目数据库缺少 project 记录</exception>
    public void SaveProject(ProjectInfo info)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _repository.Update(connection, info);
    }
    
    /// <summary>
    /// 关闭当前项目并清理项目会话。
    /// </summary>
    public void CloseProject()
    {
        // 清空项目上下文
        _editorMetaInfo.Clear();
        
        // 关闭数据库连接并重置项目数据库路径
        _dbFactory.SetProjectDbPath(null);
        
        // 通知事件发生
        _projectSession.NotifyCloseProject();
    }
}