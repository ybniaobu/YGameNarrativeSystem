using System.Collections.Generic;

namespace YNarrative.Avalonia.Models;

public sealed class KeyedTableData<T> : TableData<T> where T : class, IKeyedEntity
{
    private readonly Dictionary<string, T> _byId = new();
    
    public override void Add(T item)
    {
        if (_byId.ContainsKey(item.Id))
        {
            return;
        }

        base.Add(item);
        _byId.Add(item.Id, item);
    }

    public override bool Remove(T item)
    {
        if (!base.Remove(item))
        {
            return false;
        }

        _byId.Remove(item.Id);
        return true;
    }

    public T? FindById(string id)
    {
        return _byId.GetValueOrDefault(id);
    }

    public override void Clear()
    {
        base.Clear();
        _byId.Clear();
    }
}