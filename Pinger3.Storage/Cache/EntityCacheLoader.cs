using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Storage;

namespace Pinger3.Storage.Cache;

internal sealed class EntityCacheLoader<TEntity>(
    IEntityStorage<TEntity> storage,
    IEntityCache<TEntity> cache) : IEntityCacheLoader
    where TEntity : IKeyedEntity
{
    public async Task LoadAsync(CancellationToken ct)
    {
        await foreach (var entity in storage.GetAllAsync(ct))
            cache.Upsert(entity);
    }
}