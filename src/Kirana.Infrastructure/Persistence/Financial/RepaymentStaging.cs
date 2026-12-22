using System.Globalization;
using System.Text.Json;
using Kirana.Domain.Entities;

namespace Kirana.Infrastructure.Persistence.Financial;

// Neither helper receives a context, a connection or a SaveChanges delegate.
internal static class RepaymentStaging
{
    internal const string SequenceKey = "CreditReceipt";

    internal static string AdvanceReceipt(SequenceCounter counter)
    {
        if (counter.Key != SequenceKey || counter.NextValue < 1)
            throw new InvalidOperationException("Invalid receipt sequence.");

        var number = counter.NextValue;
        counter.NextValue = checked(number + 1);
        return "RCPT-" + number.ToString("D6", CultureInfo.InvariantCulture);
    }

    internal static AuditLog Terminal(CreditRepayment command, PostingResult result,
        User actor, long before, long after, DateTime occurred)
    {
        var consistent = result.Status switch
        {
            PostingStatus.Posted => result.PaymentId is > 0 && command.AmountPaise > 0 &&
                after >= 0 && before - after == command.AmountPaise,
            PostingStatus.Rejected => result.PaymentId is null && before == after &&
                !string.IsNullOrWhiteSpace(result.Reason),
            _ => false
        };
        if (!consistent || before < 0 || command.CommandId == Guid.Empty)
            throw new InvalidOperationException("Cannot seal inconsistent repayment evidence.");

        var recorded = DateTime.UtcNow;
        return new AuditLog
        {
            Action = RepaymentGuards.Terminal,
            Entity = nameof(CreditPayment),
            EntityId = command.CommandId.ToString("N"),
            UserId = actor.Id,
            TimestampUtc = recorded,
            Reason = result.Reason,
            NewValue = JsonSerializer.Serialize(new
            {
                Outcome = result.Status.ToString(), result.PaymentId, command.CustomerId,
                command.AmountPaise, Method = command.Method.ToString(),
                BeforePaise = before, AfterPaise = after,
                ActorUserId = actor.Id, ActorNameSnapshot = actor.FullName, ActorRoleSnapshot = actor.Role.Name,
                ActorRoleCode = actor.RoleId, ActorType = actor.Role is { IsSystemRole: true, Name: "Owner" } ? "Owner" : "Employee",
                OccurredAtUtc = occurred, RecordedAtUtc = recorded
            })
        };
    }
}
