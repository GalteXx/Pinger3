using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Pinger3.Services;

public interface IEntityCache<TEntity> where TEntity : IKeyedEntity
{
    bool Contains(string key);
    bool TryGet(string key, [MaybeNullWhen(false)] out TEntity entity);
    TEntity? GetOrDefault(string key);
    IEnumerable<TEntity> GetAll();
    IEnumerable<string> GetAllKeys();
    void Upsert(TEntity entity);
    void Remove(string key);
}
