using System;

namespace YNarrative.Avalonia.Data;

public static class UidGenerator
{
    public static long CreateUid() => Random.Shared.NextInt64();
}