using System.Collections.Generic;

namespace YNarrative.Avalonia.Models;

public sealed class KeyedTableData<T> : TableData<T> where T : class, IKeyedEntity, new()
{
    private readonly Dictionary<string, T> _byId;
    private readonly Dictionary<long, T> _byUid;
    
    public new T this[int index] => base[index];
    public T? this[string id] => FindById(id);
    public T? this[long uid] => FindByUid(uid);
    
    public KeyedTableData() : base()
    {
        _byId = new Dictionary<string, T>();
        _byUid = new Dictionary<long, T>();
    }
    
    public KeyedTableData(int capacity) : base(capacity)
    {
        _byId = new Dictionary<string, T>(capacity);
        _byUid = new Dictionary<long, T>(capacity);
    }
    
    private T? FindById(string id)
    {
        return _byId.GetValueOrDefault(id);
    }

    private T? FindByUid(long uid)
    {
        return _byUid.GetValueOrDefault(uid);
    }
    
    /// <summary>
    /// 更新指定业务键，并在内部字典中进行相应的更新。uid 是稳定主键，不应该变化。
    /// </summary>
    /// <param name="item">要更新的实体</param>
    /// <param name="oldId">旧的业务 id</param>
    public void UpdateKey(T item, string oldId)
    {
        _byId.Remove(oldId);
        _byId[item.Id] = item;
    }
    
    public override void Add(T item)
    {
        if (_byId.TryAdd(item.Id, item) && _byUid.TryAdd(item.Uid, item))
        {
            base.Add(item);
        }
    }

    public override bool Remove(T item)
    {
        if (_byId.Remove(item.Id) && _byUid.Remove(item.Uid))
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
        _byUid.Clear();
    }
}