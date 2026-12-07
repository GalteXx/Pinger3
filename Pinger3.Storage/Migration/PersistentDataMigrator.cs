using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Pinger3.Storage.Sqlite;

namespace Pinger3.Storage.Migration;

internal sealed class PersistentDataMigrator(SqliteConnectionFactory connectionFactory) : IStorageMigrator
{
    private readonly IEnumerable<IStorageMigration> _configMigrations =
    [
        new InitialSqliteMigration(),
        new SettingsSqliteMigration()
    ];

    public async Task MigrateAsync(CancellationToken ct = default)
    {
        while (true)
        {
            ct.ThrowIfCancellationRequested();
            await using var connection = connectionFactory.Create();
            await connection.OpenAsync(ct);
            var version = await GetVersionAsync(connection, ct);
            var migration = _configMigrations.FirstOrDefault(m => m.FromVersion == version);
            if (migration == null)
                break;

            await migration.Migrate(connection);
        }
    }

    private static async Task<int> GetVersionAsync(SqliteConnection connection, CancellationToken ct)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA user_version;";

        return Convert.ToInt32(await command.ExecuteScalarAsync(ct));
    }
}