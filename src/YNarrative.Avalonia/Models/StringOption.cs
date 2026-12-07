namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表示一个以业务键标识的字符串选项。
/// </summary>
/// <param name="Id">业务键 ID；<see langword="null"/> 表示“全部”。</param>
/// <param name="DisplayName">界面显示名称。</param>
public sealed record StringOption(string? Id, string DisplayName);
