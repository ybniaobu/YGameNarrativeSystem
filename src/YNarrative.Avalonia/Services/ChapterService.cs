using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 提供章节数据的新增和更新操作。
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
    
    
    /// <summary>
    /// 新增章节数据。
    /// </summary>
    /// <param name="chapter">要新增的章节信息</param>
    public bool AddChapter(ChapterInfo chapter)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        return _chapterRepository.Insert(connection, chapter);
    }

    /// <summary>
    /// 更新章节数据。
    /// </summary>
    /// <param name="chapter">要更新的章节信息</param>
    public void UpdateChapter(ChapterInfo chapter)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _chapterRepository.Update(connection, chapter);
    }
}