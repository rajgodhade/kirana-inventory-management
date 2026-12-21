using Kirana.Infrastructure.Persistence.Financial;
using Kirana.Tests.TestSupport;
using Microsoft.Data.Sqlite;

namespace Kirana.Tests.Persistence;

public sealed class PrivateSqliteWriterTests
{
    [Fact]
    public void Open_UsesIndependentPrivateHandlesWithRequiredSettings()
    {
        using var fixture = new SqliteFileDbContextFixture();
        using var first = PrivateSqliteWriter.Open(fixture.Paths.DatabaseFilePath);
        using var second = PrivateSqliteWriter.Open(fixture.Paths.DatabaseFilePath);
        Assert.NotSame(first.Handle, second.Handle);
        var options = new SqliteConnectionStringBuilder(first.ConnectionString);
        Assert.False(options.Pooling);
        Assert.Equal(SqliteCacheMode.Private, options.Cache);
        Assert.Equal(SqliteOpenMode.ReadWrite, options.Mode);
        using var command = first.CreateCommand();
        foreach (var (name, value) in new[] { ("trusted_schema", 0L), ("foreign_keys", 1L), ("recursive_triggers", 1L) })
        {
            command.CommandText = $"PRAGMA {name}";
            Assert.Equal(value, command.ExecuteScalar());
        }
        var original = first.Handle!;
        first.Close();
        Assert.True(original.IsClosed);
    }

    [Fact]
    public void Open_DoesNotCreateAMissingStoreOrAcceptRelativePaths()
    {
        using var fixture = new SqliteFileDbContextFixture();
        var missing = Path.Combine(fixture.Paths.DataDirectory, "missing.db");
        Assert.Throws<SqliteException>(() => PrivateSqliteWriter.Open(missing));
        Assert.False(File.Exists(missing));
        Assert.Throws<ArgumentException>(() => PrivateSqliteWriter.Open("relative.db"));
    }
}
