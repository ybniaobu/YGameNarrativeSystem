using System;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

/// <summary>
/// 提供将项目相关枚举类型与其在数据库中存储的字符串值之间进行转换的扩展方法。
/// </summary>
public static class ProjectEnumExtensions
{
    public static string ToStorageValue(this Locale value)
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
    
    public static string ToDisplayName(this Locale value)
    {
        return value switch
        {
            Locale.ZhCn => "简体中文",
            Locale.ZhTw => "繁体中文",
            Locale.EnUs => "English",
            Locale.JaJp => "日本語",
            Locale.KoKr => "한국어",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
    
    public static string ToStorageValue(this OutputFormat value)
    {
        return value switch
        {
            OutputFormat.Json => "json",
            OutputFormat.Sqlite => "sqlite",
            OutputFormat.Binary => "binary",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
    
    public static string ToStorageValue(this RuntimeLayout value)
    {
        return value switch
        {
            RuntimeLayout.Adjacency => "adjacency",
            RuntimeLayout.Csr => "csr",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static string ToStorageValue(this BinaryLayout value)
    {
        return value switch
        {
            BinaryLayout.EdgeSet => "edge_set",
            BinaryLayout.Csr => "csr",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static Locale ParseLocale(string value)
    {
        return value switch
        {
            "zh_cn" => Locale.ZhCn,
            "zh_tw" => Locale.ZhTw,
            "en_us" => Locale.EnUs,
            "ja_jp" => Locale.JaJp,
            "ko_kr" => Locale.KoKr,
            _ => throw new InvalidOperationException($"无效的 default_locale：{value}")
        };
    }

    public static OutputFormat ParseOutputFormat(string value)
    {
        return value switch
        {
            "json" => OutputFormat.Json,
            "sqlite" => OutputFormat.Sqlite,
            "binary" => OutputFormat.Binary,
            _ => throw new InvalidOperationException($"无效的 output_format：{value}")
        };
    }

    public static RuntimeLayout ParseRuntimeLayout(string value)
    {
        return value switch
        {
            "adjacency" => RuntimeLayout.Adjacency,
            "csr" => RuntimeLayout.Csr,
            _ => throw new InvalidOperationException($"无效的 runtime_layout：{value}")
        };
    }

    public static BinaryLayout ParseBinaryLayout(string value)
    {
        return value switch
        {
            "edge_set" => BinaryLayout.EdgeSet,
            "csr" => BinaryLayout.Csr,
            _ => throw new InvalidOperationException($"无效的 binary_layout：{value}")
        };
    }
}