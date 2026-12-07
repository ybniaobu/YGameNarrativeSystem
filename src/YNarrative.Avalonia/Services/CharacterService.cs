using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Data;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

/// <summary>
/// 负责将角色数据写入项目数据库。
/// </summary>
/// <remarks>
/// 负责通过 <see cref="ProjectDbFactory"/> 获取当前项目数据库连接，并调用 <see cref="CharacterRepository"/> 写入角色表。
/// 该服务只处理角色的持久化操作，不负责维护 <see cref="ProjectSession.CharacterContext"/> 中的内存数据。
/// </remarks>
public sealed class CharacterService
{
    private readonly ProjectDbFactory _dbFactory;
    private readonly CharacterRepository _characterRepository;
    
    public CharacterService(ProjectStorage projectStorage)
    {
        _dbFactory = projectStorage.DbFactory;
        _characterRepository = projectStorage.CharacterRepository;
    }

    /// <summary>
    /// 将新角色写入项目数据库。
    /// </summary>
    /// <param name="character">要写入的角色数据。</param>
    /// <returns>
    /// 如果 <c>Uid</c>、<c>Id</c> 已存在，又或者不满足其它约束条件，则返回 false。
    /// </returns>
    public bool AddCharacter(CharacterInfo character)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        return _characterRepository.Insert(connection, character);
    }

    /// <summary>
    /// 将角色的修改写入项目数据库。
    /// </summary>
    /// <param name="character">要更新的角色数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的角色。
    /// </exception>
    public void UpdateCharacter(CharacterInfo character)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _characterRepository.Update(connection, character);
    }

    /// <summary>
    /// 从项目数据库中删除指定角色。
    /// </summary>
    /// <param name="character">要删除的角色数据。</param>
    public void DeleteCharacter(CharacterInfo character)
    {
        using SqliteConnection connection = _dbFactory.OpenConnection(SqliteOpenMode.ReadWrite);
        _characterRepository.Delete(connection, character.Uid);
    }
}
