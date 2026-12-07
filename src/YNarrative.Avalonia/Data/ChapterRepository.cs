using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供 <c>chapters</c> 表的 SQLite 数据库增删改查操作。
/// </summary>
public sealed class ChapterRepository
{
    /// <summary>
    /// 从 <c>chapters</c> 表读取全部章节，并按 <c>id</c> 排序。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="chapterContext">用于存储读取到的章节数据的上下文。</param>
    /// <remarks>
    /// 该方法会直接把查询结果加入 <paramref name="chapterContext"/>，但不会提前清空目标上下文。
    /// </remarks>
    public void Load(SqliteConnection connection, KeyedTableData<ChapterInfo> chapterContext)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                uid,
                id,
                title,
                description,
                note,
                status,
                updated_at
            FROM chapters
            ORDER BY id;
            """;

        using SqliteDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            chapterContext.Add(new ChapterInfo
            {
                Uid = reader.GetInt64(0),
                Id = reader.GetString(1),
                Title = reader.GetString(2),
                Description = reader.GetString(3),
                Note = reader.GetString(4),
                Status = StatusExtensions.Parse(reader.GetString(5)),
                UpdatedAt = DateTimeOffset.Parse(reader.GetString(6),
                    CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
            });
        }
    }
    
    /// <summary>
    /// 将指定章节插入到 <c>chapters</c> 表中。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="chapter">要插入的章节数据。</param>
    /// <returns>
    /// 如果 <c>Uid</c>、<c>Id</c> 已存在，又或者不满足其它约束条件，则返回 false。
    /// </returns>
    public bool Insert(SqliteConnection connection, ChapterInfo chapter)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO chapters (
                uid,
                id,
                title,
                title_locale,
                description,
                note,
                status,
                updated_at
            )
            VALUES (
                $uid,
                $id,
                $title,
                '{}',
                $description,
                $note,
                $status,
                $updatedAt
            )
            """;

        command.Parameters.AddWithValue("$uid", chapter.Uid);
        command.Parameters.AddWithValue("$id", chapter.Id);
        command.Parameters.AddWithValue("$title", chapter.Title);
        command.Parameters.AddWithValue("$description", chapter.Description);
        command.Parameters.AddWithValue("$note", chapter.Note);
        command.Parameters.AddWithValue("$status", chapter.Status.ToStorageValue());
        command.Parameters.AddWithValue("$updatedAt", chapter.UpdatedAt.ToString("O"));

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }
    
    /// <summary>
    /// 更新 <c>chapters</c> 表中指定 <c>uid</c> 的章节记录。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="chapter">要更新的章节数据。</param>
    /// <exception cref="InvalidOperationException">
    /// 数据库中不存在对应 <c>uid</c> 的章节记录。
    /// </exception>
    public void Update(SqliteConnection connection, ChapterInfo chapter)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE chapters
            SET id = $id,
                title = $title,
                description = $description,
                note = $note,
                status = $status,
                updated_at = $updatedAt
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", chapter.Uid);
        command.Parameters.AddWithValue("$id", chapter.Id);
        command.Parameters.AddWithValue("$title", chapter.Title);
        command.Parameters.AddWithValue("$description", chapter.Description);
        command.Parameters.AddWithValue("$note", chapter.Note);
        command.Parameters.AddWithValue("$status", chapter.Status.ToStorageValue());
        command.Parameters.AddWithValue("$updatedAt", chapter.UpdatedAt.ToString("O"));

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException($"章节不存在：{chapter.Uid}");
        }
    }
    
    /// <summary>
    /// 从 <c>chapters</c> 表中删除指定 <c>uid</c> 的章节记录。
    /// </summary>
    /// <param name="connection">SQLite 数据库连接。</param>
    /// <param name="uid">要删除的章节的 uid。</param>
    /// <remarks>
    /// 如果记录不存在，该方法不会抛出异常。
    /// </remarks>
    public void Delete(SqliteConnection connection, long uid)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            DELETE FROM chapters
            WHERE uid = $uid;
            """;

        command.Parameters.AddWithValue("$uid", uid);
        command.ExecuteNonQuery();
    }
}