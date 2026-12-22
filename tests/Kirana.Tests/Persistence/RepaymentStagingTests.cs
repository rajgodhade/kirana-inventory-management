using Kirana.Domain.Entities;
using Kirana.Infrastructure.Persistence.Financial;
using Kirana.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Kirana.Tests.Persistence;

public sealed class RepaymentStagingTests
{
    private static readonly CreditRepayment Payment = new(Guid.NewGuid(), 3, 125, PaymentMethod.Upi);
    private static User Actor() => new() { Id = 4, FullName = "Operator", RoleId = 1, Role = new Role { Name = "Cashier" } };

    [Fact]
    public async Task StagingCannotFlushAnUnrelatedTrackedEntity()
    {
        using var fixture = new SqliteDbContextFixture();
        var db = fixture.Context;
        var counter = new SequenceCounter { Key = "CreditReceipt" };
        db.SequenceCounters.Add(counter);
        db.Customers.Add(new Customer { Name = "Other", CustomerCode = "OTHER" });
        Assert.Equal("RCPT-000001", RepaymentStaging.AdvanceReceipt(counter));
        var terminal = RepaymentStaging.Terminal(Payment, new(PostingStatus.Posted, 17), Actor(), 200, 75, DateTime.UtcNow);
        Assert.Contains("Operator", terminal.NewValue);
        Assert.Throws<InvalidOperationException>(() =>
            FinancialCommandExecutor.VerifyPendingWrites(db, [("new_number", "2")]));
        Assert.False(await db.SequenceCounters.AnyAsync());
        Assert.False(await db.Customers.AnyAsync());
        Assert.False(await db.AuditLogs.AnyAsync());
    }

    [Fact]
    public async Task BalanceGrantCannotChangeNameOrAnotherCustomer()
    {
        using var fixture = new SqliteDbContextFixture();
        var db = fixture.Context;
        var customer = new Customer { Id = 3, CustomerCode = "C3", Name = "Original", CreditBalance = 2m };
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        customer.CreditBalance = 0.75m;
        Assert.Throws<InvalidOperationException>(() =>
            FinancialCommandExecutor.VerifyPendingWrites(db, [("balance", "4")]));
        customer.Name = "Unexpected";
        Assert.Throws<InvalidOperationException>(() =>
            FinancialCommandExecutor.VerifyPendingWrites(db, [("balance", "3")]));
        Assert.Equal("Original", (await db.Customers.AsNoTracking().SingleAsync()).Name);
    }

    [Fact]
    public void CounterCannotCrossNamespacesOrWrap()
    {
        var other = new SequenceCounter { Key = "Invoice" };
        Assert.Throws<InvalidOperationException>(() => RepaymentStaging.AdvanceReceipt(other));
        Assert.Equal(1, other.NextValue);
        var full = new SequenceCounter { Key = "CreditReceipt", NextValue = int.MaxValue };
        Assert.Throws<OverflowException>(() => RepaymentStaging.AdvanceReceipt(full));
        Assert.Equal(int.MaxValue, full.NextValue);
    }

    [Theory]
    [InlineData("Posted", 0, 75)]
    [InlineData("Posted", 17, 74)]
    [InlineData("Rejected", null, 75)]
    [InlineData("Rejected", 17, 200)]
    [InlineData("ReconciliationRequired", null, 200)]
    public void InvalidOutcomesCannotProduceTerminalAudit(string state, int? id, long after)
    {
        var result = new PostingResult(Enum.Parse<PostingStatus>(state), id, "Example");
        Assert.Throws<InvalidOperationException>(() =>
            RepaymentStaging.Terminal(Payment, result, Actor(), 200, after, DateTime.UtcNow));
    }
}
