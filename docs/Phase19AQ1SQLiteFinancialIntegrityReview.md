# Phase 19A Q1 — SQLite financial integrity review

**Ready with conditions.** This is a proposed amendment to [Technical Design v1.2](Phase19ATechnicalDesign.md) T2, T4, T6, T8 and T11. It leaves the [business policy](Phase19ABusinessPolicy.md) unchanged. All protocols, schema refinements, limits and tests below are proposals. No runtime or migration proof has been performed.

## 1. Repository evidence

Reviewed on dev at 8e0ea68934b640d1b0298a4a42127361bffd2096. Four existing untracked Phase19A documents were present. Evidence comes from source and migration history, without opening a store database.

| Source under src | Consequence |
|---|---|
| [Infrastructure registration](../src/Kirana.Infrastructure/DependencyInjection.cs#L25) and [KiranaDbContext](../src/Kirana.Infrastructure/Persistence/KiranaDbContext.cs#L69) | EF Core SQLite 10.0.10, scoped concrete context and interface alias, data-source connection string, configurations discovered by assembly. No posting context or financial transaction executor found. |
| [CashRegisterService.OpenAsync](../src/Kirana.Application/CashRegisters/CashRegisterService.cs#L30) | Local transaction encloses save, audit and commit. StockCountService and InventoryAdjustmentService also own transactions. Reuse the pattern, never invoke another transaction owner inside the executor. |
| [EfSequenceGenerator.NextNumericAsync](../src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs#L21) and [EfAuditLogger.RecordAsync](../src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs#L8) | Both save the entire tracker. Counter read/increment assumes single-process access. Existing customer and return commands save business rows before audit without a shared outer boundary. |
| [SequenceCounterConfiguration](../src/Kirana.Infrastructure/Persistence/Configurations/SequenceCounterConfiguration.cs), [AuditLogConfiguration](../src/Kirana.Infrastructure/Persistence/Configurations/AuditLogConfiguration.cs) | Unique sequence key. Audit indexes timestamp and uses SetNull on user deletion. No unique rejection key or immutable actor snapshot. |
| [CreditPaymentConfiguration](../src/Kirana.Infrastructure/Persistence/Configurations/CreditPaymentConfiguration.cs), [SaleConfiguration](../src/Kirana.Infrastructure/Persistence/Configurations/SaleConfiguration.cs), [ReturnConfiguration](../src/Kirana.Infrastructure/Persistence/Configurations/ReturnConfiguration.cs) | Existing parent deletes can cascade to allocations, lines and tenders. Receipt and return numbers alone cannot deduplicate commands. |
| [Migration history](../src/Kirana.Infrastructure/Persistence/Migrations) | 20260804054321 mixes raw SQL, decimal TEXT and named indexes. 20260813091500 uses DropColumn. 20260820134101 uses raw ALTER TABLE in Down. No financial guard trigger precedent found. |

## 2. Transaction protocol and insertion order

### Command entry

1. Capture a stable operation GUID, versioned canonical economic request, trusted identity and expected account/invoice/leg versions. Authenticate and authorize before exposing replay data. Do no external work under the lock.
2. Open one fresh, nonpooled, private-cache Microsoft.Data.Sqlite connection per attempt. Initialize the inactive guard functions. Before starting a transaction verify foreign_keys=1, recursive_triggers=1, supported schema/guard manifest and durability settings. Require a durable journal and synchronous FULL for the proposed crash guarantees. Fail closed on incompatible settings.
3. Start SqliteConnection.BeginTransaction(deferred: false) and enlist the same open connection and transaction in a fresh EF context via UseTransaction. The provider owns BEGIN. Do not send a second BEGIN. Acquire SQLite's writer slot here, before decision reads. In rollback journal mode readers can still delay commit. This is not an exclusive lock on all readers. Verify actual BEGIN IMMEDIATE in rehearsal. See [provider transactions](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/transactions) and [SQLite transaction semantics](https://sqlite.org/lang_transaction.html).
4. Under the lock recheck authority and read committed operations and terminal rejection keys. Same key and canonical request returns the stored result before version checks. Mismatch conflicts. End read-only replay without mutations. Never infer absence from a failed lookup.
5. Establish explicit financial savepoint F before financial mutation. Reload source ownership, status, quantities, original component budgets, prior approvals, remaining credits, lots, all funding roots/events, dependencies and versions. Calculate the complete plan using exact paise. Route deterministic excess to section 4. No sequence on rejection.
6. Activate the operation-bound write capability. Allocate invoice, return or receipt numbers by incrementing counters inside this transaction. Prefer staged increments. If retaining the existing saving helper, invoke it with no unrelated pending entries, using the very same context and transaction. A counter save is provisional. No independent commit or nested transaction.
7. Save applicable dependency groups below in order. Use generated keys returned by EF after each parent flush, never MAX(Id), predicted IDs or another connection's last insert. Preserve existing int keys and use separate long-key types for financial rows. Flush only complete groups. Never rely on Add order for self-links.
8. Compare-and-swap all affected projection versions including walk-in invoice versions and payout versions. Require exactly one match per changed root. Reconstruct balances, full-leg confirmation totals, source capacity and recovery limits from transaction-visible rows. Capture immutable receipt snapshots. Add mandatory financial success audit last, with the same enlisted context. Any failed save, invariant, guard or audit aborts the entire transaction and discards the tracker. EF automatic savepoints alone are insufficient.
9. Seal the command result, verify one complete operation and matching audit, release F, disarm posting and commit once. Return success only after commit is known. In finally revoke all capabilities, dispose the EF wrapper, transaction, context and physical connection. On uncertainty follow section 6.

### T2 dependency groups

The operation's generated output IDs cannot be required inside an immutable parent result before children exist. Keep the operation request immutable. Store the versioned result and generated output IDs in its mandatory append-only terminal success audit with unique operation FK. This moves T2's result payload to a one-to-one dependent. A missing result on a visible operation is an integrity fault. Never update a posted operation to fill a placeholder.

| Group | Applicable rows and dependencies |
|---|---|
| 1 | RetailFinancialOperation first. Only existing input references. For exchange sale reference the already committed return operation. |
| 2 | Save new Sale then SaleItem, Payment and CustomerCredit, or CreditPayment then CreditPaymentAllocation against existing credits. Attach operation to output roots only. |
| 3 | SaleReturnValuationBasis after sale and original line IDs exist, then SaleReturnLineBudget. Reuse pinned rows. For returns save SalesReturn then SalesReturnItem with existing budget IDs, stock, movements and batches. Follow-up skips physical rows. |
| 4 | CustomerReturnSettlement after physical return and basis. Root self-reference null. Corrections reference existing approvals. Flush compensation before any dependent replacement. |
| 5 | CustomerStoreCreditMovement after issue lot or settlement, then CustomerCreditAdjustment after referenced wallet application, settlement and credit. Restore dependencies only in reviewed order. Save ReturnExternalPayout after settlement, then ReturnExternalPayoutEvent after leg and prior attempt. |
| 6 | PayoutRecoveryReceivable after existing confirmed event. PayoutRecoveryEvent after claim, with actual receipt identity for Received. Separate commands use existing parents. |
| 7 | ReturnFundingAllocation after source and destination keys. ReturnFundingAllocationEvent after root, any prior event and relevant confirmation, compensation or receipt. Flush Reserve before Consume. For replacement release old capacity before reserving replacement, within the same transaction. |
| 8 | Projection updates, checks, terminal audit/result and commit as above. No command creates all twelve records by default. |

T4/T6 require explicit optional confirmation-event, recovery-receipt-event and prior-consumption FKs on funding events, with kind-specific checks. RecoveryRelease requires both a Received event and matched consumption on the correct paid leg. Sum releases across all roots per receipt and per original consumption, cap both independently, and prohibit a second funding source for the receipt. An unmatched receipt remains unavailable. Formal closure and opening a claim release zero. Never alter original payout or entitlement.

## 3. Posting guards

Use permanent main-schema BEFORE triggers plus a connection-local, non-deterministic predicate registered on the physical connection. The executor owns a private capability containing mode, operation key, current phase and allowed mutation set. Default deny. Bind generated operation ID after its insert. Validate table, action, row owner or approved parent chain and affected IDs against that plan. Separate modes for sequences, financial rows, projection changes, success seal and rejection audit. Bind root insertion to its GUID. Guard existing children without an operation FK via parent joins or explicit approved target IDs. No recursive SQL inside the callback, no returned secrets and no general bypass flag.

- Missing function on another connection makes protected statements fail. Registered but inactive, wrong-operation or NULL results must abort using a null-safe positive check and RAISE(ABORT). Abort the outer command on any trigger failure. Check all intended values with OLD/NEW comparisons, including NULL transitions.
- Deny UPDATE and DELETE unconditionally on immutable roots, allocations, budgets, movements, entries, events and financial audit rows. Guard INSERT too. On mixed tables allow only named projection fields with expected version progression. Protect credit principal, owner, sale, original tenders, timestamps, receipt amounts, valuation and payout face amounts. Restrict FK deletes. Preserve actor snapshot and restrict deletion affecting protected audit even where generic audit uses SetNull.
- Reject replacement collisions on protected primary and unique identities in BEFORE INSERT. Ban INSERT OR REPLACE and mutable upserts in financial writers. SQLite implicit replacement deletes can bypass delete triggers without recursive triggers. Check collision paths explicitly, including alternate keys. Test with recursive triggers off on legacy clients. Avoid broad locks on unrelated inventory, customer edits or unrelated sequence keys. Inventory-only writes require their own authorized path.
- Require every legitimate connection that prepares guarded DML, including maintenance paths, to register the predicate even when inactive. Missing functions can block unrelated updates on shared tables at prepare time. Test startup, seeding, restore and nonfinancial writes. Install active guard triggers only at controlled cutover.

SQLite supports per-connection functions and persistent triggers. TEMP triggers do not protect other connections. Persistent triggers cannot rely on a caller's TEMP context table. With trusted_schema disabled a schema-called function must be appropriately innocuous and cannot be DIRECTONLY. Verify native registration support and security review on the shipped bundle. Do not assume the managed API supplies those flags or relax trust silently. If unavailable, block this guard rollout pending a compatible binding or reviewed alternative.

This prevents accidental legacy writes and unauthorized use through controlled application connections. A file owner can replace functions, drop triggers or replace the database. SQLite alone cannot authenticate a hostile file-level writer. Use OS access restrictions and controlled deployment. See [SQLite functions](https://sqlite.org/appfunc.html), [triggers](https://sqlite.org/lang_createtrigger.html) and [conflict handling](https://sqlite.org/lang_conflict.html).

## 4. Durable rejection evidence

Amend T8's separate post-rollback audit. For a known business rejection, roll back **financial work** to F, release F and discard all tracked changes. Keep the writer lock. Use a fresh audit-only context enlisted on the same connection and outer transaction, with financial writes disabled. Insert one immutable rejection and commit only that evidence. Prefer validation before any saves. Never take this branch after provider, trigger, save or audit failure. Those require full rollback.

Extend AuditLog with protected financial outcome, unique filtered terminal command key across success and rejection, canonical request identity, actor snapshot, time, source, requested amount, cap, prior consumption, reason, policy and schema version. Success requires unique operation FK and result. Rejection has no posted operation FK. Preserve generic audit behavior outside this subset. Match exact canonical payload on replay. A corrected request gets a new key. Check both tables under the same writer lock. No success record survives rollback.

If the outer transaction has already ended, first establish rollback and absence of success. A fresh keyed audit transaction may record a known rejection after rechecking both outcomes. It has a crash gap and cannot guarantee priority over a competing resubmission. Never relabel an ambiguous commit as rejection. On audit failure roll back, surface RejectedAuditUnavailable with correlation ID, raise a local operational alert if available and require reconciliation before resubmission. An ambiguous audit commit requires lookup. No claim of durable recording until verified.

A crash before the rejection commit can leave no evidence. If every arriving attempt must survive even that window, require a separately committed intake journal before validation with pending-attempt recovery and independent availability analysis. That stronger guarantee is outside this proposal.

## 5. Migration, restore and downgrade

1. Rehearse on isolated consistent snapshots only. Quiesce writes for cutover. [SqliteBackupService](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs#L272) uses BackupDatabase. Include committed WAL contents via SQLite backup, never a lone live main-file copy. Verify the archive and extracted integrity, record migration IDs, schema definitions, counts and exact financial totals. Keep a verified pre-upgrade recovery point and compatible binaries.
2. Inventory sqlite_schema definitions for tables, indexes, views and triggers including triggers on other tables referencing rebuilt objects. Capture table_xinfo, foreign_key_list, index_list and index_xinfo, partial predicates, collations, sequence high-water marks and custom artifacts. Compare against a versioned expected manifest. Review generated SQL for rebuilds and transaction-suppressed steps. [EF SQLite limitations](https://learn.microsoft.com/en-us/ef/core/providers/sqlite/limitations) make manual preservation necessary.
3. Block competing binaries before removing any guards. In exclusive maintenance, drop dependent triggers and affected views first. Rebuild only necessary tables in dependency order, preserving keys, legacy decimal text, NULLs and provenance. If FK enforcement must be disabled, change it only on the maintenance connection outside a transaction, verify it, and restore it outside the transaction before reopening. Never rely on toggling it mid-transaction.
4. Restore parent unique keys, FKs, indexes including partial predicates, views, then immutable and posting triggers last against final table names. Keep feature activation distinct from additive migration. Run foreign_key_check before accepting rebuild and again with FKs enabled. Verify integrity_check, manifest, migration history, aggregate parity and positive/negative write probes. A failed or interrupted multi-step migration stays offline until verified repair or restore.
5. [SqliteRestoreService](../src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs#L55) validates, takes a safety backup, stages, clears pools, swaps and records restore. Rehearse with all handles closed, isolated paths and matching schema/guard registration. Verify post-swap audit can run. Check immutable receipts, replay keys, reservations, pending attempts, recovery receipts, totals and next numbers. Never assume a post-swap error left the old file in place.
6. Before activation and only with no new facts, rehearse Up → Down → Up on a disposable copy. Remove dependent guards first, reverse schema in child-first order and restore the old manifest. Compare to baseline and run old binary only on an isolated copy. After activation prohibit destructive Down. Use forward repair or controlled restore with subsequent transactions and real-world payments reconciled before resuming. Old restored backups must pass compatibility gates again.

[App startup](../src/Kirana.App/App.xaml.cs#L110) migrates and seeds. Require compatibility and backup gates before startup migration. Verify pre-cutover binaries cannot post after cutover, including anonymous POS and legacy cache-only updates. Do not rely solely on a new binary checking its own version.

## 6. Failure matrix and retry policy

Proposed initial budget per command is three attempts total, one second provider wait per lock opportunity, jittered 50–100 ms then 150–250 ms, and a five-second monotonic retry budget. Set connection DefaultTimeout for transaction commands and explicit EF/ADO command timeouts, including helpers. Never use zero as a short timeout. Count provider retries inside the budget. Stop starting work when remaining time cannot cover the next wait. Synchronous native calls can overrun this scheduling budget. Measure actual elapsed time. See [Microsoft.Data.Sqlite error behavior](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/database-errors).

| Failure | Required outcome and next step |
|---|---|
| BEGIN busy | No decision or write. Retry fresh acquisition within budget. |
| Mid-command BUSY or BUSY_SNAPSHOT | Verify rollback, dispose, repeat entire command under same key with fresh reads. |
| LOCKED | Close active readers and discard context. Retry only diagnosed transient contention after cleanup within same budget. Persistent same-connection conflicts fail for investigation. |
| Sequence failure | Roll back provisional counters and operation. No issued document or success audit. |
| Intermediate SaveChanges failure | Abort outer transaction even if EF restored a savepoint. Never reuse tracked state. Retry only classified transient lock failures. |
| Trigger or FK rejection | Roll back all prior statements. Report integrity or protocol error, no automatic retry. |
| Success audit failure | Roll back all financial and sequence effects. No unsealed success. |
| Rejection audit failure | No financial posting. Report evidence unavailable or lookup required per section 4. |
| COMMIT explicitly busy with active transaction | Roll back explicitly, verify, dispose and retry whole command within budget. Do not assume transaction ended. |
| Definite nontransient commit failure | Confirm rollback or automatic abort, report failure, no blind retry. |
| Unknown commit, lost response or cancellation during commit | Close original attempt. On fresh authoritative connection acquire writer slot and look up terminal key and operation. Matching success/rejection returns saved outcome. Mismatch conflicts. Missing seal, unavailable database, restored lineage or uncertain original termination requires reconciliation. Only proven absence after recovery permits same-key local resubmission. |
| Process death | SQLite recovery precedes lookup. Before commit expect no partial rows, after commit replay sealed result. Interrupted manual attempt remains blocked pending verification. |
| Concurrent repayment and return, final unit or leg | First writer commits. Next rechecks key, versions and capacities and rejects stale or invalid plans. Never silently change the approved split. |

No retry repeats a human payment. Record and commit the attempt before handoff. After confirmed real-world payment with a failed database confirmation retain the reservation and verify the outcome before recording it once. Exchange return and replacement remain separate commits.

## 7. Alternatives considered

- Deferred BEGIN can fail at lock upgrade after economic decisions. Immediate acquisition shortens the stale-read window at the cost of serializing writers earlier.
- One giant EF save cannot resolve generated-ID result cycles. Explicit flushes preserve FK order under one commit.
- TEMP triggers, a shared posting flag and application-only interceptors each leave an independent writer path unguarded. Permanent triggers plus scoped predicates cover cooperative clients.
- Independent audit after full rollback preserves isolation but creates a race and crash gap. A savepoint retains writer serialization for deterministic rejection.

## 8. Unresolved risks

The exact bundled function flags, EF generated SQL, startup compatibility, lock latency and migration artifact preservation need isolated proof. Financial audit retention and user deletion must support immutable evidence. Rejection durability starts at audit commit. Q2 recovery matching and Q3 authorities remain separate decisions. No claim is made about live journal settings, file activity or current balances.

## 9. Recommended technical decision

Approve the immediate writer protocol, staged dependency order, immutable terminal audit, scoped guards and savepoint rejection amendment as a package subject to the tests below. Record the T2 and T8 amendments before implementation. Require explicit agreement on the pre-commit audit gap. If unacceptable, design durable intake first. Require isolated guard, migration and recovery proof before cutover.

## 10. Explicit acceptance tests

Planned only. Use disposable file-backed SQLite with the shipped EF/provider versions and multiple independent connections. Inspect outcomes from a new connection.

| ID | Exercise | Required evidence |
|---|---|---|
| Q1-01 | Trace BEGIN, authorization, replay lookup, versions and writes | Writer slot before decision reads, one transaction identity across sequence, saves and audit. |
| Q1-02 | Post representative graphs spanning all twelve records, replacement, walk-in and follow-up | Valid generated FKs, no parent rewrite, correct snapshots, one terminal seal per key, no repeated stock/GST. |
| Q1-03 | Fail each group, counter save, final audit and trigger in turn | Baseline counts, stock, sequences, balances and allocations unchanged, no success seal. |
| Q1-04 | Reject one paise above cap twice, then change payload under same key | One durable reconciliation error, zero financial effects, changed payload conflicts. |
| Q1-05 | Exhaust audit storage and kill process before/after rejection commit | No false success or claim of recording, committed rejection replays, precommit gap documented. |
| Q1-06 | Use old binary, independent SQL, inactive or stale context, replacement collisions, cascade and direct mutation | Protected writes fail on each path. Legitimate authorized posting, unrelated edits and restore audit succeed. |
| Q1-07 | Test actual trust settings, reconnect, pooled negative control and permission revocation | No leaked capability, no trusted-schema relaxation, fail closed on missing predicates. |
| Q1-08 | Hold writer/read locks, leave reader open, induce busy commit | Measured bounded attempts, verified rollback, no retry storm or duplicated command. |
| Q1-09 | Kill before and after commit, lose response and replay concurrently | Entire graph absent or fully sealed once. Unavailable lookup returns unknown. |
| Q1-10 | Race repayment with return, final unit twice and two leg confirmations | Valid serialized state, one final unit and one confirmation with exactly matched consumption. |
| Q1-11 | Confirm 500, claim 500, receive and match 500 twice | Claim restores zero. Eligible release at most 500 once across roots, original payout still 500. |
| Q1-12 | Upgrade WAL-backed fixture, interrupt rebuild, restore, rehearse allowed Down and forbidden post-activation Down | Committed WAL data present, manifest and high-water marks match, FK check empty, integrity ok, no old-writer bypass or dropped posted history. |

**Q1 Ready with Conditions.**
