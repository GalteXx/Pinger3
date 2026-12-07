using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Pinger3.Storage.Migration;

internal sealed class SettingsSqliteMigration : IStorageMigration
{
    public int FromVersion => 1;
    public int ToVersion => 2;

    public async Task Migrate(SqliteConnection connection)
    {
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync();

        await CreateSettingsTableAsync(connection, transaction);
        await FixForeignKeysAsync(connection, transaction);
        await UpdateSqliteVersionAsync(connection, transaction);

        await transaction.CommitAsync();
    }

    private static async Task CreateSettingsTableAsync(SqliteConnection connection, SqliteTransaction transaction)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
                              CREATE TABLE IF NOT EXISTS setting (
                                key   TEXT PRIMARY KEY NOT NULL,
                                value TEXT NOT NULL
                              );
                              """;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task FixForeignKeysAsync(SqliteConnection connection, SqliteTransaction transaction)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
                              DELETE FROM active_endpoint
                              WHERE endpoint_id NOT IN (SELECT id FROM endpoint);

                              DELETE FROM popout_endpoint
                              WHERE endpoint_id NOT IN (SELECT id FROM endpoint);
                              """;
        await command.ExecuteNonQueryAsync();
    }

    private async Task UpdateSqliteVersionAsync(SqliteConnection connection, SqliteTransaction transaction)
    {
        await using var versionCommand = connection.CreateCommand();
        versionCommand.Transaction = transaction;
        versionCommand.CommandText = $"PRAGMA user_version = {ToVersion}";
        await versionCommand.ExecuteNonQueryAsync();
    }
}