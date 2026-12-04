using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Pinger3.Services.Storage.Sqlite;

internal delegate bool SqliteRowMapper<T>(SqliteDataReader reader, [MaybeNullWhen(false)] out T value);

internal sealed class SqliteExecutor(SqliteConnectionFactory connectionFactory)
{
    public async IAsyncEnumerable<T> QueryAsync<T>(
        string commandText,
        SqliteRowMapper<T> tryMap,
        Action<SqliteCommand>? bindParameters,
        [EnumeratorCancellation] CancellationToken ct)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync(ct);

        await using var command = connection.CreateCommand();
        command.CommandText = commandText;
        bindParameters?.Invoke(command);

        await using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
            if (tryMap(reader, out var value))
                yield return value;
    }

    public async Task<int> ExecuteNonQueryAsync(
        string commandText,
        Action<SqliteCommand>? bindParameters,
        CancellationToken ct)
    {
        await using var connection = connectionFactory.Create();
        await connection.OpenAsync(ct);

        await using var command = connection.CreateCommand();
        command.CommandText = commandText;
        bindParameters?.Invoke(command);

        return await command.ExecuteNonQueryAsync(ct);
    }
}