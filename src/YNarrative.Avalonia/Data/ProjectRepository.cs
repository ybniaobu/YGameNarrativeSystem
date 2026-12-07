using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Globalization;
using Microsoft.Data.Sqlite;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供 <c>project</c> 表的 SQLite 数据库增删改查操作。
/// </summary>
public sealed class ProjectRepository
{
    /// <summary>
    /// 创建项目的单例记录，并向上下文加入对应的 <see cref="ProjectInfo"/>。
    /// </summary>
    /// <param name="connection">SQLite 连接对象。</param>
    /// <param name="projectContext">接收数据的项目上下文。</param>
    public void Create(SqliteConnection connection, TableData<ProjectInfo> projectContext)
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
                locale,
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
                $locale,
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
    
    /// <summary>
    /// 从 <c>project</c> 表读取单例记录，并向上下文加入对应的 <see cref="ProjectInfo"/>。
    /// </summary>
    /// <param name="connection">SQLite 连接对象。</param>
    /// <param name="projectContext">接收数据的项目上下文。</param>
    /// <exception cref="InvalidOperationException">
    /// 当项目数据库缺少 project 记录时抛出。
    /// </exception>
    /// <remarks>
    /// 调用前应保证 <paramref name="projectContext"/> 为空，该方法不会清空已有数据。
    /// </remarks>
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
                locale,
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
        
        List<string> locale = JsonSerializer.Deserialize<List<string>>(reader.GetString(4)) ?? [];
        projectInfo.SupportedLocales = locale
            .Select(LocaleExtensions.Parse)
            .ToList();
        
        projectInfo.OutputFormat = OutputFormatExtensions.Parse(reader.GetString(5));
        projectInfo.RuntimeLayout = RuntimeLayoutExtensions.Parse(reader.GetString(6));
        projectInfo.BinaryLayout = BinaryLayoutExtensions.Parse(reader.GetString(7));
        projectInfo.Description = reader.GetString(8);
        projectInfo.CreateTime = DateTimeOffset.Parse(reader.GetString(9),
            CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
    }
    
    /// <summary>
    /// 更新 <c>project</c> 表中单例记录，并同步更新 <paramref name="projectContext"/> 中的 <see cref="ProjectInfo"/>。
    /// </summary>
    /// <param name="connection">SQLite 连接对象。</param>
    /// <param name="projectContext">要更新的项目数据上下文。</param>
    /// <exception cref="InvalidOperationException">
    /// 当项目数据库缺少 project 记录时抛出。
    /// </exception>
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
                locale = $locale,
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
    
    /// <summary>
    /// 为指定的 <see cref="ProjectInfo"/> 添加通用参数到 <see cref="SqliteCommand"/>。
    /// </summary>
    /// <param name="command">要添加参数的 <see cref="SqliteCommand"/>。</param>
    /// <param name="projectInfo">包含要添加的参数值的 <see cref="ProjectInfo"/>。</param>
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
        
        string localeJson = JsonSerializer.Serialize(
            projectInfo.SupportedLocales
                .Select(locale => locale.ToStorageValue())
                .ToList());
        
        command.Parameters.AddWithValue("$locale", localeJson);
    }
}