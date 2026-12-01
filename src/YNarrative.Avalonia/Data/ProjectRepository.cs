using System;
using System.Globalization;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

public sealed class ProjectRepository
{
    public void Insert(SqliteConnection connection, ProjectInfo projectInfo)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            """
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
                $author,
                $version,
                $defaultLocale,
                $outputFormat,
                $runtimeLayout,
                $binaryLayout,
                $description,
                $createTime
            );
            """;

        AddCommonParameters(command, projectInfo);
        command.Parameters.AddWithValue("$createTime", projectInfo.CreateTime.ToString("O"));
        command.ExecuteNonQuery();
    }
    
    public ProjectInfo? Load(SqliteConnection connection)
    {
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
            return null;
        }

        string name = reader.GetString(0);
        string? author = reader.IsDBNull(1) ? null : reader.GetString(1);
        string version = reader.GetString(2);
        Locale defaultLocale =  ProjectEnumExtensions.ParseLocale(reader.GetString(3));
        OutputFormat outputFormat =  ProjectEnumExtensions.ParseOutputFormat(reader.GetString(4));
        RuntimeLayout runtimeLayout =  ProjectEnumExtensions.ParseRuntimeLayout(reader.GetString(5));
        BinaryLayout binaryLayout =  ProjectEnumExtensions.ParseBinaryLayout(reader.GetString(6));
        string? description = reader.IsDBNull(7) ? null : reader.GetString(7);

        DateTimeOffset createTime = DateTimeOffset.Parse(reader.GetString(8),
            CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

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
        };
    }
    
    public void Update(SqliteConnection connection, ProjectInfo projectInfo)
    {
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

        AddCommonParameters(command, projectInfo);

        int affectedRows = command.ExecuteNonQuery();
        if (affectedRows == 0)
        {
            throw new InvalidOperationException("项目数据库缺少 project 记录。");
        }
    }
    
    private static void AddCommonParameters(SqliteCommand command, ProjectInfo projectInfo)
    {
        command.Parameters.AddWithValue("$name", projectInfo.Name);
        command.Parameters.AddWithValue("$author", (object?) projectInfo.Author ?? DBNull.Value);
        command.Parameters.AddWithValue("$version", projectInfo.Version);
        command.Parameters.AddWithValue("$defaultLocale", projectInfo.DefaultLocale.ToStorageValue());
        command.Parameters.AddWithValue("$outputFormat", projectInfo.OutputFormat.ToStorageValue());
        command.Parameters.AddWithValue("$runtimeLayout", projectInfo.RuntimeLayout.ToStorageValue());
        command.Parameters.AddWithValue("$binaryLayout", projectInfo.BinaryLayout.ToStorageValue());
        command.Parameters.AddWithValue("$description", (object?) projectInfo.Description ?? DBNull.Value);
    }
}