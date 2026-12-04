using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.Sqlite;

namespace Pinger3.Services.Storage.Sqlite;

internal sealed class EndpointMembershipSqliteDescriptor<TMembership>(string tableName)
    : ISqliteEntityDescriptor<TMembership>
    where TMembership : IEndpointMembership<TMembership>
{
    public string SelectAllSql { get; } = $"SELECT endpoint_id FROM {tableName}";
    public string UpsertSql { get; } = $"INSERT OR IGNORE INTO {tableName} (endpoint_id) VALUES (@endpoint_id)";
    public string DeleteByKeySql { get; } = $"DELETE FROM {tableName} WHERE endpoint_id = @endpoint_id";

    public bool TryMap(SqliteDataReader reader, [MaybeNullWhen(false)] out TMembership entity)
    {
        entity = TMembership.Create(reader.GetString(0));
        return true;
    }

    public void BindUpsertParameters(SqliteCommand command, TMembership entity)
    {
        command.Parameters.AddWithValue("@endpoint_id", entity.Key);
    }

    public void BindKeyParameter(SqliteCommand command, string key)
    {
        command.Parameters.AddWithValue("@endpoint_id", key);
    }
}