using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 负责将场景数据写入项目数据库。
/// </summary>
/// <remarks>
/// 该服务只处理场景的持久化操作，
/// 不负责维护 <see cref="ProjectSession.SceneContext"/> 中的内存数据。
/// </remarks>
public sealed class SceneService
{
    private readonly ProjectDbFactory _dbFactory;
    private readonly SceneRepository _sceneRepository;

    /// <summary>
    /// 初始化场景持久化服务。
    /// </summary>
    /// <param name="projectStorage">项目数据库存储组件。</param>
    public SceneService(ProjectStorage projectStorage)
    {
        _dbFactory = projectStorage.DbFactory;
        _sceneRepository = projectStorage.SceneRepository;
    }

    /// <summary>
    /// 将新场景写入项目数据库。
    /// </summary>
    /// <param name="scene">要写入的场景数据。</param>
    /// <returns>
    /// 写入成功返回 <see langword="true"/>；
    /// 如果 <c>uid</c> 已存在而未插入，则返回 <see langword="false"/>。
    /// </returns>
    public bool AddScene(SceneInfo scene)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        return _sceneRepository.Insert(connection, scene);
    }

    /// <summary>
    /// 将场景的修改写入项目数据库。
    /// </summary>
    /// <param name="scene">包含最新字段值的场景数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的场景。
    /// </exception>
    public void UpdateScene(SceneInfo scene)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        _sceneRepository.Update(connection, scene);
    }

    /// <summary>
    /// 从项目数据库中删除指定场景。
    /// </summary>
    /// <param name="scene">要删除的场景数据。</param>
    public void DeleteScene(SceneInfo scene)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);

        _sceneRepository.Delete(connection, scene.Uid);
    }
}
