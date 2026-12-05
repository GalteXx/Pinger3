using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.Sqlite;
using Pinger3.Services.Settings;

namespace Pinger3.Services.Storage.Sqlite;

internal sealed class SettingSqliteDescriptor(SettingsRegistry registry)
    : ISqliteEntityDescriptor<SettingEntry>
{
    public string SelectAllSql => "SELECT key, value FROM setting";

    public string UpsertSql =>
        """
        INSERT INTO setting (key, value) VALUES (@key, @value)
        ON CONFLICT(key) DO UPDATE SET value = excluded.value
        """;

    public string DeleteByKeySql => "DELETE FROM setting WHERE key = @key";

    public bool TryMap(SqliteDataReader reader, [MaybeNullWhen(false)] out SettingEntry entity)
    {
        var key = reader.GetString(0);
        if (!registry.TryGetDefinition(key, out var definition))
        {
            entity = null;
            return false;
        }

        entity = definition.CreateEntry(reader.GetString(1));
        return true;
    }

    public void BindUpsertParameters(SqliteCommand command, SettingEntry entity)
    {
        command.Parameters.AddWithValue("@key", entity.Key);
        command.Parameters.AddWithValue("@value", entity.SerializeValue());
    }

    public void BindKeyParameter(SqliteCommand command, string key)
    {
        command.Parameters.AddWithValue("@key", key);
    }
}