using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Pinger3.Core.Storage;

namespace Pinger3.Storage.Sqlite;

internal sealed class SqliteEntityStorage<TEntity>(
    SqliteExecutor executor,
    ISqliteEntityDescriptor<TEntity> descriptor) : IEntityStorage<TEntity>
    where TEntity : IKeyedEntity
{
    public IAsyncEnumerable<TEntity> GetAllAsync(CancellationToken ct)
    {
        return executor.QueryAsync<TEntity>(descriptor.SelectAllSql, descriptor.TryMap, null, ct);
    }

    public Task UpsertAsync(TEntity entity, CancellationToken ct)
    {
        return executor.ExecuteNonQueryAsync(
            descriptor.UpsertSql,
            command => descriptor.BindUpsertParameters(command, entity),
            ct);
    }

    public Task DeleteAsync(string key, CancellationToken ct)
    {
        return executor.ExecuteNonQueryAsync(
            descriptor.DeleteByKeySql,
            command => descriptor.BindKeyParameter(command, key),
            ct);
    }
}

internal sealed class SqliteCreatableEntityStorage<TEntity, TDraft>(
    SqliteExecutor executor,
    ISqliteCreatableDescriptor<TEntity, TDraft> descriptor) : ICreatableEntityStorage<TEntity, TDraft>
    where TEntity : IKeyedEntity
{
    public async Task<TEntity> CreateAsync(TDraft draft, CancellationToken ct)
    {
        var results = executor.QueryAsync<TEntity>(
            descriptor.InsertReturningSql,
            descriptor.TryMap,
            command => descriptor.BindInsertParameters(command, draft),
            ct);

        await foreach (var entity in results)
            return entity;

        throw new InvalidOperationException($"Creation of {typeof(TEntity).Name} returned no result.");
    }
}