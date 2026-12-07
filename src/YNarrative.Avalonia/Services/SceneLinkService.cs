using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 负责将场景连线数据写入项目数据库。
/// </summary>
/// <remarks>
/// 场景连线只用于编辑器规划，不参与运行时和烘焙。
/// </remarks>
public sealed class SceneLinkService
{
    private readonly ProjectDbFactory _dbFactory;
    private readonly SceneLinkRepository _sceneLinkRepository;

    /// <summary>
    /// 初始化场景连线持久化服务。
    /// </summary>
    /// <param name="projectStorage">项目数据库存储组件。</param>
    public SceneLinkService(ProjectStorage projectStorage)
    {
        _dbFactory = projectStorage.DbFactory;
        _sceneLinkRepository = projectStorage.SceneLinkRepository;
    }

    /// <summary>
    /// 将新场景连线写入项目数据库。
    /// </summary>
    /// <param name="sceneLink">要写入的场景连线。</param>
    /// <returns>
    /// 写入成功返回 <see langword="true"/>；
    /// 如果 <c>uid</c> 已存在而未插入，则返回 <see langword="false"/>。
    /// </returns>
    public bool AddSceneLink(SceneLinkInfo sceneLink)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        return _sceneLinkRepository.Insert(connection, sceneLink);
    }

    /// <summary>
    /// 将场景连线的修改写入项目数据库。
    /// </summary>
    /// <param name="sceneLink">包含最新字段值的场景连线。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的场景连线。
    /// </exception>
    public void UpdateSceneLink(SceneLinkInfo sceneLink)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        _sceneLinkRepository.Update(connection, sceneLink);
    }

    /// <summary>
    /// 从项目数据库中删除指定场景连线。
    /// </summary>
    /// <param name="sceneLink">要删除的场景连线。</param>
    public void DeleteSceneLink(SceneLinkInfo sceneLink)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        _sceneLinkRepository.Delete(connection, sceneLink.Uid);
    }
}
