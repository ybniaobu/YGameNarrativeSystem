using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class ChapterService
{
    private readonly SqliteConnectionManager _connectionManager;
    private readonly ChapterRepository _chapterRepository;
    
    private readonly ProjectSession _projectSession;
    
    public ChapterService(SqliteConnectionManager connectionManager, ChapterRepository chapterRepository, ProjectSession projectSession)
    {
        _connectionManager = connectionManager;
        _chapterRepository = chapterRepository;
        _projectSession = projectSession;
    }
    
    public IReadOnlyList<ChapterInfo> GetChapters()
    {
        string databasePath = GetDatabasePath();

        if (!File.Exists(databasePath))
        {
            throw new FileNotFoundException(
                "找不到项目数据库。",
                databasePath);
        }

        using SqliteConnection connection =
            _connectionManager.Open(
                databasePath,
                SqliteOpenMode.ReadWrite);

        return _chapterRepository.GetAll(connection);
    }
    
    public ChapterInfo CreateChapter(string id, string title)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("章节 id 不能为空。", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("章节标题不能为空。", nameof(title));
        }

        string databasePath = GetDatabasePath();
        if (!File.Exists(databasePath))
        {
            throw new FileNotFoundException("找不到项目数据库。", databasePath);
        }

        using SqliteConnection connection = _connectionManager.Open(databasePath, SqliteOpenMode.ReadWrite);

        const int maxAttempts = 5;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            ChapterInfo chapter = new()
            {
                Uid = UidGenerator.CreateUid(),
                Id = id.Trim(),
                Title = title.Trim(),
                Description = null,
                Note = null,
                Status = "draft",
                UpdatedAt = DateTimeOffset.UtcNow
            };

            if (_chapterRepository.Insert(connection, chapter))
            {
                return chapter;
            }
        }

        throw new InvalidOperationException("生成唯一章节 UID 失败。");
    }
    
    private string GetDatabasePath()
    {
        string? databasePath = _projectSession.DatabasePath;

        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new InvalidOperationException("没有打开项目。");
        }

        return databasePath;
    }
}