using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供 <c>characters</c> 表的 SQLite 数据库增删改查操作。
/// </summary>
public sealed class CharacterRepository
{
    /// <summary>
    /// 从 <c>characters</c> 表读取全部角色，并按 <c>id</c> 排序。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="characterContext">用于存储读取到的角色数据的上下文。</param>
    /// <remarks>
    /// 该方法会直接把查询结果加入 <paramref name="characterContext"/>，但不会提前清空目标上下文。
    /// </remarks>
    public void Load(SqliteConnection connection, KeyedTableData<CharacterInfo> characterContext)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                uid,
                id,
                name,
                color,
                type,
                description,
                note
            FROM characters
            ORDER BY id;
            """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            characterContext.Add(new CharacterInfo
            {
                Uid = reader.GetInt64(0),
                Id = reader.GetString(1),
                Name = reader.GetString(2),
                Color = reader.GetString(3),
                Type = CharacterTypeExtensions.Parse(reader.GetString(4)),
                Description = reader.GetString(5),
                Note = reader.GetString(6)
            });
        }
    }

    /// <summary>
    /// 将指定角色插入到 <c>characters</c> 表中。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="character">要插入的角色数据。</param>
    /// <returns>
    /// 如果 <c>Uid</c>、<c>Id</c> 已存在，又或者不满足其它约束条件，则返回 false。
    /// </returns>
    public bool Insert(SqliteConnection connection, CharacterInfo character)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO characters (
                uid,
                id,
                name,
                color,
                type,
                description,
                note
            )
            VALUES (
                $uid,
                $id,
                $name,
                $color,
                $type,
                $description,
                $note
            )
            """;

        command.Parameters.AddWithValue("$uid", character.Uid);
        command.Parameters.AddWithValue("$id", character.Id);
        command.Parameters.AddWithValue("$name", character.Name);
        command.Parameters.AddWithValue("$color", character.Color);
        command.Parameters.AddWithValue("$type", character.Type.ToStorageValue());
        command.Parameters.AddWithValue("$description", character.Description);
        command.Parameters.AddWithValue("$note", character.Note);

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }

    /// <summary>
    /// 更新 <c>characters</c> 表中指定 <c>uid</c> 的角色记录。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="character">要更新的角色数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的角色记录。
    /// </exception>
    public void Update(SqliteConnection connection, CharacterInfo character)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE characters
            SET id = $id,
                name = $name,
                color = $color,
                type = $type,
                description = $description,
                note = $note
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", character.Uid);
        command.Parameters.AddWithValue("$id", character.Id);
        command.Parameters.AddWithValue("$name", character.Name);
        command.Parameters.AddWithValue("$color", character.Color);
        command.Parameters.AddWithValue("$type", character.Type.ToStorageValue());
        command.Parameters.AddWithValue("$description", character.Description);
        command.Parameters.AddWithValue("$note", character.Note);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"角色不存在：{character.Uid}");
        }
    }

    /// <summary>
    /// 从 <c>characters</c> 表中删除指定 <c>uid</c> 的角色记录。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="uid">要删除的角色的 uid。</param>
    /// <remarks>
    /// 如果记录不存在，该方法不会抛出异常。
    /// </remarks>
    public void Delete(SqliteConnection connection, long uid)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM characters
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", uid);
        command.ExecuteNonQuery();
    }
}
