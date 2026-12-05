using System.Collections.Generic;

namespace YNarrative.Avalonia.Models;

public sealed class KeyedTableData<T> : TableData<T> where T : class, IKeyedEntity, new()
{
    private readonly Dictionary<string, T> _byId;
    public T? this[string id] => FindById(id);
    
    public KeyedTableData() : base()
    {
        _byId = new Dictionary<string, T>();
    }
    
    public KeyedTableData(int capacity) : base(capacity)
    {
        _byId = new Dictionary<string, T>(capacity);
    }
    
    public T? FindById(string id)
    {
        return _byId.GetValueOrDefault(id);
    }
    
    /// <summary>
    /// 更新指定键，并在内部字典中进行相应的更新。
    /// </summary>
    /// <param name="item"></param>
    /// <param name="oldId"></param>
    public void UpdateKey(T item, string oldId)
    {
        _byId.Remove(oldId);
        _byId[item.Id] = item;
    }
    
    public override void Add(T item)
    {
        if (_byId.TryAdd(item.Id, item))
        {
            base.Add(item);
        }
    }

    public override bool Remove(T item)
    {
        if (_byId.Remove(item.Id))
        {
            base.Remove(item);
            return true;
        }
        return false;
    }

    public override void Clear()
    {
        base.Clear();
        _byId.Clear();
    }
}