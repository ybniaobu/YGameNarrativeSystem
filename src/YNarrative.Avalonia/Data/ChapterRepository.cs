using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

public sealed class ChapterRepository
{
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
}