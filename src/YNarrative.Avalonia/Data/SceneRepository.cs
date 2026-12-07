using System;
using System.Globalization;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供 <c>scenes</c> 表的 SQLite 数据库访问操作。
/// </summary>
/// <remarks>
/// 该类型只负责执行 SQL 和映射查询结果，
/// 不维护内存上下文，也不处理界面状态。
/// </remarks>
public sealed class SceneRepository
{
    /// <summary>
    /// 从 <c>scenes</c> 表读取全部场景，并按章节和场景 ID 排序。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="sceneContext">接收场景数据的目标集合。</param>
    /// <remarks>
    /// 该方法会直接把查询结果加入 <paramref name="sceneContext"/>，
    /// 不会清空目标集合。
    /// </remarks>
    public void Load(SqliteConnection connection, KeyedTableData<SceneInfo> sceneContext)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                uid,
                chapter_uid,
                id,
                entry_line,
                title,
                type,
                description,
                note,
                color,
                pos_x,
                pos_y,
                status
            FROM scenes
            ORDER BY chapter_uid, id;
            """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            sceneContext.Add(new SceneInfo
            {
                Uid = reader.GetInt64(0),
                ChapterUid = reader.GetInt64(1),
                Id = reader.GetString(2),
                EntryLine = reader.IsDBNull(3) ? null : reader.GetInt64(3),
                Title = reader.GetString(4),
                Type = SceneTypeExtensions.Parse(reader.GetString(5)),
                Description = reader.GetString(6),
                Note = reader.GetString(7),
                Color = reader.GetString(8),
                PosX = reader.GetFloat(9),
                PosY = reader.GetFloat(10),
                Status = StatusExtensions.Parse(reader.GetString(11))
            });
        }
    }

    /// <summary>
    /// 向 <c>scenes</c> 表插入一条场景记录。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="scene">要插入的场景数据。</param>
    /// <returns>
    /// 插入成功返回 <see langword="true"/>；
    /// 如果 <c>uid</c> 已存在而被忽略，则返回 <see langword="false"/>。
    /// </returns>
    public bool Insert(SqliteConnection connection, SceneInfo scene)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO scenes (
                uid,
                chapter_uid,
                id,
                entry_line,
                title,
                type,
                description,
                note,
                color,
                pos_x,
                pos_y,
                status
            )
            VALUES (
                $uid,
                $chapterUid,
                $id,
                $entryLine,
                $title,
                $type,
                $description,
                $note,
                $color,
                $posX,
                $posY,
                $status
            )
            """;

        AddParameters(command, scene);

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }

    /// <summary>
    /// 根据 <c>uid</c> 更新一条场景记录。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="scene">包含最新字段值的场景数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的场景记录。
    /// </exception>
    public void Update(SqliteConnection connection, SceneInfo scene)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE scenes
            SET chapter_uid = $chapterUid,
                id = $id,
                entry_line = $entryLine,
                title = $title,
                type = $type,
                description = $description,
                note = $note,
                color = $color,
                pos_x = $posX,
                pos_y = $posY,
                status = $status
            WHERE uid = $uid;
            """;

        AddParameters(command, scene);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"场景不存在：{scene.Uid}");
        }
    }

    /// <summary>
    /// 根据 <c>uid</c> 删除一条场景记录。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="uid">要删除场景的运行时唯一标识。</param>
    /// <remarks>
    /// 如果记录不存在，该方法不会抛出异常。
    /// </remarks>
    public void Delete(SqliteConnection connection, long uid)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM scenes
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", uid);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// 为场景写入命令添加公共参数。
    /// </summary>
    /// <param name="command">目标 SQLite 命令。</param>
    /// <param name="scene">提供字段值的场景数据。</param>
    private static void AddParameters(SqliteCommand command, SceneInfo scene)
    {
        command.Parameters.AddWithValue("$uid", scene.Uid);
        command.Parameters.AddWithValue("$chapterUid", scene.ChapterUid);
        command.Parameters.AddWithValue("$id", scene.Id);
        command.Parameters.AddWithValue(
            "$entryLine",
            (object?) scene.EntryLine ?? DBNull.Value);
        command.Parameters.AddWithValue("$title", scene.Title);
        command.Parameters.AddWithValue("$type", scene.Type.ToStorageValue());
        command.Parameters.AddWithValue("$description", scene.Description);
        command.Parameters.AddWithValue("$note", scene.Note);
        command.Parameters.AddWithValue("$color", scene.Color);
        command.Parameters.AddWithValue("$posX", scene.PosX);
        command.Parameters.AddWithValue("$posY", scene.PosY);
        command.Parameters.AddWithValue("$status", scene.Status.ToStorageValue());
    }
}
