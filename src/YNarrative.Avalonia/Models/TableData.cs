using System;
using System.Collections.Generic;

namespace YNarrative.Avalonia.Models;

public class TableData<T> where T : class, IEntity
{
    private readonly List<T> _items = new List<T>();
    
    public IReadOnlyList<T> Items => _items;
    public int Count => _items.Count;
    
    public virtual void Add(T item)
    {
        _items.Add(item);
    }

    public virtual bool Remove(T item)
    {
        return _items.Remove(item);
    }

    public virtual void Clear()
    {
        _items.Clear();
    }
}