using System;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class ProjectService
{
    private readonly ProjectDbFactory _dbFactory;
    
    private readonly ProjectRepository _repository;
    
    private readonly ProjectInfo _projectInfo;
    private readonly EditorMetaInfo _editorMetaInfo;
    
    public ProjectService(
        ProjectStorage projectStorage,
        ProjectSession projectSession)
    {
        _dbFactory = projectStorage.DbFactory;
        
        _repository = projectStorage.ProjectRepository;
        
        _projectInfo = projectSession.ProjectContext.ProjectInfo;
        _editorMetaInfo = projectSession.EditorContext.EditorMetaInfo;
    }
    
    /// <summary>
    /// 创建新项目
    /// </summary>
    /// <param name="dbPath">项目数据库路径</param>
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
        
        _editorMetaInfo.NotifyProjectStateChanged();
        _projectInfo.NotifyChanged();
    }

    /// <summary>
    /// 打开现有项目
    /// </summary>
    /// <param name="dbPath">项目数据库路径</param>
    /// <exception cref="InvalidOperationException">非项目数据库或项目数据库缺少 project 记录</exception>
    public void OpenProject(string dbPath)
    {
        // 打开数据库连接并验证是否为项目数据库
        using SqliteConnection connection = _dbFactory.OpenConnection(dbPath, SqliteOpenMode.ReadWrite);
        _dbFactory.ValidateDb(connection);
        _dbFactory.SetProjectDbPath(dbPath);
        
        // 设置项目数据
        _repository.Load(connection, _projectInfo);
        
        _editorMetaInfo.DatabasePath = dbPath;
        
        _editorMetaInfo.NotifyProjectStateChanged();
        _projectInfo.NotifyChanged();
    }
    
    /// <summary>
    /// 保存当前项目数据到数据库
    /// </summary>
    /// <param name="info">要保存的项目信息</param>
    /// <exception cref="InvalidOperationException">项目数据库缺少 project 记录</exception>
    public void SaveProject(ProjectInfo info)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _repository.Update(connection, info);
    }
    
    /// <summary>
    /// 关闭当前项目
    /// </summary>
    public void CloseProject()
    {
        // 清空项目上下文
        _editorMetaInfo.Clear();
        _editorMetaInfo.NotifyProjectStateChanged();
        
        // 关闭数据库连接并重置项目数据库路径
        _dbFactory.SetProjectDbPath(null);
    }
}