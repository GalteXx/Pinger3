using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.Data.Sqlite;
using Pinger3.Models;

namespace Pinger3.Services.Storage.Sqlite;

internal sealed class EndpointSqliteDescriptor : ISqliteCreatableDescriptor<EndpointModel, NewEndpoint>
{
    private static readonly TimeSpan FallbackDelay = TimeSpan.FromSeconds(1);

    public string SelectAllSql => "SELECT id, name, address, delay FROM endpoint";

    public string UpsertSql =>
        """
        INSERT INTO endpoint (id, name, address, delay) VALUES (@id, @name, @address, @delay)
        ON CONFLICT(id) DO UPDATE SET name = excluded.name, address = excluded.address, delay = excluded.delay
        """;

    public string DeleteByKeySql => "DELETE FROM endpoint WHERE id = @id";

    public string InsertReturningSql =>
        "INSERT INTO endpoint (name, address, delay) VALUES (@name, @address, @delay) RETURNING id, name, address, delay";

    public bool TryMap(SqliteDataReader reader, [MaybeNullWhen(false)] out EndpointModel entity)
    {
        var id = reader.GetString(0);
        var name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
        var address = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
        var delay = ParseDelay(reader.IsDBNull(3) ? null : reader.GetString(3));

        entity = new EndpointModel(id, name, address, delay);
        return true;
    }

    public void BindUpsertParameters(SqliteCommand command, EndpointModel entity)
    {
        command.Parameters.AddWithValue("@id", entity.Id);
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@address", entity.Address);
        command.Parameters.AddWithValue("@delay", FormatDelay(entity.DelayBetweenRequests));
    }

    public void BindInsertParameters(SqliteCommand command, NewEndpoint draft)
    {
        command.Parameters.AddWithValue("@name", draft.Name);
        command.Parameters.AddWithValue("@address", draft.Address);
        command.Parameters.AddWithValue("@delay", FormatDelay(draft.DelayBetweenRequests));
    }

    public void BindKeyParameter(SqliteCommand command, string key)
    {
        command.Parameters.AddWithValue("@id", key);
    }

    private static string FormatDelay(TimeSpan delay)
    {
        return delay.ToString("c", CultureInfo.InvariantCulture);
    }

    private static TimeSpan ParseDelay(string? rawDelay)
    {
        if (rawDelay is not null &&
            (TimeSpan.TryParseExact(rawDelay, "c", CultureInfo.InvariantCulture, out var parsed) ||
             TimeSpan.TryParse(rawDelay, CultureInfo.InvariantCulture, out parsed)))
            return parsed;

        return FallbackDelay;
    }
}