using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供 <c>line_links</c> 表的 SQLite 数据库访问操作。
/// </summary>
public sealed class LineLinkRepository
{
    /// <summary>
    /// 从 <c>line_links</c> 表读取全部台词连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="lineLinkContext">接收台词连线的目标集合。</param>
    /// <remarks>
    /// 该方法会直接把查询结果加入 <paramref name="lineLinkContext"/>，
    /// 不会清空目标集合。
    /// </remarks>
    public void Load(
        SqliteConnection connection,
        TableData<LineLinkInfo> lineLinkContext)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                uid,
                chapter_uid,
                scene_uid,
                from_line,
                to_line,
                seq,
                label,
                note,
                style
            FROM line_links
            ORDER BY chapter_uid, scene_uid, from_line, seq;
            """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            lineLinkContext.Add(new LineLinkInfo
            {
                Uid = reader.GetInt64(0),
                ChapterUid = reader.GetInt64(1),
                SceneUid = reader.GetInt64(2),
                FromLine = reader.GetInt64(3),
                ToLine = reader.GetInt64(4),
                Seq = reader.GetInt32(5),
                Label = reader.GetString(6),
                Note = reader.GetString(7),
                Style = LinkStyleExtensions.Parse(reader.GetString(8))
            });
        }
    }

    /// <summary>
    /// 向 <c>line_links</c> 表插入一条台词连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="lineLink">要插入的台词连线。</param>
    /// <returns>
    /// 插入成功返回 <see langword="true"/>；
    /// 如果 <c>uid</c> 已存在而被忽略，则返回 <see langword="false"/>。
    /// </returns>
    public bool Insert(
        SqliteConnection connection,
        LineLinkInfo lineLink)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO line_links (
                uid,
                chapter_uid,
                scene_uid,
                from_line,
                to_line,
                seq,
                label,
                note,
                style
            )
            VALUES (
                $uid,
                $chapterUid,
                $sceneUid,
                $fromLine,
                $toLine,
                $seq,
                $label,
                $note,
                $style
            )
            ON CONFLICT(uid) DO NOTHING;
            """;

        AddParameters(command, lineLink);

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }

    /// <summary>
    /// 根据 <c>uid</c> 更新一条台词连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="lineLink">包含最新字段值的台词连线。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的台词连线。
    /// </exception>
    public void Update(
        SqliteConnection connection,
        LineLinkInfo lineLink)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE line_links
            SET chapter_uid = $chapterUid,
                scene_uid = $sceneUid,
                from_line = $fromLine,
                to_line = $toLine,
                seq = $seq,
                label = $label,
                note = $note,
                style = $style
            WHERE uid = $uid;
            """;

        AddParameters(command, lineLink);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"台词连线不存在：{lineLink.Uid}");
        }
    }

    /// <summary>
    /// 根据 <c>uid</c> 删除一条台词连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="uid">要删除台词连线的运行时唯一标识。</param>
    public void Delete(SqliteConnection connection, long uid)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM line_links
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", uid);
        command.ExecuteNonQuery();
    }

    private static void AddParameters(
        SqliteCommand command,
        LineLinkInfo lineLink)
    {
        command.Parameters.AddWithValue("$uid", lineLink.Uid);
        command.Parameters.AddWithValue("$chapterUid", lineLink.ChapterUid);
        command.Parameters.AddWithValue("$sceneUid", lineLink.SceneUid);
        command.Parameters.AddWithValue("$fromLine", lineLink.FromLine);
        command.Parameters.AddWithValue("$toLine", lineLink.ToLine);
        command.Parameters.AddWithValue("$seq", lineLink.Seq);
        command.Parameters.AddWithValue("$label", lineLink.Label);
        command.Parameters.AddWithValue("$note", lineLink.Note);
        command.Parameters.AddWithValue("$style", lineLink.Style.ToStorageValue());
    }
}
