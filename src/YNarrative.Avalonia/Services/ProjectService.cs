using System;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class ProjectService
{
    private const string DatabaseFileName = "narrative_editor.sqlite";
    
    private readonly SqliteConnectionManager _connectionManager;
    private readonly ProjectRepository _projectRepository;
    
    public ProjectService(SqliteConnectionManager connectionManager, ProjectRepository projectRepository)
    {
        _connectionManager = connectionManager;
        _projectRepository = projectRepository;
    }
    
    public ProjectContext CreateProject(string? folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
        {
            throw new ArgumentException("项目目录不能为空。", nameof(folderPath));
        }

        string fullFolderPath = Path.GetFullPath(folderPath);
        string databasePath = Path.Combine(fullFolderPath, DatabaseFileName);

        if (File.Exists(databasePath))
        {
            throw new InvalidOperationException($"项目已存在：{databasePath}");
        }
        
        ProjectInfo project = new() // TODO: 默认值写在 ProjectInfo 里
        {
            Name = "未命名项目",
            Author = null,
            Version = "0.1.0",
            DefaultLocale = Locale.ZhCn,
            OutputFormat = OutputFormat.Json,
            RuntimeLayout = RuntimeLayout.Adjacency,
            BinaryLayout = BinaryLayout.EdgeSet,
            Description = null,
            CreateTime = DateTimeOffset.UtcNow,
        };
        
        ProjectLocation location = new()
        {
            FolderPath = fullFolderPath,
            DatabasePath = databasePath
        };

        using SqliteConnection connection = _connectionManager.Open(databasePath, SqliteOpenMode.ReadWriteCreate);
        DatabaseSchema.Initialize(connection);
        _projectRepository.Insert(connection, project);

        return new ProjectContext
        {
            Info = project,
            Location = location
        };
    }

    public ProjectContext OpenProject(string? databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException(
                "数据库路径不能为空。",
                nameof(databasePath));
        }

        string fullDatabasePath = Path.GetFullPath(databasePath);

        string? fullFolderPath = Path.GetDirectoryName(fullDatabasePath);

        if (string.IsNullOrWhiteSpace(fullFolderPath))
        {
            throw new InvalidOperationException("无法确定项目目录。");
        }

        if (!File.Exists(fullDatabasePath))
        {
            throw new FileNotFoundException(
                "找不到项目数据库。",
                fullDatabasePath);
        }

        using SqliteConnection connection = _connectionManager.Open(fullDatabasePath, SqliteOpenMode.ReadWrite);
        ProjectInfo? project = _projectRepository.Load(connection);

        if (project is null)
        {
            throw new InvalidOperationException("项目数据库缺少 project 记录。");
        }
        
        ProjectLocation location = new()
        {
            FolderPath = fullFolderPath,
            DatabasePath = fullDatabasePath
        };

        return new ProjectContext
        {
            Info = project,
            Location = location
        };
    }
    
    public void SaveProject(ProjectInfo info, ProjectLocation location)
    {
        if (string.IsNullOrWhiteSpace(location.DatabasePath))
        {
            throw new ArgumentException("项目数据库路径不能为空。", nameof(location));
        }

        using SqliteConnection connection = _connectionManager.Open(location.DatabasePath, SqliteOpenMode.ReadWrite);

        _projectRepository.Update(connection, info);
    }
}