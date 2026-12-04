using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Pinger3.Services;

public interface IEntityStorage<TEntity> where TEntity : IKeyedEntity
{
    IAsyncEnumerable<TEntity> GetAllAsync(CancellationToken ct);
    Task UpsertAsync(TEntity entity, CancellationToken ct);
    Task DeleteAsync(string key, CancellationToken ct);
}

public interface ICreatableEntityStorage<TEntity, in TDraft> where TEntity : IKeyedEntity
{
    Task<TEntity> CreateAsync(TDraft draft, CancellationToken ct);
}
