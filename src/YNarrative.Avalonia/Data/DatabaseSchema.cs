using Microsoft.Data.Sqlite;

namespace YNarrative.Avalonia.Data;

public static class DatabaseSchema
{
    public static void Initialize(SqliteConnection connection)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            PRAGMA journal_mode = WAL;
            PRAGMA foreign_keys = ON;

            CREATE TABLE IF NOT EXISTS project (
                id              INTEGER PRIMARY KEY CHECK (id = 1),
                name            TEXT NOT NULL,
                author          TEXT,
                version         TEXT NOT NULL,
                default_locale  TEXT NOT NULL,
                output_format   TEXT NOT NULL,
                runtime_layout  TEXT NOT NULL,
                binary_layout   TEXT NOT NULL,
                description     TEXT,
                create_time     TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS chapters (
                uid           INTEGER PRIMARY KEY,
                id            TEXT NOT NULL UNIQUE,
                title         TEXT NOT NULL,
                title_locale  TEXT NOT NULL DEFAULT '{}',
                description   TEXT,
                note          TEXT,
                status        TEXT NOT NULL DEFAULT 'draft',
                updated_at    TEXT NOT NULL
            );

            PRAGMA user_version = 2;
            """;

        command.ExecuteNonQuery();
    }
}