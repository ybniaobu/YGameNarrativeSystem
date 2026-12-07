using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 负责将台词数据写入项目数据库。
/// </summary>
public sealed class LineService
{
    private readonly ProjectDbFactory _dbFactory;
    private readonly LineRepository _lineRepository;

    /// <summary>
    /// 初始化台词持久化服务。
    /// </summary>
    /// <param name="projectStorage">项目数据库存储组件。</param>
    public LineService(ProjectStorage projectStorage)
    {
        _dbFactory = projectStorage.DbFactory;
        _lineRepository = projectStorage.LineRepository;
    }

    /// <summary>
    /// 将新台词写入项目数据库。
    /// </summary>
    /// <param name="line">要写入的台词数据。</param>
    /// <returns>
    /// 写入成功返回 <see langword="true"/>；
    /// 如果 <c>uid</c> 已存在而未插入，则返回 <see langword="false"/>。
    /// </returns>
    public bool AddLine(LineInfo line)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        return _lineRepository.Insert(connection, line);
    }

    /// <summary>
    /// 将台词的修改写入项目数据库。
    /// </summary>
    /// <param name="line">包含最新字段值的台词数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的台词。
    /// </exception>
    public void UpdateLine(LineInfo line)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        _lineRepository.Update(connection, line);
    }

    /// <summary>
    /// 从项目数据库中删除指定台词。
    /// </summary>
    /// <param name="line">要删除的台词数据。</param>
    public void DeleteLine(LineInfo line)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        _lineRepository.Delete(connection, line.Uid);
    }
}
