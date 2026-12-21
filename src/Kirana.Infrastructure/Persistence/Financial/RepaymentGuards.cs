using Microsoft.Data.Sqlite;
using SQLitePCL;

namespace Kirana.Infrastructure.Persistence.Financial;

// The executor verifies this contract under the write lock. It never installs or repairs schema.
internal static class RepaymentGuards
{
    internal const string Terminal = "FinancialTerminal";

    internal static IEnumerable<string> Definitions()
    {
        yield return "CREATE UNIQUE INDEX financial_terminal_key ON AuditLogs(EntityId) WHERE Action='FinancialTerminal'";
        yield return Guard("receipt", "INSERT", "CreditPayments", "NEW.CustomerId");
        yield return Guard("allocation", "INSERT", "CreditPaymentAllocations", "NEW.CustomerCreditId");
        yield return Guard("debt", "UPDATE", "CustomerCredits", "OLD.Id",
            "NEW.Amount IS NOT OLD.Amount OR NEW.CustomerId IS NOT OLD.CustomerId OR NEW.SaleId IS NOT OLD.SaleId OR NEW.Id IS NOT OLD.Id");
        yield return Guard("balance", "UPDATE OF CreditBalance", "Customers", "OLD.Id");
        yield return Guard("new_number", "INSERT", "SequenceCounters", "NEW.NextValue",
            "NEW.Key IS NOT 'CreditReceipt'");
        yield return Guard("next_number", "UPDATE", "SequenceCounters", "NEW.NextValue",
            "OLD.Key IS NOT 'CreditReceipt' OR NEW.Key IS NOT OLD.Key OR NEW.NextValue != OLD.NextValue + 1");
        yield return Guard("terminal", "INSERT", "AuditLogs", "NEW.EntityId",
            "NEW.Action IS NOT 'FinancialTerminal' OR EXISTS (SELECT 1 FROM AuditLogs WHERE Action='FinancialTerminal' AND EntityId=NEW.EntityId)");

        foreach (var table in new[] { "CreditPayments", "CreditPaymentAllocations", "AuditLogs" })
            yield return Deny(table, "UPDATE");
        foreach (var table in new[] { "CreditPayments", "CreditPaymentAllocations", "AuditLogs", "CustomerCredits", "SequenceCounters" })
            yield return Deny(table, "DELETE");
    }

    private static string Guard(string operation, string action, string table, string key, string invalid = "0") =>
        $"CREATE TRIGGER financial_{operation} BEFORE {action} ON {table} " +
        $"WHEN ({invalid}) OR financial_permit('{operation}', CAST({key} AS TEXT)) IS NOT 1 " +
        "BEGIN SELECT RAISE(ABORT,'Unauthorized financial write'); END";

    private static string Deny(string table, string action) =>
        $"CREATE TRIGGER financial_{table}_{action} BEFORE {action} ON {table} " +
        "BEGIN SELECT RAISE(ABORT,'Immutable financial record'); END";

    internal static void Verify(SqliteConnection connection, SqliteTransaction transaction)
    {
        using var check = connection.CreateCommand();
        check.Transaction = transaction;
        check.CommandText = "SELECT sql FROM main.sqlite_schema WHERE type IN ('trigger','index')";
        using var reader = check.ExecuteReader();
        var found = new HashSet<string>(StringComparer.Ordinal);
        while (reader.Read())
            if (!reader.IsDBNull(0))
                found.Add(reader.GetString(0));

        if (!Definitions().All(found.Contains))
            throw new InvalidOperationException("Repayment protection is incomplete. Posting disabled.");
    }
}

internal sealed partial class FinancialCommandExecutor
{
    // One instance per physical connection. No operation, phase or key is supplied by DI.
    private sealed class Guard(SqliteConnection connection)
    {
        private HashSet<(string Operation, string Key)>? _allowed;

        internal void Register()
        {
            // Persistent triggers under trusted_schema=OFF require INNOCUOUS. The predicate
            // reads only the current allowlist, never queries SQLite or mutates posting state.
            const int innocuous = 0x200000;
            var result = raw.sqlite3_create_function(connection.Handle, "financial_permit", 2, innocuous, null,
                (ctx, _, args) =>
                {
                    var granted = false;
                    try
                    {
                        if (_allowed is { } scope && args.Length == 2 &&
                            raw.sqlite3_value_type(args[0]) == raw.SQLITE_TEXT &&
                            raw.sqlite3_value_type(args[1]) == raw.SQLITE_TEXT &&
                            raw.sqlite3_value_bytes(args[0]) is > 0 and <= 16 &&
                            raw.sqlite3_value_bytes(args[1]) is > 0 and <= 32)
                        {
                            granted = scope.Contains((raw.sqlite3_value_text(args[0]).utf8_to_string(),
                                raw.sqlite3_value_text(args[1]).utf8_to_string()));
                        }
                    }
                    catch (Exception)
                    {
                        granted = false;
                    }
                    raw.sqlite3_result_int(ctx, granted ? 1 : 0);
                });
            if (result != raw.SQLITE_OK)
                throw new InvalidOperationException("SQLite financial predicate registration failed.");
        }

        internal void Arm(HashSet<(string Operation, string Key)> allowed)
        {
            if (_allowed != null || allowed.Count == 0)
                throw new InvalidOperationException("Invalid posting scope.");
            _allowed = allowed;
        }

        internal void Revoke() => _allowed = null;

        internal void VerifyInactive(SqliteTransaction transaction, string operation, string key)
        {
            using var probe = connection.CreateCommand();
            probe.Transaction = transaction;
            probe.CommandText = "SELECT financial_permit($operation, $key)";
            probe.Parameters.AddWithValue("$operation", operation);
            probe.Parameters.AddWithValue("$key", key);
            if (probe.ExecuteScalar() is not 0L)
                throw new InvalidOperationException("Posting guard did not revoke. Commit forbidden.");
        }
    }
}
