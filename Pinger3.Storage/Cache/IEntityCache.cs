using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Pinger3.Core.Storage;

namespace Pinger3.Storage.Cache;

internal interface IEntityCache<TEntity> where TEntity : IKeyedEntity
{
    bool Contains(string key);
    bool TryGet(string key, [MaybeNullWhen(false)] out TEntity entity);
    TEntity? GetOrDefault(string key);
    IEnumerable<TEntity> GetAll();
    IEnumerable<string> GetAllKeys();
    void Upsert(TEntity entity);
    void Remove(string key);
}