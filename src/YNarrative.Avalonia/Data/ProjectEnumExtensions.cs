using System;
using YNarrative.Avalonia.Models;

namespace YNarrative.Avalonia.Data;

public static class LocaleExtensions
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
    
    public static Locale Parse(string value)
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
}

public static class StatusExtensions
{
    public static string ToStorageValue(this Status value)
    {
        return value switch
        {
            Status.Draft => "draft",
            Status.Review => "review",
            Status.Pending => "pending",
            Status.Done => "done",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
    
    public static string ToDisplayName(this Status value)
    {
        return value switch
        {
            Status.Draft => "草稿",
            Status.Review => "校对",
            Status.Pending => "待定",
            Status.Done => "完成",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }
    
    public static Status Parse(string value)
    {
        return value switch
        {
            "draft" => Status.Draft,
            "review" => Status.Review,
            "pending" => Status.Pending,
            "done" => Status.Done,
            _ => throw new InvalidOperationException($"无效的章节状态：{value}")
        };
    }
}

public static class OutputFormatExtensions
{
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

    public static OutputFormat Parse(string value)
    {
        return value switch
        {
            "json" => OutputFormat.Json,
            "sqlite" => OutputFormat.Sqlite,
            "binary" => OutputFormat.Binary,
            _ => throw new InvalidOperationException($"无效的 output_format：{value}")
        };
    }
}

public static class RuntimeLayoutExtensions
{
    public static string ToStorageValue(this RuntimeLayout value)
    {
        return value switch
        {
            RuntimeLayout.Adjacency => "adjacency",
            RuntimeLayout.Csr => "csr",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static RuntimeLayout Parse(string value)
    {
        return value switch
        {
            "adjacency" => RuntimeLayout.Adjacency,
            "csr" => RuntimeLayout.Csr,
            _ => throw new InvalidOperationException($"无效的 runtime_layout：{value}")
        };
    }
}

public static class BinaryLayoutExtensions
{
    public static string ToStorageValue(this BinaryLayout value)
    {
        return value switch
        {
            BinaryLayout.EdgeSet => "edge_set",
            BinaryLayout.Csr => "csr",
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
    }

    public static BinaryLayout Parse(string value)
    {
        return value switch
        {
            "edge_set" => BinaryLayout.EdgeSet,
            "csr" => BinaryLayout.Csr,
            _ => throw new InvalidOperationException($"无效的 binary_layout：{value}")
        };
    }
}
