using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 提供章节数据的读取与创建操作。
/// </summary>
/// <remarks>
/// 负责调用 <see cref="ChapterRepository"/> 访问章节表，
/// 并通过 <see cref="ProjectDbFactory"/> 获取当前项目数据库连接。
/// </remarks>
public sealed class ChapterService
{
    private readonly ProjectDbFactory _dbFactory;
    private readonly ChapterRepository _chapterRepository;
    
    public ChapterService(ProjectStorage projectStorage)
    {
        _dbFactory = projectStorage.DbFactory;
        _chapterRepository = projectStorage.ChapterRepository;
    }
    
    public IReadOnlyList<ChapterInfo> GetChapters()
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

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
        
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        
        while (true)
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
    }
}