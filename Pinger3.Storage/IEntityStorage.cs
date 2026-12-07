using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Storage;

namespace Pinger3.Storage;

internal interface IEntityStorage<TEntity> where TEntity : IKeyedEntity
{
    IAsyncEnumerable<TEntity> GetAllAsync(CancellationToken ct);
    Task UpsertAsync(TEntity entity, CancellationToken ct);
    Task DeleteAsync(string key, CancellationToken ct);
}

internal interface ICreatableEntityStorage<TEntity, in TDraft> where TEntity : IKeyedEntity
{
    Task<TEntity> CreateAsync(TDraft draft, CancellationToken ct);
}