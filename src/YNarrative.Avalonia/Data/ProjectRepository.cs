using System;
using System.Globalization;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

public sealed class ProjectRepository
{
    public void Initialize(SqliteConnection connection, TableData<ProjectInfo> projectContext)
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

        projectContext.Add(new ProjectInfo());
        ProjectInfo projectInfo = projectContext[0];
        AddCommonParameters(command, projectInfo);
        command.Parameters.AddWithValue("$createTime", projectInfo.CreateTime.ToString("O"));
        command.ExecuteNonQuery();
    }
    
    public void Load(SqliteConnection connection, TableData<ProjectInfo> projectContext)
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
            throw new InvalidOperationException("项目数据库缺少 project 记录。");
        }

        projectContext.Add(new ProjectInfo());
        ProjectInfo projectInfo = projectContext[0];
        projectInfo.Name = reader.GetString(0);
        projectInfo.Author = reader.GetString(1);
        projectInfo.Version = reader.GetString(2);
        projectInfo.DefaultLocale = LocaleExtensions.Parse(reader.GetString(3));
        projectInfo.OutputFormat = OutputFormatExtensions.Parse(reader.GetString(4));
        projectInfo.RuntimeLayout = RuntimeLayoutExtensions.Parse(reader.GetString(5));
        projectInfo.BinaryLayout = BinaryLayoutExtensions.Parse(reader.GetString(6));
        projectInfo.Description = reader.GetString(7);
        projectInfo.CreateTime = DateTimeOffset.Parse(reader.GetString(8),
            CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
    }
    
    public void Update(SqliteConnection connection, TableData<ProjectInfo> projectContext)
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

        ProjectInfo projectInfo = projectContext[0];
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
        command.Parameters.AddWithValue("$author", projectInfo.Author);
        command.Parameters.AddWithValue("$version", projectInfo.Version);
        command.Parameters.AddWithValue("$defaultLocale", projectInfo.DefaultLocale.ToStorageValue());
        command.Parameters.AddWithValue("$outputFormat", projectInfo.OutputFormat.ToStorageValue());
        command.Parameters.AddWithValue("$runtimeLayout", projectInfo.RuntimeLayout.ToStorageValue());
        command.Parameters.AddWithValue("$binaryLayout", projectInfo.BinaryLayout.ToStorageValue());
        command.Parameters.AddWithValue("$description", projectInfo.Description);
    }
}