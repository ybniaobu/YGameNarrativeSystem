namespace YNarrative.Avalonia.Models;

/// <summary>
/// 标记可以存入 <c>KeyedTableData&lt;T&gt;</c> 并具有业务键的表格领域数据实体。
/// </summary>
public interface IKeyedEntity : IEntity
{
    /// <summary>
    /// 实体的业务键。
    /// </summary>
    string Id { get; }
}