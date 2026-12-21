using Kirana.Infrastructure.Persistence.Financial;
using Kirana.Tests.TestSupport;
using Microsoft.Data.Sqlite;

namespace Kirana.Tests.Persistence;

public sealed class RepaymentGuardTests
{
    internal static void Install(SqliteFileDbContextFixture fixture)
    {
        using var connection = PrivateSqliteWriter.Open(fixture.Paths.DatabaseFilePath);
        using var command = connection.CreateCommand();
        foreach (var sql in RepaymentGuards.Definitions())
        {
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }

    [Fact]
    public void MissingOrReplacedGuard_DisablesPosting()
    {
        using var fixture = new SqliteFileDbContextFixture();
        Install(fixture);
        using var connection = PrivateSqliteWriter.Open(fixture.Paths.DatabaseFilePath);
        using var tx = connection.BeginTransaction();
        RepaymentGuards.Verify(connection, tx);
        using var command = connection.CreateCommand();
        command.Transaction = tx;
        command.CommandText = "DROP TRIGGER financial_debt; CREATE TRIGGER financial_debt BEFORE UPDATE ON CustomerCredits BEGIN SELECT 1; END";
        command.ExecuteNonQuery();
        Assert.Throws<InvalidOperationException>(() => RepaymentGuards.Verify(connection, tx));
    }

    [Fact]
    public void IndependentConnectionWithoutPredicate_CannotWriteOrReplaceCounter()
    {
        using var fixture = new SqliteFileDbContextFixture();
        Install(fixture);
        using var connection = PrivateSqliteWriter.Open(fixture.Paths.DatabaseFilePath);
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT OR REPLACE INTO SequenceCounters (Key,NextValue) VALUES ('CreditReceipt',2)";
        var failure = Assert.Throws<SqliteException>(() => command.ExecuteNonQuery());
        Assert.Contains("financial_permit", failure.Message);
        command.CommandText = "SELECT COUNT(*) FROM SequenceCounters";
        Assert.Equal(0L, command.ExecuteScalar());
    }
}
