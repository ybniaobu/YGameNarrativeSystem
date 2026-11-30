using System;

namespace YNarrative.Avalonia.Models;

public sealed record ConsoleEntry(DateTimeOffset Time, string Level, string Message);