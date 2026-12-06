using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 负责将章节数据写入项目数据库。
/// </summary>
/// <remarks>
/// 负责通过 <see cref="ProjectDbFactory"/> 获取当前项目数据库连接，并调用 <see cref="ChapterRepository"/> 写入章节表。
/// 该服务只处理章节的持久化操作，不负责维护 <see cref="ProjectSession.ChapterContext"/> 中的内存数据。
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
    /// 将新章节写入项目数据库。
    /// </summary>
    /// <param name="chapter">要写入的章节数据。</param>
    /// <returns>
    /// 如果 <c>Uid</c>、<c>Id</c> 已存在，又或者不满足其它约束条件，则返回 false。
    /// </returns>
    public bool AddChapter(ChapterInfo chapter)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        return _chapterRepository.Insert(connection, chapter);
    }

    /// <summary>
    /// 将章节的修改更新进项目数据库。
    /// </summary>
    /// <param name="chapter">要更新的章节数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的章节。
    /// </exception>
    public void UpdateChapter(ChapterInfo chapter)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _chapterRepository.Update(connection, chapter);
    }
    
    /// <summary>
    /// 从项目数据库中删除指定章节。
    /// </summary>
    /// <param name="chapter">要删除的章节数据。</param>
    public void DeleteChapter(ChapterInfo chapter)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _chapterRepository.Delete(connection, chapter.Uid);
    }
}