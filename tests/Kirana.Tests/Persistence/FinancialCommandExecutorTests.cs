using Kirana.Application.Authentication;
using Kirana.Domain.Entities;
using Kirana.Infrastructure.Persistence.Financial;
using Kirana.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

namespace Kirana.Tests.Persistence;

public sealed class FinancialCommandExecutorTests : IDisposable
{
    private readonly SqliteFileDbContextFixture _store = new();
    private readonly ManagementSession _session = new();
    private FinancialCommandExecutor Executor => new(_store.Paths, _session);

    private async Task<CreditRepayment> SeedAsync()
    {
        var db = _store.Context;
        var owner = await _store.SeedOwnerAsync();
        _session.Unlock(owner, [PermissionKeys.CustomersManage]);
        var customer = new Customer { Name = "Buyer", CustomerCode = "C1", CreditBalance = 10m };
        foreach (var amount in new[] { 4m, 6m })
            db.CustomerCredits.Add(new CustomerCredit
            {
                Customer = customer, Amount = amount, RemainingAmount = amount,
                Sale = new Sale { InvoiceNumber = $"INV-{amount}", Customer = customer }
            });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
        RepaymentGuardTests.Install(_store);
        return new(Guid.NewGuid(), customer.Id, 501, PaymentMethod.Upi);
    }

    [Fact]
    public async Task Posting_AllocatesOldestFirst_AndNeverFlushesGeneralContext()
    {
        var command = await SeedAsync();
        var db = _store.Context;
        db.Customers.Add(new Customer { CustomerCode = "dirty", Name = "Unrelated" });
        var result = await Executor.ExecuteAsync(command);
        Assert.Equal(PostingStatus.Posted, result.Status);
        Assert.True(db.ChangeTracker.HasChanges());
        Assert.Equal(4.99m, (await db.Customers.AsNoTracking().SingleAsync()).CreditBalance);
        Assert.Equal(new[] { 0m, 4.99m }, await db.CustomerCredits.OrderBy(c => c.Id).Select(c => c.RemainingAmount).ToArrayAsync());
        Assert.Equal(new[] { 4m, 1.01m }, await db.CreditPaymentAllocations.OrderBy(a => a.CustomerCreditId).Select(a => a.Amount).ToArrayAsync());
        Assert.Equal(result.PaymentId, (await db.CreditPayments.SingleAsync()).Id);
        Assert.Equal("RCPT-000001", (await db.CreditPayments.SingleAsync()).ReceiptNumber);
        var seal = await db.AuditLogs.SingleAsync(a => a.Action == RepaymentGuards.Terminal);
        Assert.Equal(command.CommandId.ToString("N"), seal.EntityId);
        Assert.Contains("Posted", seal.NewValue);
        Assert.Contains("Test Owner", seal.NewValue);
        Assert.Equal(PostingStatus.Posted, (await Executor.ExecuteAsync(command with { CommandId = Guid.NewGuid(), AmountPaise = 499 })).Status);
        Assert.Equal(3, (await db.SequenceCounters.SingleAsync(c => c.Key == "CreditReceipt")).NextValue);
    }

    [Fact]
    public async Task Denial_IsDurable_AndChangedPayloadCannotTurnItIntoSuccess()
    {
        var command = await SeedAsync();
        Assert.Equal(PostingStatus.Rejected, (await Executor.ExecuteAsync(command with { AmountPaise = 1001 })).Status);
        Assert.Equal(PostingStatus.ReconciliationRequired, (await Executor.ExecuteAsync(command)).Status);
        var audit = await _store.Context.AuditLogs.SingleAsync(a => a.Action == RepaymentGuards.Terminal);
        Assert.Contains("Rejected", audit.NewValue);
        await AssertNoPaymentAsync();
    }

    [Theory]
    [InlineData("SequenceCounters")]
    [InlineData("CreditPaymentAllocations")]
    [InlineData("AuditLogs")]
    public async Task StorageFailure_RollsBackEverything(string table)
    {
        var command = await SeedAsync();
        var db = _store.Context;
        using var connection = PrivateSqliteWriter.Open(_store.Paths.DatabaseFilePath);
        using var sql = connection.CreateCommand();
        sql.CommandText = $"CREATE TRIGGER fail BEFORE INSERT ON {table} BEGIN SELECT RAISE(ABORT,'injected'); END";
        sql.ExecuteNonQuery();
        var failure = await Assert.ThrowsAsync<DbUpdateException>(() => Executor.ExecuteAsync(command));
        Assert.Contains("injected", failure.InnerException!.Message);
        await AssertNoPaymentAsync();
        Assert.False(await db.AuditLogs.AnyAsync(a => a.Action == RepaymentGuards.Terminal));
    }

    [Fact]
    public async Task ConcurrentDuplicate_HasOneTerminalAndOnePayment()
    {
        var command = await SeedAsync();
        var executor = Executor;
        var results = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => Task.Run(() => executor.ExecuteAsync(command))));
        Assert.Single(results, r => r.Status == PostingStatus.Posted);
        Assert.Single(results, r => r.Status == PostingStatus.ReconciliationRequired);
        Assert.Equal(1, await _store.Context.CreditPayments.CountAsync());
        Assert.Equal(1, await _store.Context.AuditLogs.CountAsync(a => a.Action == RepaymentGuards.Terminal));
    }

    [Fact]
    public async Task LockedSessionOrCancellation_ProducesNoWrites()
    {
        var command = await SeedAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(() => Executor.ExecuteAsync(command, new CancellationToken(true)));
        _session.Lock();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Executor.ExecuteAsync(command));
        await AssertNoPaymentAsync();
    }

    [Fact]
    public async Task DenialAuditFailure_DoesNotReportDurableRejection()
    {
        var command = await SeedAsync();
        await _store.Context.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER break_denial BEFORE INSERT ON AuditLogs
            BEGIN SELECT RAISE(ABORT,'audit storage failed'); END
            """);
        await Assert.ThrowsAsync<DbUpdateException>(() => Executor.ExecuteAsync(command with { AmountPaise = 0 }));
        Assert.False(await _store.Context.AuditLogs.AnyAsync(a => a.Action == RepaymentGuards.Terminal));
        await AssertNoPaymentAsync();
    }

    [Fact]
    public async Task CommitFailure_ReturnsUncertainAndDoesNotRetry()
    {
        var command = await SeedAsync();
        await _store.Context.Database.ExecuteSqlRawAsync("""
            CREATE TABLE DeferredFailure (MissingId INTEGER REFERENCES Customers(Id) DEFERRABLE INITIALLY DEFERRED);
            CREATE TRIGGER fail_commit AFTER INSERT ON AuditLogs
            BEGIN INSERT INTO DeferredFailure VALUES (-99); END;
            """);
        var result = await Executor.ExecuteAsync(command);
        Assert.Equal(PostingStatus.ReconciliationRequired, result.Status);
        Assert.Contains("uncertain", result.Reason);
        Assert.False(await _store.Context.AuditLogs.AnyAsync(a => a.Action == RepaymentGuards.Terminal));
        await AssertNoPaymentAsync();
    }

    [Fact]
    public async Task ReceiptPhase_DeniesNestedWriteToSequence()
    {
        var command = await SeedAsync();
        await _store.Context.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER extra_counter AFTER INSERT ON CreditPayments
            BEGIN UPDATE SequenceCounters SET NextValue=NextValue+1 WHERE Key='CreditReceipt'; END
            """);
        var failure = await Assert.ThrowsAsync<DbUpdateException>(() => Executor.ExecuteAsync(command));
        Assert.Contains("Unauthorized financial write", failure.InnerException!.Message);
        await AssertNoPaymentAsync();
    }

    [Fact]
    public async Task MissingProtection_StopsExecutorBeforeSequence()
    {
        var command = await SeedAsync();
        await _store.Context.Database.ExecuteSqlRawAsync("DROP TRIGGER financial_terminal");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Executor.ExecuteAsync(command));
        await AssertNoPaymentAsync();
    }

    [Fact]
    public async Task BusyWriter_GivesUpWithoutEffects_ThenIndependentAttemptCanPost()
    {
        var command = await SeedAsync();
        using (var competing = PrivateSqliteWriter.Open(_store.Paths.DatabaseFilePath))
        using (competing.BeginTransaction(deferred: false))
        {
            var failure = await Assert.ThrowsAsync<SqliteException>(() => Executor.ExecuteAsync(command));
            Assert.Equal(5, failure.SqliteErrorCode);
        }
        await AssertNoPaymentAsync();
        Assert.Equal(PostingStatus.Posted, (await Executor.ExecuteAsync(command)).Status);
    }

    [Fact]
    public async Task AfterSuccess_UnrelatedHandleCannotAlterOrReplaceTerminal()
    {
        var command = await SeedAsync();
        Assert.Equal(PostingStatus.Posted, (await Executor.ExecuteAsync(command)).Status);
        using var connection = PrivateSqliteWriter.Open(_store.Paths.DatabaseFilePath);
        using var sql = connection.CreateCommand();
        foreach (var statement in new[]
        {
            "DELETE FROM AuditLogs WHERE Action='FinancialTerminal'",
            "UPDATE AuditLogs SET NewValue='fake' WHERE Action='FinancialTerminal'",
            "INSERT OR REPLACE INTO AuditLogs SELECT * FROM AuditLogs WHERE Action='FinancialTerminal'",
            "UPDATE CustomerCredits SET RemainingAmount=0",
            "SELECT financial_permit('debt','1')"
        })
        {
            sql.CommandText = statement;
            Assert.Throws<SqliteException>(() => sql.ExecuteNonQuery());
        }
        Assert.Equal(1, await _store.Context.AuditLogs.CountAsync(a => a.Action == RepaymentGuards.Terminal));
    }

    private async Task AssertNoPaymentAsync()
    {
        var db = _store.Context;
        Assert.False(await db.CreditPayments.AnyAsync());
        Assert.False(await db.CreditPaymentAllocations.AnyAsync());
        Assert.False(await db.SequenceCounters.AnyAsync(c => c.Key == "CreditReceipt"));
        Assert.Equal(10m, (await db.Customers.SingleAsync()).CreditBalance);
        Assert.Equal(new[] { 4m, 6m }, await db.CustomerCredits.OrderBy(c => c.Id).Select(c => c.RemainingAmount).ToArrayAsync());
    }

    public void Dispose() => _store.Dispose();
}
