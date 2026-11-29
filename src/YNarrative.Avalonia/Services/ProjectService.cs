using System;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public class ProjectService
{
    private const string EditorFolderName = "YNarrativeEditor";
    private const string DatabaseFileName = "narrative_editor.sqlite";
    
    public ProjectInfo CreateProject(string folderPath, string? projectName = null)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
        {
            throw new ArgumentException("项目目录不能为空。", nameof(folderPath));
        }

        string fullFolderPath = Path.GetFullPath(folderPath);
        string editorFolderPath = Path.Combine(fullFolderPath, EditorFolderName);
        string databasePath = Path.Combine(editorFolderPath, DatabaseFileName);

        if (File.Exists(databasePath))
        {
            throw new InvalidOperationException($"项目已存在：{databasePath}");
        }

        Directory.CreateDirectory(editorFolderPath);

        string name = string.IsNullOrWhiteSpace(projectName)
            ? Path.GetFileName(Path.TrimEndingDirectorySeparator(fullFolderPath))
            : projectName;

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "未命名项目";
        }

        using SqliteConnection connection = OpenConnection(
            databasePath,
            SqliteOpenMode.ReadWriteCreate);

        ExecuteNonQuery(connection, "PRAGMA journal_mode = WAL;");
        ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS project (
                id          INTEGER PRIMARY KEY CHECK (id = 1),
                name        TEXT NOT NULL,
                created_at  TEXT NOT NULL
            );

            INSERT INTO project (id, name, created_at)
            VALUES (1, $name, $createdAt);

            PRAGMA user_version = 1;
            """;
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow.ToString("O"));
        command.ExecuteNonQuery();

        return new ProjectInfo
        {
            Name = name,
            FolderPath = fullFolderPath,
            DatabasePath = databasePath
        };
    }

    public ProjectInfo OpenProject(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
        {
            throw new ArgumentException("项目目录不能为空。", nameof(folderPath));
        }

        string fullFolderPath = Path.GetFullPath(folderPath);
        string databasePath = Path.Combine(
            fullFolderPath,
            EditorFolderName,
            DatabaseFileName);

        if (!File.Exists(databasePath))
        {
            throw new FileNotFoundException("找不到 editor.sqlite。", databasePath);
        }

        using SqliteConnection connection = OpenConnection(
            databasePath,
            SqliteOpenMode.ReadWrite);

        ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM project WHERE id = 1;";

        string? name = command.ExecuteScalar() as string;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("项目数据库缺少 project 记录。");
        }

        return new ProjectInfo
        {
            Name = name,
            FolderPath = fullFolderPath,
            DatabasePath = databasePath
        };
    }

    private static SqliteConnection OpenConnection(string databasePath, SqliteOpenMode mode)
    {
        SqliteConnectionStringBuilder builder = new()
        {
            DataSource = databasePath,
            Mode = mode
        };

        SqliteConnection connection = new(builder.ToString());
        connection.Open();
        return connection;
    }

    private static void ExecuteNonQuery(SqliteConnection connection, string sql)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}