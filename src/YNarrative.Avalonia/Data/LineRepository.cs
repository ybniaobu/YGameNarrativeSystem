using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供 <c>lines</c> 表的 SQLite 数据库访问操作。
/// </summary>
public sealed class LineRepository
{
    /// <summary>
    /// 从 <c>lines</c> 表读取全部台词。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="lineContext">接收台词数据的目标集合。</param>
    /// <remarks>
    /// 该方法会直接把查询结果加入 <paramref name="lineContext"/>，
    /// 不会清空目标集合。
    /// </remarks>
    public void Load(
        SqliteConnection connection,
        KeyedTableData<LineInfo> lineContext)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                uid,
                id,
                chapter_uid,
                scene_uid,
                display_type,
                flow_type,
                character_uid,
                default_text,
                once,
                visible_if,
                enabled_if,
                note,
                color,
                pos_x,
                pos_y,
                status
            FROM lines
            ORDER BY chapter_uid, scene_uid, id;
            """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            lineContext.Add(new LineInfo
            {
                Uid = reader.GetInt64(0),
                Id = reader.GetString(1),
                ChapterUid = reader.GetInt64(2),
                SceneUid = reader.GetInt64(3),
                DisplayType = LineDisplayTypeExtensions.Parse(reader.GetString(4)),
                FlowType = LineFlowTypeExtensions.Parse(reader.GetString(5)),
                CharacterUid = reader.IsDBNull(6) ? null : reader.GetInt64(6),
                DefaultText = reader.GetString(7),
                Once = reader.GetInt64(8) != 0,
                VisibleIf = reader.GetString(9),
                EnabledIf = reader.GetString(10),
                Note = reader.GetString(11),
                Color = reader.GetString(12),
                PosX = reader.GetDouble(13),
                PosY = reader.GetDouble(14),
                Status = StatusExtensions.Parse(reader.GetString(15))
            });
        }
    }

    /// <summary>
    /// 向 <c>lines</c> 表插入一条台词。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="line">要插入的台词数据。</param>
    /// <returns>
    /// 插入成功返回 <see langword="true"/>；
    /// 如果 <c>uid</c> 已存在而被忽略，则返回 <see langword="false"/>。
    /// </returns>
    public bool Insert(SqliteConnection connection, LineInfo line)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO lines (
                uid,
                id,
                chapter_uid,
                scene_uid,
                display_type,
                flow_type,
                character_uid,
                default_text,
                once,
                visible_if,
                enabled_if,
                note,
                color,
                pos_x,
                pos_y,
                status
            )
            VALUES (
                $uid,
                $id,
                $chapterUid,
                $sceneUid,
                $displayType,
                $flowType,
                $characterUid,
                $defaultText,
                $once,
                $visibleIf,
                $enabledIf,
                $note,
                $color,
                $posX,
                $posY,
                $status
            )
            ON CONFLICT(uid) DO NOTHING;
            """;

        AddParameters(command, line);

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }

    /// <summary>
    /// 根据 <c>uid</c> 更新一条台词。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="line">包含最新字段值的台词数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的台词。
    /// </exception>
    public void Update(SqliteConnection connection, LineInfo line)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE lines
            SET id = $id,
                chapter_uid = $chapterUid,
                scene_uid = $sceneUid,
                display_type = $displayType,
                flow_type = $flowType,
                character_uid = $characterUid,
                default_text = $defaultText,
                once = $once,
                visible_if = $visibleIf,
                enabled_if = $enabledIf,
                note = $note,
                color = $color,
                pos_x = $posX,
                pos_y = $posY,
                status = $status
            WHERE uid = $uid;
            """;

        AddParameters(command, line);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"台词不存在：{line.Uid}");
        }
    }

    /// <summary>
    /// 根据 <c>uid</c> 删除一条台词。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="uid">要删除台词的运行时唯一标识。</param>
    public void Delete(SqliteConnection connection, long uid)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM lines
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", uid);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// 为台词写入命令添加公共参数。
    /// </summary>
    private static void AddParameters(SqliteCommand command, LineInfo line)
    {
        command.Parameters.AddWithValue("$uid", line.Uid);
        command.Parameters.AddWithValue("$id", line.Id);
        command.Parameters.AddWithValue("$chapterUid", line.ChapterUid);
        command.Parameters.AddWithValue("$sceneUid", line.SceneUid);
        command.Parameters.AddWithValue("$displayType", line.DisplayType.ToStorageValue());
        command.Parameters.AddWithValue("$flowType", line.FlowType.ToStorageValue());
        command.Parameters.AddWithValue(
            "$characterUid",
            (object?) line.CharacterUid ?? DBNull.Value);
        command.Parameters.AddWithValue("$defaultText", line.DefaultText);
        command.Parameters.AddWithValue("$once", line.Once ? 1 : 0);
        command.Parameters.AddWithValue("$visibleIf", line.VisibleIf);
        command.Parameters.AddWithValue("$enabledIf", line.EnabledIf);
        command.Parameters.AddWithValue("$note", line.Note);
        command.Parameters.AddWithValue("$color", line.Color);
        command.Parameters.AddWithValue("$posX", line.PosX);
        command.Parameters.AddWithValue("$posY", line.PosY);
        command.Parameters.AddWithValue("$status", line.Status.ToStorageValue());
    }
}
