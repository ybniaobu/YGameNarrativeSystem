using System;

namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示控制台输出的一条记录。
/// </summary>
/// <param name="Time">记录的时间戳。</param>
/// <param name="Level">日志级别。TODO: 使用枚举类型代替字符串。</param>
/// <param name="Message">日志消息。</param>
public sealed record ConsoleEntry(DateTimeOffset Time, string Level, string Message);