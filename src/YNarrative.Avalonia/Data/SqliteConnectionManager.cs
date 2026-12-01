using System;
using Microsoft.Data.Sqlite;

namespace YNarrative.Avalonia.Data;

public sealed class SqliteConnectionManager
{
    public SqliteConnection Open(string databasePath, SqliteOpenMode mode)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("数据库路径不能为空。", nameof(databasePath));
        }

        SqliteConnectionStringBuilder builder = new()
        {
            DataSource = databasePath,
            Mode = mode
        };

        SqliteConnection connection = new(builder.ToString());
        connection.Open();
        return connection;
    }
}