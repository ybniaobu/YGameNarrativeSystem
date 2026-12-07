using System;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供 <c>scene_links</c> 表的 SQLite 数据库访问操作。
/// </summary>
/// <remarks>
/// 场景连线是编辑器规划数据，不参与运行时和烘焙。
/// </remarks>
public sealed class SceneLinkRepository
{
    /// <summary>
    /// 从 <c>scene_links</c> 表读取全部场景连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="sceneLinkContext">接收场景连线的目标集合。</param>
    /// <remarks>
    /// 该方法会直接把查询结果加入 <paramref name="sceneLinkContext"/>，
    /// 不会清空目标集合。
    /// </remarks>
    public void Load(
        SqliteConnection connection,
        TableData<SceneLinkInfo> sceneLinkContext)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                uid,
                chapter_uid,
                from_scene,
                to_scene,
                label,
                description,
                color,
                style
            FROM scene_links
            ORDER BY chapter_uid, uid;
            """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            sceneLinkContext.Add(new SceneLinkInfo
            {
                Uid = reader.GetInt64(0),
                ChapterUid = reader.GetInt64(1),
                FromScene = reader.GetInt64(2),
                ToScene = reader.GetInt64(3),
                Label = reader.GetString(4),
                Description = reader.GetString(5),
                Color = reader.GetString(6),
                Style = LinkStyleExtensions.Parse(reader.GetString(7))
            });
        }
    }

    /// <summary>
    /// 向 <c>scene_links</c> 表插入一条场景连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="sceneLink">要插入的场景连线。</param>
    /// <returns>
    /// 插入成功返回 <see langword="true"/>；
    /// 如果 <c>uid</c> 已存在而被忽略，则返回 <see langword="false"/>。
    /// </returns>
    public bool Insert(
        SqliteConnection connection,
        SceneLinkInfo sceneLink)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO scene_links (
                uid,
                chapter_uid,
                from_scene,
                to_scene,
                label,
                description,
                color,
                style
            )
            VALUES (
                $uid,
                $chapterUid,
                $fromScene,
                $toScene,
                $label,
                $description,
                $color,
                $style
            )
            ON CONFLICT(uid) DO NOTHING;
            """;

        AddParameters(command, sceneLink);

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }

    /// <summary>
    /// 根据 <c>uid</c> 更新一条场景连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="sceneLink">包含最新字段值的场景连线。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的场景连线。
    /// </exception>
    public void Update(
        SqliteConnection connection,
        SceneLinkInfo sceneLink)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE scene_links
            SET chapter_uid = $chapterUid,
                from_scene = $fromScene,
                to_scene = $toScene,
                label = $label,
                description = $description,
                color = $color,
                style = $style
            WHERE uid = $uid;
            """;

        AddParameters(command, sceneLink);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"场景连线不存在：{sceneLink.Uid}");
        }
    }

    /// <summary>
    /// 根据 <c>uid</c> 删除一条场景连线。
    /// </summary>
    /// <param name="connection">已打开的 SQLite 连接。</param>
    /// <param name="uid">要删除场景连线的运行时唯一标识。</param>
    public void Delete(SqliteConnection connection, long uid)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM scene_links
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", uid);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// 为场景连线写入命令添加公共参数。
    /// </summary>
    /// <param name="command">目标 SQLite 命令。</param>
    /// <param name="sceneLink">提供字段值的场景连线。</param>
    private static void AddParameters(
        SqliteCommand command,
        SceneLinkInfo sceneLink)
    {
        command.Parameters.AddWithValue("$uid", sceneLink.Uid);
        command.Parameters.AddWithValue("$chapterUid", sceneLink.ChapterUid);
        command.Parameters.AddWithValue("$fromScene", sceneLink.FromScene);
        command.Parameters.AddWithValue("$toScene", sceneLink.ToScene);
        command.Parameters.AddWithValue("$label", sceneLink.Label);
        command.Parameters.AddWithValue("$description", sceneLink.Description);
        command.Parameters.AddWithValue("$color", sceneLink.Color);
        command.Parameters.AddWithValue("$style", sceneLink.Style.ToStorageValue());
    }
}
