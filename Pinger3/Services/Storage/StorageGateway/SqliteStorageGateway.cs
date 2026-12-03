using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Pinger3.Models;

namespace Pinger3.Services;

public class SqliteStorageGateway(SqliteConnectionFactory connectionFactory) : IStorageGateway, IActiveEndpointsStorage,
    IPopoutEndpointsStorage, ISettingsStorageGateway
{
    async IAsyncEnumerable<SettingDto> ISettingsStorageGateway.GetAllSettingsAsync(
        [EnumeratorCancellation] CancellationToken ct)
    {
        var settings = QueryAsync(
            "SELECT key, value FROM setting",
            reader => new SettingDto(reader.GetString(0), reader.GetString(1)),
            ct);

        await foreach (var dto in settings)
            yield return dto;
    }

    async Task ISettingsStorageGateway.UpsertSettingAsync(SettingDto dto, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            """
            INSERT INTO setting (key, value) VALUES (@key, @value)
            ON CONFLICT(key) DO UPDATE SET value = excluded.value
            """,
            ct,
            new SqliteParameter("@key", dto.Key),
            new SqliteParameter("@value", dto.Value));
    }

    async Task IActiveEndpointsStorage.SaveEndpointAsync(string id, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            "INSERT INTO active_endpoint (endpoint_id) VALUES (@endpoint_id)",
            ct,
            new SqliteParameter("@endpoint_id", id));
    }

    async Task IActiveEndpointsStorage.RemoveEndpointAsync(string id, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            "DELETE FROM active_endpoint WHERE endpoint_id = @endpoint_id",
            ct,
            new SqliteParameter("@endpoint_id", id));
    }

    async IAsyncEnumerable<string> IActiveEndpointsStorage.GetEndpointsAsync(
        [EnumeratorCancellation] CancellationToken ct)
    {
        var ids = QueryAsync("SELECT * FROM active_endpoint",
            reader => reader.GetString(0), ct);
        await foreach (var id in ids)
            yield return id;
    }

    async Task IPopoutEndpointsStorage.SaveEndpointAsync(string id, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            "INSERT INTO popout_endpoint (endpoint_id) VALUES (@endpoint_id)",
            ct,
            new SqliteParameter("@endpoint_id", id));
    }

    async Task IPopoutEndpointsStorage.RemoveEndpointAsync(string Id, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            "DELETE FROM popout_endpoint WHERE endpoint_id = @endpoint_id",
            ct,
            new SqliteParameter("@endpoint_id", Id));
    }

    async IAsyncEnumerable<string> IPopoutEndpointsStorage.GetAllEndpointsAsync(
        [EnumeratorCancellation] CancellationToken ct)
    {
        var ids = QueryAsync("SELECT * FROM popout_endpoint",
            reader => reader.GetString(0), ct);
        await foreach (var id in ids)
            yield return id;
    }

    async IAsyncEnumerable<EndpointDto> IStorageGateway.GetAllEndpointsAsync(
        [EnumeratorCancellation] CancellationToken ct)
    {
        var endpoints = QueryAsync("SELECT * FROM endpoint", CreateDto, ct);
        await foreach (var dto in endpoints)
            yield return dto;
    }

    async Task IStorageGateway.DeleteEndpointAsync(string id, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            "DELETE FROM endpoint WHERE id = @id",
            ct,
            new SqliteParameter("@id", id));
    }

    async Task<EndpointDto?> IStorageGateway.GetEndpointAsync(string id, CancellationToken ct)
    {
        var endpoints = QueryAsync(
            "SELECT id, name, address, delay FROM endpoint WHERE id = @id",
            CreateDto, ct, new SqliteParameter("@id", id));

        await foreach (var dto in endpoints)
            return dto;

        return null;
    }

    async Task<EndpointDto> IStorageGateway.CreateNewEndpointAsync(CancellationToken ct)
    {
        var rowStream = QueryAsync(
            "INSERT INTO endpoint (name, address, delay) VALUES ('New Endpoint', 'localhost', '00:00:15') RETURNING *",
            CreateDto, ct);
        await foreach (var row in rowStream)
            return row;
        throw new InvalidOperationException("Creation of new Endpoint returned no result");
    }

    async Task IStorageGateway.EditEndpointAsync(EndpointDto dto, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            "UPDATE endpoint SET name = @name, address = @address, delay = @delay WHERE id = @id",
            ct,
            new SqliteParameter("@id", dto.Id),
            new SqliteParameter("@name", dto.Name),
            new SqliteParameter("@address", dto.Address),
            new SqliteParameter("@delay", dto.RequestDelay));
    }

    async Task IStorageGateway.AddEndpointAsync(EndpointDto dto, CancellationToken ct)
    {
        await ExecuteNonQueryCommandAsync(
            "INSERT INTO endpoint (name, address, delay) VALUES (@name, @address, @delay)",
            ct,
            new SqliteParameter("@id", dto.Id),
            new SqliteParameter("@name", dto.Name),
            new SqliteParameter("@address", dto.Name),
            new SqliteParameter("@delay", dto.RequestDelay));
    }

    private async Task<T> ExecuteAsync<T>(string commandText, Func<SqliteCommand, Task<T>> execute,
        params SqliteParameter[] parameters)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = commandText;

        if (parameters.Length > 0)
            command.Parameters.AddRange(parameters);

        return await execute(command);
    }

    private async IAsyncEnumerable<T> QueryAsync<T>(string commandText, Func<SqliteDataReader, T> map,
        [EnumeratorCancellation] CancellationToken ct, params SqliteParameter[] parameters)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = commandText;
        if (parameters.Length > 0)
            command.Parameters.AddRange(parameters);

        await using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
            yield return map(reader);
    }

    private static EndpointDto CreateDto(SqliteDataReader reader)
    {
        return new EndpointDto(
            reader.GetString(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3));
    }

    private Task<int> ExecuteNonQueryCommandAsync(string commandText, CancellationToken ct,
        params SqliteParameter[] parameters)
    {
        return ExecuteAsync(commandText, cmd => cmd.ExecuteNonQueryAsync(ct), parameters);
    }
}