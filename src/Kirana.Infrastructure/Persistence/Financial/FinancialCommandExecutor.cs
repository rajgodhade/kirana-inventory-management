using System.Globalization;
using Kirana.Application.Abstractions;
using Kirana.Application.Authentication;
using Kirana.Application.CashRegisters;
using Kirana.Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Kirana.Infrastructure.Persistence.Financial;

internal sealed record CreditRepayment(Guid CommandId, int CustomerId, long AmountPaise, PaymentMethod Method);

internal enum PostingStatus { Posted, Rejected, ReconciliationRequired }

internal sealed record PostingResult(PostingStatus Status, int? PaymentId = null, string? Reason = null);

/// <summary>
/// First typed financial path. Requires the guarded repayment schema. No general context,
/// arbitrary handler, replay, or re-submission after dispatch is exposed to callers.
/// </summary>
internal sealed partial class FinancialCommandExecutor(IAppPaths paths, ManagementSession session)
{
    internal async Task<PostingResult> ExecuteAsync(CreditRepayment command, CancellationToken token = default)
    {
        if (command.CommandId == Guid.Empty || command.CustomerId <= 0)
            throw new ArgumentException("Command and customer identity are required.", nameof(command));

        var actorId = session.CurrentUser?.Id ?? throw new UnauthorizedAccessException();
        RequireSession(actorId);
        for (var attempt = 0; ; attempt++)
        {
            token.ThrowIfCancellationRequested();
            using var connection = PrivateSqliteWriter.Open(paths.DatabaseFilePath);
            var guard = new Guard(connection);
            try
            {
                guard.Register();
                SqliteTransaction transaction;
                try
                {
                    transaction = connection.BeginTransaction(deferred: false);
                }
                catch (SqliteException e) when (attempt == 0 && e.SqliteErrorCode == 5)
                {
                    // Only a failed BEGIN is retryable. No decision or write has occurred.
                    continue;
                }

                using (transaction)
                {
                    var options = new DbContextOptionsBuilder<KiranaDbContext>().UseSqlite(connection).Options;
                    using var db = new KiranaDbContext(options);
                    db.Database.UseTransaction(transaction);
                    var committing = false;
                    try
                    {
                        token.ThrowIfCancellationRequested();
                        RepaymentGuards.Verify(connection, transaction);
                        guard.VerifyInactive(transaction, "terminal", command.CommandId.ToString("N"));
                        var result = await PostAsync(db, guard, command, actorId, token);
                        guard.Revoke();
                        if (result.Status == PostingStatus.ReconciliationRequired)
                        {
                            transaction.Rollback();
                            return result;
                        }

                        RequireSession(actorId);
                        token.ThrowIfCancellationRequested();
                        committing = true;
                        transaction.Commit();
                        return result;
                    }
                    catch (Exception) when (committing)
                    {
                        // Never infer that a failed acknowledgement means a failed posting.
                        return new(PostingStatus.ReconciliationRequired, Reason: "Commit outcome uncertain.");
                    }
                    catch
                    {
                        guard.Revoke();
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            finally
            {
                guard.Revoke();
            }
        }
    }

    private void RequireSession(int actorId)
    {
        if (session.CurrentUser?.Id != actorId || !session.HasPermission(PermissionKeys.CustomersManage) ||
            session.IsIdleTimeoutExceeded(TimeSpan.FromMinutes(session.AutoLockMinutes)))
            throw new UnauthorizedAccessException("An active customer management session is required.");
    }

    private async Task<PostingResult> PostAsync(KiranaDbContext db, Guard guard,
        CreditRepayment command, int actorId, CancellationToken token)
    {
        RequireSession(actorId);
        await new PermissionEnforcer(db).EnsureHasPermissionAsync(actorId, PermissionKeys.CustomersManage, token);
        var actor = await db.Users.Include(u => u.Role).SingleAsync(u => u.Id == actorId, token);
        if (string.IsNullOrWhiteSpace(actor.FullName) || string.IsNullOrWhiteSpace(actor.Role.Name) ||
            actor.LockedUntilUtc > DateTime.UtcNow)
            throw new UnauthorizedAccessException();

        var key = command.CommandId.ToString("N");
        if (await db.AuditLogs.AnyAsync(a => a.Action == RepaymentGuards.Terminal && a.EntityId == key, token))
            return new(PostingStatus.ReconciliationRequired, Reason: "Command already recorded.");

        var customer = await db.Customers.SingleAsync(c => c.Id == command.CustomerId, token);
        if (!customer.IsActive)
            throw new UnauthorizedAccessException("Inactive servicing requires separate authorization.");

        var credits = await db.CustomerCredits.Where(c => c.CustomerId == customer.Id)
            .OrderBy(c => c.DateUtc).ThenBy(c => c.Id).ToListAsync(token);
        var before = Paise(customer.CreditBalance);
        if (credits.Any(c => c.RemainingAmount < 0 || c.RemainingAmount > c.Amount) ||
            credits.Sum(c => Paise(c.RemainingAmount)) != before)
            return new(PostingStatus.ReconciliationRequired, Reason: "Inconsistent customer ledger.");

        var occurred = DateTime.UtcNow;
        PostingResult result;
        if (command.AmountPaise <= 0 || command.AmountPaise > before)
            result = new(PostingStatus.Rejected, Reason: "Amount outside outstanding debt.");
        else if (command.Method is not (PaymentMethod.Cash or PaymentMethod.Upi or PaymentMethod.Card))
            result = new(PostingStatus.Rejected, Reason: "Invalid repayment tender.");
        else
        {
            await CashImpactPolicy.EnsureRegisterAvailableForAsync(db, command.Method, token);
            var counter = await db.SequenceCounters.SingleOrDefaultAsync(c => c.Key == RepaymentStaging.SequenceKey, token);
            var operation = counter == null ? "new_number" : "next_number";
            if (counter == null)
            {
                counter = new SequenceCounter { Key = RepaymentStaging.SequenceKey };
                db.SequenceCounters.Add(counter);
            }
            var receiptNumber = RepaymentStaging.AdvanceReceipt(counter);
            await SaveAsync(db, guard, [(operation, Key(counter.NextValue))], token);

            var payment = new CreditPayment
            {
                CustomerId = customer.Id, RecordedByUserId = actorId,
                Amount = command.AmountPaise / 100m, Method = command.Method,
                ReceiptNumber = receiptNumber
            };
            var remaining = command.AmountPaise;
            var writes = new HashSet<(string, string)> { ("receipt", Key(customer.Id)), ("balance", Key(customer.Id)) };
            foreach (var credit in credits)
            {
                if (remaining == 0) break;
                var debt = Paise(credit.RemainingAmount);
                if (debt == 0) continue;
                var applied = Math.Min(remaining, debt);
                credit.RemainingAmount = (debt - applied) / 100m;
                credit.UpdatedAtUtc = occurred;
                payment.Allocations.Add(new CreditPaymentAllocation { CustomerCreditId = credit.Id, Amount = applied / 100m });
                writes.Add(("debt", Key(credit.Id)));
                writes.Add(("allocation", Key(credit.Id)));
                remaining -= applied;
            }
            if (remaining != 0) throw new InvalidOperationException("Incomplete allocation.");
            customer.CreditBalance = (before - command.AmountPaise) / 100m;
            customer.UpdatedAtUtc = occurred;
            db.CreditPayments.Add(payment);
            await SaveAsync(db, guard, writes, token);
            result = new(PostingStatus.Posted, payment.Id);
        }

        // The terminal is staged only after generated IDs exist. Rejection takes no number.
        db.AuditLogs.Add(RepaymentStaging.Terminal(command, result, actor, before,
            Paise(customer.CreditBalance), occurred));
        await SaveAsync(db, guard, [("terminal", key)], token);
        return result;
    }

    private static async Task SaveAsync(KiranaDbContext db, Guard guard,
        HashSet<(string, string)> writes, CancellationToken token)
    {
        VerifyPendingWrites(db, writes);
        guard.Arm(writes);
        try { await db.SaveChangesAsync(token); }
        finally { guard.Revoke(); }
        var lastScope = writes.First();
        var transaction = (SqliteTransaction)db.Database.CurrentTransaction!.GetDbTransaction();
        guard.VerifyInactive(transaction, lastScope.Item1, lastScope.Item2);
    }

    // A grant for one row must never flush another row or ordinary fields on the same row.
    internal static void VerifyPendingWrites(KiranaDbContext db, HashSet<(string, string)> writes)
    {
        var pending = new HashSet<(string, string)>(writes);
        db.ChangeTracker.DetectChanges();
        foreach (var entry in db.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Unchanged) continue;

            bool Only(string field, string? timestamp = null) =>
                entry.Property(field).IsModified && entry.Properties.All(p =>
                    !p.IsModified || p.Metadata.Name == field || p.Metadata.Name == timestamp);

            var expected = (entry.State, entry.Entity) switch
            {
                (EntityState.Added, SequenceCounter c) when c.Key == RepaymentStaging.SequenceKey =>
                    ("new_number", Key(c.NextValue)),
                (EntityState.Modified, SequenceCounter c) when c.Key == RepaymentStaging.SequenceKey &&
                    Only(nameof(c.NextValue)) => ("next_number", Key(c.NextValue)),
                (EntityState.Added, CreditPayment p) => ("receipt", Key(p.CustomerId)),
                (EntityState.Added, CreditPaymentAllocation a) => ("allocation", Key(a.CustomerCreditId)),
                (EntityState.Modified, Customer c) when Only(nameof(c.CreditBalance), nameof(c.UpdatedAtUtc)) =>
                    ("balance", Key(c.Id)),
                (EntityState.Modified, CustomerCredit c) when Only(nameof(c.RemainingAmount), nameof(c.UpdatedAtUtc)) =>
                    ("debt", Key(c.Id)),
                (EntityState.Added, AuditLog a) when a.Action == RepaymentGuards.Terminal && a.EntityId != null =>
                    ("terminal", a.EntityId),
                _ => throw new InvalidOperationException("Unexpected tracked change in repayment.")
            };
            if (!pending.Remove(expected))
                throw new InvalidOperationException("Unplanned or duplicate repayment write.");
        }
        if (pending.Count != 0)
            throw new InvalidOperationException("Incomplete repayment write set.");
    }

    private static string Key(int id) => id.ToString(CultureInfo.InvariantCulture);

    private static long Paise(decimal amount)
    {
        var scaled = amount * 100m;
        if (scaled != decimal.Truncate(scaled))
            throw new InvalidOperationException("Fractional paise require reconciliation.");
        return checked((long)scaled);
    }
}
