using System;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Services;

public sealed class ProjectService
{
    private const string DatabaseFileName = "narrative_editor.sqlite";
    
    public ProjectInfo CreateProject(string folderPath, string? projectName = null)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
        {
            throw new ArgumentException("项目目录不能为空。", nameof(folderPath));
        }

        string fullFolderPath = Path.GetFullPath(folderPath);
        string databasePath = Path.Combine(fullFolderPath, DatabaseFileName);

        if (File.Exists(databasePath))
        {
            throw new InvalidOperationException($"项目已存在：{databasePath}");
        }

        string name = projectName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "未命名项目";
        }
        
        DateTimeOffset createTime = DateTimeOffset.UtcNow;

        using SqliteConnection connection = OpenConnection(
            databasePath,
            SqliteOpenMode.ReadWriteCreate);

        ExecuteNonQuery(connection, "PRAGMA journal_mode = WAL;");
        ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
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

            INSERT INTO project (
                id,
                name,
                author,
                version,
                default_locale,
                output_format,
                runtime_layout,
                binary_layout,
                description,
                create_time
            )
            VALUES (
                1,
                $name,
                NULL,
                $version,
                $defaultLocale,
                $outputFormat,
                $runtimeLayout,
                $binaryLayout,
                NULL,
                $createTime
            );

            PRAGMA user_version = 1;
            """;
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$version", "0.1.0");
        command.Parameters.AddWithValue("$defaultLocale", ToStorageValue(Locale.ZhCn));
        command.Parameters.AddWithValue("$outputFormat", ToStorageValue(OutputFormat.Json));
        command.Parameters.AddWithValue("$runtimeLayout", ToStorageValue(RuntimeLayout.Adjacency));
        command.Parameters.AddWithValue("$binaryLayout", ToStorageValue(BinaryLayout.EdgeSet));
        command.Parameters.AddWithValue("$createTime", createTime.ToString("O"));
        command.ExecuteNonQuery();

        return new ProjectInfo
        {
            Name = name,
            Author = null,
            Version = "0.1.0",
            DefaultLocale = Locale.ZhCn,
            OutputFormat = OutputFormat.Json,
            RuntimeLayout = RuntimeLayout.Adjacency,
            BinaryLayout = BinaryLayout.EdgeSet,
            Description = null,
            CreateTime = createTime,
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
        string databasePath = Path.Combine(fullFolderPath, DatabaseFileName);

        if (!File.Exists(databasePath))
        {
            throw new FileNotFoundException("找不到 editor.sqlite。", databasePath);
        }

        using SqliteConnection connection = OpenConnection(
            databasePath,
            SqliteOpenMode.ReadWrite);

        ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT
                name,
                author,
                version,
                default_locale,
                output_format,
                runtime_layout,
                binary_layout,
                description,
                create_time
            FROM project
            WHERE id = 1;
            """;
        
        using SqliteDataReader reader = command.ExecuteReader();
        
        if (!reader.Read())
        {
            throw new InvalidOperationException("项目数据库缺少 project 记录。");
        }

        string name = reader.GetString(0);
        string? author = reader.IsDBNull(1) ? null : reader.GetString(1);
        string version = reader.GetString(2);
        Locale defaultLocale = ParseLocale(reader.GetString(3));
        OutputFormat outputFormat = ParseOutputFormat(reader.GetString(4));
        RuntimeLayout runtimeLayout = ParseRuntimeLayout(reader.GetString(5));
        BinaryLayout binaryLayout = ParseBinaryLayout(reader.GetString(6));
        string? description = reader.IsDBNull(7) ? null : reader.GetString(7);
        string createTimeText = reader.GetString(8);
        
        DateTimeOffset createTime = DateTimeOffset.Parse(
            createTimeText,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind);

        return new ProjectInfo
        {
            Name = name,
            Author = author,
            Version = version,
            DefaultLocale = defaultLocale,
            OutputFormat = outputFormat,
            RuntimeLayout = runtimeLayout,
            BinaryLayout = binaryLayout,
            Description = description,
            CreateTime = createTime,
            FolderPath = fullFolderPath,
            DatabasePath = databasePath
        };
    }
    
    public void SaveProject(ProjectInfo project)
    {
        if (string.IsNullOrWhiteSpace(project.DatabasePath))
        {
            throw new ArgumentException("项目数据库路径不能为空。", nameof(project));
        }

        using SqliteConnection connection = OpenConnection(
            project.DatabasePath,
            SqliteOpenMode.ReadWrite);

        ExecuteNonQuery(connection, "PRAGMA foreign_keys = ON;");

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
            UPDATE project
            SET name = $name,
                author = $author,
                version = $version,
                default_locale = $defaultLocale,
                output_format = $outputFormat,
                runtime_layout = $runtimeLayout,
                binary_layout = $binaryLayout,
                description = $description
                
            WHERE id = 1;
            """;
        command.Parameters.AddWithValue("$name", project.Name);
        command.Parameters.AddWithValue("$version", project.Version);
        command.Parameters.AddWithValue("$description", project.Description ?? (object) DBNull.Value);
        command.Parameters.AddWithValue("$author", project.Author ?? (object) DBNull.Value);
        command.Parameters.AddWithValue("$defaultLocale", ToStorageValue(project.DefaultLocale));
        command.Parameters.AddWithValue("$outputFormat", ToStorageValue(project.OutputFormat));
        command.Parameters.AddWithValue("$runtimeLayout", ToStorageValue(project.RuntimeLayout));
        command.Parameters.AddWithValue("$binaryLayout", ToStorageValue(project.BinaryLayout));

        int affectedRows = command.ExecuteNonQuery();

        if (affectedRows == 0)
        {
            throw new InvalidOperationException("项目数据库缺少 project 记录。");
        }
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
    
    private static string ToStorageValue(Locale value)
    {
        return value switch
        {
            Locale.ZhCn => "zh_cn",
            Locale.ZhTw => "zh_tw",
            Locale.EnUs => "en_us",
            Locale.JaJp => "ja_jp",
            Locale.KoKr => "ko_kr",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    private static string ToStorageValue(OutputFormat value)
    {
        return value switch
        {
            OutputFormat.Json => "json",
            OutputFormat.Sqlite => "sqlite",
            OutputFormat.Binary => "binary",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    private static string ToStorageValue(RuntimeLayout value)
    {
        return value switch
        {
            RuntimeLayout.Adjacency => "adjacency",
            RuntimeLayout.Csr => "csr",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    private static string ToStorageValue(BinaryLayout value)
    {
        return value switch
        {
            BinaryLayout.EdgeSet => "edge_set",
            BinaryLayout.Csr => "csr",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
    
    private static Locale ParseLocale(string value)
    {
        return value switch
        {
            "zh_cn" => Locale.ZhCn,
            "zh_tw" => Locale.ZhTw,
            "en_us" => Locale.EnUs,
            "ja_jp" => Locale.JaJp,
            "ko_kr" => Locale.KoKr,
            _ => throw new InvalidOperationException(
                $"无效的 default_locale：{value}")
        };
    }

    private static OutputFormat ParseOutputFormat(string value)
    {
        return value switch
        {
            "json" => OutputFormat.Json,
            "sqlite" => OutputFormat.Sqlite,
            "binary" => OutputFormat.Binary,
            _ => throw new InvalidOperationException(
                $"无效的 output_format：{value}")
        };
    }

    private static RuntimeLayout ParseRuntimeLayout(string value)
    {
        return value switch
        {
            "adjacency" => RuntimeLayout.Adjacency,
            "csr" => RuntimeLayout.Csr,
            _ => throw new InvalidOperationException(
                $"无效的 runtime_layout：{value}")
        };
    }

    private static BinaryLayout ParseBinaryLayout(string value)
    {
        return value switch
        {
            "edge_set" => BinaryLayout.EdgeSet,
            "csr" => BinaryLayout.Csr,
            _ => throw new InvalidOperationException(
                $"无效的 binary_layout：{value}")
        };
    }
}