using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.Sqlite;
using Pinger3.Core.Storage;

namespace Pinger3.Storage.Sqlite;

internal interface ISqliteEntityDescriptor<TEntity> where TEntity : IKeyedEntity
{
    string SelectAllSql { get; }
    string UpsertSql { get; }
    string DeleteByKeySql { get; }

    bool TryMap(SqliteDataReader reader, [MaybeNullWhen(false)] out TEntity entity);
    void BindUpsertParameters(SqliteCommand command, TEntity entity);
    void BindKeyParameter(SqliteCommand command, string key);
}

internal interface ISqliteCreatableDescriptor<TEntity, in TDraft> : ISqliteEntityDescriptor<TEntity>
    where TEntity : IKeyedEntity
{
    string InsertReturningSql { get; }
    void BindInsertParameters(SqliteCommand command, TDraft draft);
}