using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 负责将台词连线数据写入项目数据库。
/// </summary>
public sealed class LineLinkService
{
    private readonly ProjectDbFactory _dbFactory;
    private readonly LineLinkRepository _lineLinkRepository;

    /// <summary>
    /// 初始化台词连线持久化服务。
    /// </summary>
    public LineLinkService(ProjectStorage projectStorage)
    {
        _dbFactory = projectStorage.DbFactory;
        _lineLinkRepository = projectStorage.LineLinkRepository;
    }

    public bool AddLineLink(LineLinkInfo lineLink)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        return _lineLinkRepository.Insert(connection, lineLink);
    }

    public void UpdateLineLink(LineLinkInfo lineLink)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _lineLinkRepository.Update(connection, lineLink);
    }

    public void DeleteLineLink(LineLinkInfo lineLink)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _lineLinkRepository.Delete(connection, lineLink.Uid);
    }
}
