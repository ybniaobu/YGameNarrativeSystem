using System;

namespace YNarrative.Avalonia.Models.Utilities;

/// <summary>
/// uid 生成器。
/// </summary>
/// <remarks>
/// uid 用于数据库主键和实体关联，不是策划使用的业务 ID。
/// 当前实现使用 64 位随机数，理论上存在碰撞可能，调用方应处理数据库唯一约束冲突。
/// TODO：评估是否改为雪花算法等更强唯一性的生成方式。
/// </remarks>
public static class UidGenerator
{
    /// <summary>
    /// TODO：是否改为使用雪花算法生成唯一 ID？目前使用随机数生成，可能存在重复的风险。
    /// </summary>
    public static long CreateUid() => Random.Shared.NextInt64();
}