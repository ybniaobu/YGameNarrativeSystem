using System;

namespace YNarrative.Avalonia.Models;

public sealed record EnumOption<T>(T Value, string DisplayName) where T : struct, Enum;