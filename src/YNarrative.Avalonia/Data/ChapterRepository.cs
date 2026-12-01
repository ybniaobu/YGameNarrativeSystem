using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

public sealed class ChapterRepository
{
    public IReadOnlyList<ChapterInfo> GetAll(SqliteConnection connection)
    {
        List<ChapterInfo> chapters = new();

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
            chapters.Add(new ChapterInfo
            {
                Uid = reader.GetInt64(0),
                Id = reader.GetString(1),
                Title = reader.GetString(2),
                Description = reader.IsDBNull(3) ? null : reader.GetString(3),
                Note = reader.IsDBNull(4) ? null : reader.GetString(4),
                Status = reader.GetString(5),
                UpdatedAt = DateTimeOffset.Parse(reader.GetString(6),
                    CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)
            });
        }

        return chapters;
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
            ON CONFLICT(uid) DO NOTHING;
            """;

        command.Parameters.AddWithValue("$uid", chapter.Uid);
        command.Parameters.AddWithValue("$id", chapter.Id);
        command.Parameters.AddWithValue("$title", chapter.Title);
        command.Parameters.AddWithValue("$description", (object?) chapter.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("$note", (object?) chapter.Note ?? DBNull.Value);
        command.Parameters.AddWithValue("$status", chapter.Status);
        command.Parameters.AddWithValue("$updatedAt", chapter.UpdatedAt.ToString("O"));

        int affectedRows = command.ExecuteNonQuery();
        return affectedRows > 0;
    }
}