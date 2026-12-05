using System;
using System.Collections.Generic;

namespace YNarrative.Avalonia.Models;

/// <summary>
/// 表格数据类，提供对数据的增删改查操作，并支持事件通知机制。
/// </summary>
/// <typeparam name="T">表格数据的类型，必须实现 IEntity 接口。</typeparam>
/// <remarks>
/// TODO: 未来增加池化机制，减少内存分配和垃圾回收的开销
/// </remarks>
public class TableData<T> where T : class, IEntity, new()
{
    private readonly List<T> _items;
    public IReadOnlyList<T> Items => _items;
    public int Count => _items.Count;
    public T this[int index] => _items[index];
    
    public TableData()
    {
        _items = new List<T>();
    }
    
    public TableData(int capacity)
    {
        _items = new List<T>(capacity);
    }
    
    // ================================================================================
    // 方法
    // ================================================================================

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