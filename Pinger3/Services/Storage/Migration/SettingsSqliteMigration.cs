using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace Pinger3.Services.Migration;

public class SettingsSqliteMigration : IStorageMigration
{
    public int FromVersion => 1;
    public int ToVersion => 2;

    public async Task Migrate(SqliteConnection connection)
    {
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync();

        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
                              CREATE TABLE IF NOT EXISTS setting (
                                key   TEXT PRIMARY KEY NOT NULL,
                                value TEXT NOT NULL
                              );
                              """;
        await command.ExecuteNonQueryAsync();

        await using var versionCommand = connection.CreateCommand();
        versionCommand.Transaction = transaction;
        versionCommand.CommandText = $"PRAGMA user_version = {ToVersion}";
        await versionCommand.ExecuteNonQueryAsync();

        await transaction.CommitAsync();
    }
}
