using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Services;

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