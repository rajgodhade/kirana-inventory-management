using Microsoft.Data.Sqlite;

namespace Kirana.Infrastructure.Persistence.Financial;

/// <summary>Opening a private writer never grants financial authority.</summary>
internal static class PrivateSqliteWriter
{
    internal static SqliteConnection Open(string databasePath)
    {
        if (!Path.IsPathFullyQualified(databasePath))
            throw new ArgumentException("Posting requires an absolute database path.", nameof(databasePath));

        var options = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWrite,
            Pooling = false,
            Cache = SqliteCacheMode.Private,
            DefaultTimeout = 1
        };
        var connection = new SqliteConnection(options.ToString());
        try
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA trusted_schema=OFF; PRAGMA foreign_keys=ON; PRAGMA recursive_triggers=ON;";
            command.ExecuteNonQuery();
            Verify("trusted_schema", 0);
            Verify("foreign_keys", 1);
            Verify("recursive_triggers", 1);
            return connection;

            void Verify(string setting, long expected)
            {
                command.CommandText = $"PRAGMA {setting}";
                if (command.ExecuteScalar() is not long actual || actual != expected)
                    throw new InvalidOperationException($"Required SQLite setting unavailable: {setting}");
            }
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
