using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Pinger3.Core.Storage;

namespace Pinger3.Storage.Cache;

internal sealed class InMemoryEntityCache<TEntity> : IEntityCache<TEntity>
    where TEntity : IKeyedEntity
{
    private readonly ConcurrentDictionary<string, TEntity> _entries = new(StringComparer.Ordinal);

    public bool Contains(string key)
    {
        return _entries.ContainsKey(key);
    }

    public bool TryGet(string key, [MaybeNullWhen(false)] out TEntity entity)
    {
        return _entries.TryGetValue(key, out entity);
    }

    public TEntity? GetOrDefault(string key)
    {
        return _entries.GetValueOrDefault(key);
    }

    public IEnumerable<TEntity> GetAll()
    {
        return _entries.Values;
    }

    public IEnumerable<string> GetAllKeys()
    {
        return _entries.Keys;
    }

    public void Upsert(TEntity entity)
    {
        _entries.AddOrUpdate(entity.Key, entity, (_, _) => entity);
    }

    public void Remove(string key)
    {
        _entries.TryRemove(key, out _);
    }
}