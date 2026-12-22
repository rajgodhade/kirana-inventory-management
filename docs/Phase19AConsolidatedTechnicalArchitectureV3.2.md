# VyaparOS Phase 19A · Consolidated technical architecture · V3.2

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Decisions](Phase19AConsolidatedDecisionRegisterV3.2.md) · [Acceptance](Phase19AArchitectureAcceptanceCriteriaV3.2.md) · [Readiness](Phase19AImplementationReadinessV3.2.md) · [Traceability](Phase19AArchitectureTraceabilityMatrixV3.2.md) · [Audit report](Phase19AV3.2DocumentationAuditReport.md)

## Executive summary and scope

The approved design separates financial posting, inventory posting, operational access and ordinary CRUD. A joint sale or return has one commit point. An inventory count never needs financial authority. A successful response requires a durable, reconciled result. The current general EF paths violate this boundary. Implementation status is NOT VERIFIED. **Production readiness is blocked.**

This specification governs local SQLite posting, servicing and recovery. It grants no implementation permission, statutory determination, payment automation or security certification. The 28 decisions below are approved for design only. Workflow details derived from V2 and proposed mechanisms below remain subject to implementation review. See readiness for source evidence and the decision register for individual status.

## Authority boundaries

```mermaid
flowchart TD
 UI[WinUI] --> C[Typed commands]
 C --> F[Financial Executor]
 C --> I[Inventory Executor]
 F --> E[Shared Inventory Posting Engine]
 I --> E
 E --> P[Staged changes returned to caller]
 F --> FT[Financial or joint transaction]
 I --> IT[Inventory only transaction]
 FT --> DB[SQLite]
 IT --> DB
 UI --> G[General DI ordinary CRUD]
 G --> DB
 O[Operational boundary without posting authority] --> DB
```

The domain computes exact values. Application handlers validate typed intent and trusted permissions. Infrastructure owns physical resources. WinUI retains request keys across lost responses and refreshes from committed positions. Neither the engine nor the UI acquires an independent writer inside a posting.

## Approved business policies

### BP-01 — Return Entitlement Cumulative Rounding

- Round Half Away From Zero.
- Integer paise (`long`) and exact rational arithmetic.
- No float or double.
- Incremental return benefit = new cumulative entitlement minus previous approved consumption.
- Final return receives exact remaining paise.
- Over-entitlement must be rejected and reconciled, never silently clamped.
- Preserve the approved split-return, midpoint, aggregate-line, scaled-quantity, final-remainder, over-return, overflow, and floating-point prohibition tests.

### BP-02 — GST Cumulative Component Rounding

- Calculate CGST, SGST, and IGST independently using original tax snapshots.
- Cumulative component reversal minus previous approved component reversal.
- Round Half Away From Zero.
- Integer paise and exact rational arithmetic.
- Never exceed original component amounts.
- Missing historical GST snapshots must not be guessed.
- GST statutory credit-note eligibility is separate from customer refund, store credit, and debt relief.

### BP-03 — Partial Payout

- One payout leg cannot be partially confirmed.
- Multiple independent payout legs are allowed.
- Each payout leg must be confirmed as a whole leg.

### BP-04 — Failed / Unknown Payout

- Definitive failure permits authorized retry.
- Unknown outcomes require supervisor verification and supporting evidence.
- Funding reservation remains held while outcome is unknown.
- No blind retry.
- Evidence of success permits Confirmed.
- Evidence of non-payment permits Failed and authorized retry.
- No release while outcome remains unknown.

### BP-05 — Correction Dependency

- Automatic dependency cascades disabled.
- If store credit has been consumed or dependent financial entries exist, use reviewed, entry-level compensating transactions.
- Preserve original records.

### BP-06 — External Payout Recovery

- Original confirmed payout is immutable.
- Recovery Receivable and Recovery Received are separate.
- Record Received only after actual receipt with evidence/reference.
- Funding does not become available again until actual receipt.

### BP-07 — Wallet Usage

- Store Credit can be used only by invoices for the same Customer ID.
- No cross-customer wallet transfer.
- Cross-customer debt allocation, if ever enabled, must be a separate explicit authorized process.

### BP-08 — Customer Deactivation

- Customer may be deactivated even with debt, wallet balance, pending payout, or recovery.
- Block new sales and new credit.
- Existing collection and necessary payout/recovery workflows continue under controlled permissions.
- Preserve history.

### BP-09 — Legacy Balance Activation

- Verify each historical balance individually.
- Supervisor approval mandatory.
- Insufficient evidence remains Unresolved, never treated as zero.
- Duplicate opening balance prohibited.

### BP-10 — Exchange

- Separate Return and New Sale linked by exchange reference.
- Return follows approved return, debt, and funding rules.
- Replacement sale has its own invoice and payment.
- If replacement sale fails, committed return remains.
- Never use one net exchange transaction.

## Approved core architecture

### AD-01 — Stock Movement Ledger

- Every stock quantity change requires an authorized immutable movement.
- Movement types include Opening Stock, Purchase, Sale, Customer Return, Damaged Return, Adjustment, Stock Count Variance, and Purchase Return.
- Corrections use reversal plus a new movement.
- Inventory authority remains separate.
- Combined financial and stock operations use one SQLite transaction.
- Restrictive foreign keys protect history.
- Product deletion must not destroy historical movements.
- User deletion must not erase actor identity.
- Actor ID and identity snapshot must be retained.
- Database triggers reject UPDATE and DELETE.
- Corrections must preserve the original movement.

### AD-02 — Sequence and Audit Ownership

- Financial sequence and terminal financial audit belong to the Financial Command Executor's transaction.
- They must commit in the same SQLite transaction as the financial posting.
- General application audit is separate.
- Helpers must not commit unrelated tracked changes.

### AD-03 — Operational Database Boundary

- Startup, migration, backup, restore, and maintenance use a separate Operational Database Access Boundary.
- Operational access must not receive Financial Posting Authority.
- Apply task-specific least privilege.

### AD-04 — General DI DbContext Boundary

- General DI DbContext never receives Financial Posting Authority.
- It handles ordinary CRUD only.
- Protected financial writes use typed commands.
- Block direct EF, raw SQL, bulk, and alternate-context bypasses.

### AD-05 — Exclusive Financial Command Executor

- Exclusive owner of private connection, posting guard, transaction, posting, sequence, audit, revocation, retries, and cleanup.
- No exposed capability token.
- No arbitrary DbContext delegate.
- No static or AsyncLocal authority.

## Approved gap resolutions

### AG-01 — Independent Inventory Executor (Option A)

- Stock Adjustment, Stock Count, Opening Stock, and inventory-only operations use an independent Inventory Executor.
- It owns its connection, transaction, and inventory authority.
- Combined Sale/Return uses the Financial Executor's single transaction with separately scoped inventory authority.
- Shared Inventory Posting Engine is used by both executors.
- Shared engine cannot begin or commit transactions.
- It uses the owner-supplied DbContext, connection, and transaction.

### AG-02 — Stock Movement Immutability

- Restrictive foreign keys.
- Product deletion cannot destroy movement history.
- User deletion cannot erase actor identity.
- Preserve Actor ID and identity snapshot.
- Database triggers reject UPDATE/DELETE.
- Corrections through reversal plus new movement.

### AG-03 — SQLite Security Threat Model

Six controls apply.

1. Windows ACL protection for database and backups.
2. Startup schema version and integrity verification.
3. Disable financial operations if unauthorized schema/trigger modification is detected.
4. Backup/restore only through Operational Database Boundary.
5. Version compatibility prevents old executables writing.
6. Restrict database file access and prevent unauthorized write attempts.

**Security limitation.** Windows ACLs authorize users and groups, not individual executable identities. ACLs alone cannot prevent another process running as the same user from accessing the database. Assess this exposure separately.

## Approved technical questions

### TQ1 — Dual Authority Coordination

- Shared Inventory Posting Engine used by Financial Executor and Inventory Executor.
- Financial Executor owns the single SQLite transaction for combined Sale/Return.
- Inventory Executor owns independent transactions for inventory-only operations.
- Shared engine cannot begin or commit transactions.
- Financial and Inventory guards/capabilities remain separate and narrowly scoped.
- Engine uses owner-supplied DbContext, connection, and transaction.
- No independent SaveChanges or commit by shared engine.

### TQ2 — DbContext and SaveChanges Ownership

- One transaction owner = one DbContext = one SQLite connection = one explicit transaction.
- Multiple SaveChanges stages may occur inside the same explicit transaction to obtain generated IDs.
- Only executor controls persistence and final commit/rollback.
- Shared Inventory Posting Engine cannot independently SaveChanges or commit.
- Sequence and audit helpers cannot flush unrelated tracked changes.
- General DI DbContext cannot write protected records.
- Retries use fresh connection, DbContext, and transaction.

### TQ3 — SQLite Guards and Capability Lifecycle

- Financial and Inventory guards are connection-local, independent, and default-deny.
- Register inactive on each fresh nonpooled physical connection.
- Activate only with narrow command/table/operation/transaction-phase scope.
- Registration or revocation failure must fail closed.
- Revocation failure prevents commit and requires connection retirement.
- Revoke before commit and again during cleanup.
- `Pooling=False`.
- `trusted_schema=OFF`.
- Review innocuous callback safety.
- Block raw SQL, UPSERT, REPLACE, and cascade bypasses.
- Test stale capability after close/reopen.

### TQ4 — Actor Identity and Historical Snapshot

Persist the following fields.

- `ActorUserId`
- `ActorNameSnapshot`
- `ActorRoleSnapshot`
- `ActorRoleCode`
- `ActorType` (Employee, Owner, System)
- `OccurredAtUtc`
- `RecordedAtUtc`

Apply these identity rules.

- Historical identity snapshots are immutable.
- User rename, role change, or deactivation must not alter historical records.
- Manual movement requires complete actor identity.
- Automated movement uses explicit System identity.
- Preserve separate occurred and recorded timestamps for backdated entries.
- Never store password, PIN, token, or sensitive authentication data.

Acceptance coverage uses ACT-01 through ACT-08.

### TQ5 — Financial Posting Failure and Recovery

- Financial entries, stock movements, sequence allocation, and terminal financial audit commit atomically.
- Any pre-commit failure causes complete rollback.
- Unknown commit outcome prohibits blind retry.
- Each financial command has a unique command/request ID.
- Idempotency prevents duplicate posting.
- Reconciliation establishes whether the previous command committed.
- Authorized retry uses a fresh connection, DbContext, and transaction.
- Financial and related stock operations cannot partially succeed.

Acceptance coverage uses TQ5-01 through TQ5-08.

### TQ6 — Financial Data Integrity and Database Constraints

- Use appropriate NOT NULL, UNIQUE, CHECK, and FK constraints.
- Confirmed financial transactions are immutable.
- Corrections use compensating reversals.
- Monetary calculations use integer paise.
- Financial relationships must be valid.
- Critical immutable records are protected by database triggers.
- Reconcile ledger totals, balances, and references.
- Fail closed if critical schema/trigger integrity verification fails.
- Document database-level and application-level protection separately.

Acceptance coverage uses Q6-01 through Q6-10.

### TQ7 — Backup, Restore and Disaster Recovery

- Backup through Operational Database Access Boundary.
- Use SQLite-consistent backup mechanism, not unsafe live-file copying.
- Verify backup integrity, schema version, and metadata.
- Protect database and backup using Windows ACLs.
- Restore blocks financial and inventory operations.
- Preserve pre-restore backup.
- Verify schema, migrations, triggers, FKs, ledger, and stock after restore.
- Prevent old executable versions writing to newer schemas.
- Preserve recovery audit evidence.
- Regular restore testing.

The approved operational cadence follows.

- Daily automatic backup.
- Weekly copy in a separate protected location.
- Monthly archival backup.
- Monthly restore test.

Acceptance coverage uses Q7-01 through Q7-10.

### TQ8 — Concurrency and Multi-Window Safety

- Serialize financial commands safely.
- Use appropriate SQLite write-lock strategy, including `BEGIN IMMEDIATE` where suitable.
- Apply bounded busy timeout.
- No unsafe blind retries.
- Stock availability and stock movement posting remain atomic.
- Use optimistic concurrency for editable master records where appropriate.
- Retry with fresh connection, DbContext, and transaction.
- Do not share tracked DbContext state across commands.
- Provide clear UI feedback for busy/concurrency failures.
- Preserve integrity across multiple application instances.

Acceptance coverage uses Q8-01 through Q8-10.

### TQ9 — Financial Audit Trail and Traceability

- Append-only financial audit records.
- Successful financial posting and terminal audit commit atomically.
- Rejection audit durability mandatory after its commit.
- Pre-commit rejection-audit crash gap remains accepted.
- Audit failure means no financial posting.
- Reconciliation required before resubmission.
- Include TQ4 actor snapshots.
- Unique command IDs and linked transaction references.
- Before/after evidence or explicit financial delta.
- Mandatory reason for controlled adjustments, reversals, payout recovery, and supervisor overrides.
- Exclude sensitive authentication data.
- Integrity verification detects missing or inconsistent audit records.

Acceptance coverage uses Q9-01 through Q9-10.

### TQ10 — Release, Upgrade and Backward Compatibility

- Versioned database schema and migration history.
- Migration owned by Operational Database Access Boundary.
- Verified backup before upgrade.
- Use atomic migrations where possible.
- Document recovery strategy for non-transactional migrations.
- Compatibility gate between executable and schema.
- Old executable cannot write to newer schema.
- Verify schema, indexes, triggers, FKs, ledger, and stock after migration.
- Verify SQLite security controls in Debug and distributable Release builds.
- Preserve upgrade/recovery evidence.

Acceptance coverage uses Q10-01 through Q10-10.

## Account and settlement mechanics

1. **D1.** Pin original payable G to original net line budgets using R1. Floor each G × line / total and distribute remaining paise by descending exact remainder, ties by ascending original SaleItemId. Use checked long amounts, scaled original quantities and exact rational intermediates, never float or double. Round the sum of budget × cumulative returned fraction half away from zero. Subtract previous approved consumption once across the invoice. Final eligible quantity gets the exact remaining paise. Reject invalid quantities, overflow and excess without clamping. Record excess entitlement as a reconciliation error. Thirds of 10000 give 3333, 3334, 3333.
2. **D2.** For each original line independently round cumulative CGST, SGST and IGST from their own snapshots half away from zero. Subtract prior approved component reversals. Cap by rejecting excess. Two one-paise components at half quantity reverse one each, then zero each. Preserve unknown evidence. Statutory credit-note eligibility requires separate verification.

- Remaining per credit = principal − actual repayment allocations − net reduction adjustments. Require positive repayment ≤ gross debt, exact receipt allocation, and nonnegative credits and wallet lots. No implicit wallet netting.
- Allocate approved F as O + U + W + X. O = min(F, open originating debt) first. U requires explicitly authorized other invoices. W issues wallet and X creates external obligations. A follow-up consumes remaining headroom once without repeating stock or tax. Preserve explicit classifications. A zero payout does not imply forfeiture.
- Eligible source = available + reserved + consumed. Allocation = reserved + consumed + released. Use applied external tender excluding change or actual allocation to this sale, never future receipts. Verified wallet applications can back compatible noncash only. Debt relief and wallet issuance create no cash. Reserve once, consume immediate account benefits together, and link each full payout confirmation to exactly matching consumption. Recognized legacy encumbrances never generate new payouts.
- Commit pending obligation and reservation, then record attempt before manual handoff. Failure retains reservation for authorized retry. Interrupted or unknown attempts freeze it until supervisor proof leads to confirmed or failed. Release unused backing only with evidenced authorized reallocation. Count confirmed cash once in the correct register. Preserve closed Z snapshots.
- Claim outstanding = claim − actual receipts − formal resolutions. Proposed matched recovery release moves consumed to released only against original consumption and actual receipt, bounded by both. Hold unmatched amounts unavailable. No second source or renewed entitlement.
- Example in paise. Sale 40000 includes 20000 cash and 20000 credit. Repayment allocation 500 leaves 19500 debt. First 20000 return relieves 19500 and reserves 500. Second reserves 20000. Total external capacity 20500. Full unpaid 49500 return clears that debt once. A funded 1800 wallet return after repayment leaves debt zero.
- Exchange return and replacement use distinct keys, shared exchange ID and unique roles. Recheck active status and tender on the sale. Failure preserves the return. For 100000 benefit and 30000 origin debt, residual is 70000 before settlement. An 80000 replacement needs independent payment. No automatic 20000 wallet issue.

### Activation and consistent reads

Unassessed → verified consistent, explained discrepancy or unresolved per balance. Reconcile principals against credit tenders, receipts against allocations, remaining amounts against adjustments, old cache against gross debt and legacy returns against available evidence. Preserve multiple credits per sale. Hold fractional paise, missing allocations, negative caches and unknown provenance for review. Correct explained differences only with supported append-only entries and reassess. Bind supervisor approval to immutable evidence, verifier and original balance identity with unique activation. Never fabricate wallet, historical tax, receipts or payouts.

One versioned position feeds overview, detail, POS, ledger, repayment, returns, dashboard, reports and exports. Show gross debt, total/unavailable/available wallet, informational debt less available wallet, outstanding payout, open recovery, actual recovery received, lifecycle, legacy status and completeness. Unknown propagates. Gross debt alone governs repayment. Customer.CreditBalance is a checked projection.

### Proposed persistence relationships

**Proposed record ownership.** Preserve existing int keys. Use long keys for new immutable records and restrictive FKs. Unique operation plus ordinal orders siblings. Separate projections from facts.

| Records | Dependencies and enforcement |
|---|---|
| RetailFinancialOperation | Unique command key, canonical request, policy, actor context and versions. Customer optional for walk-ins. One terminal success audit per operation holds generated result IDs. |
| SaleReturnValuationBasis → SaleReturnLineBudget | One immutable basis per sale, one budget per original line with quantity, discount and component evidence. |
| CustomerReturnSettlement | Many per operation and physical return. Filtered unique first approval per return. Follow-ups and linked signed compensation/replacement rows preserve consumption. |
| CustomerCreditAdjustment and CustomerStoreCreditMovement | Many per operation. Target specific credits and issue lots. Link applications to equal adjustments. Unique full compensation targets. |
| ReturnExternalPayout → ReturnExternalPayoutEvent | Many legs per settlement, many ordered events per leg, unique full confirmation per leg. |
| ReturnFundingAllocation → ReturnFundingAllocationEvent | Many sources to many destinations via immutable roots, each with exactly one source and destination. Unique event sequence per root. |
| PayoutRecoveryReceivable → PayoutRecoveryEvent | Claims reference confirmed events. Receipts and formal resolutions reference claims, with unique actual receipt identity. |

**Database enforcement.** Require keys, integer storage checks, valid signs per event, unique command outcomes, ordered event identities, restrictive references and immutable original amounts. Deny unguarded changes to derived balances, stock, counters and legacy sources too. Use permanent BEFORE triggers for inserts and protected updates, unconditional denial for immutable updates and deletes, and collision checks on every unique key before replacement. Cover old and new parent identities on updates. Enable and verify foreign_keys and recursive_triggers on each handle. A missing function must fail statement preparation or execution. Only an exact integer grant permits the requested row. NULL, errors and scope mismatches deny.

**Application enforcement.** Under the writer lock validate actor, status, references, versions, aggregate remaining budgets, batch quantities, reservations and dependency order. Reconcile the complete graph against immutable facts and one terminal outcome. Quarantine disagreements. Never update a snapshot to fix a discrepancy.

## Financial transaction and ownership

```mermaid
sequenceDiagram
 participant U as Command caller
 participant F as Financial Executor
 participant D as Private SQLite writer
 participant E as Inventory engine
 U->>F: Stable command key and intent
 F->>D: Open inactive and verify settings
 F->>D: Begin immediate and enlist sole context
 F->>D: Check replay and current facts
 F->>D: Scope finance and save sequence and parents
 F->>E: Supply owner resources for joint work
 E-->>F: Staged stock and movements
 F->>D: Save under separate row scopes
 F->>D: Seal success and reconcile
 F->>D: Revoke both then commit
 F->>D: Revoke again and dispose
 F-->>U: Committed result
```

The diagram covers a new joint command. Skip inventory for financial-only work. Prefer BEGIN IMMEDIATE for decision reads. Enlist EF once in the same provider transaction. Compare the canonical payload, policy and command identity before allocating numbers. Reauthorize disclosure on replay. Return an existing sealed result once, reject key conflicts and isolate incomplete graphs. Verify the pending change set before every owner save. Save the operation and required parents first, then dependent budgets or settlements, legs and allocations, then linked events, projections, movements and the terminal audit as dependencies require. Never rely on insertion order within an unverified EF batch.

## Inventory-only transaction

```mermaid
sequenceDiagram
 participant C as Inventory command
 participant I as Inventory Executor
 participant D as Private SQLite writer
 participant E as Inventory engine
 C->>I: Count or adjustment with identity
 I->>D: Verify inactive guards and begin writer
 I->>D: Check replay and read stock version
 I->>E: Supply context and transaction
 E-->>I: Stage quantity and movement pair
 I->>D: Arm inventory only and save
 I->>D: Reconcile and revoke before commit
 I->>D: Commit then revoke and retire
 I-->>C: Recorded result
```

Check opening and batch provenance, saleable versus damaged stock and the signed delta per product and location. A zero variance cannot create a fictitious quantity change. Apply the same rollback and uncertain outcome controls to inventory. Classify mixed procurement commands before routing them.

## SQLite lifecycle and threat limits

```mermaid
flowchart TD
 A[Fresh private nonpooled handle] --> B[Register inactive and verify]
 B --> C[Locked and authorized attempt]
 C --> D[Arm only required scopes]
 D --> E[Revoke before commit]
 E --> F[Verified inactive then commit]
 B --> X[Failure prevents posting]
 D --> X
 E --> X
 X --> Y[Rollback if open]
 Y --> Z[Revoke again and retire]
 F --> Z
```

Require explicit Pooling=False and Cache=Private. Reject ambiguous options. Bind the native callback to the physical handle with pinned lifetime and a fresh attempt identity. Compare transaction, phase, command, table, action and row against executor-owned state. A SQL argument cannot grant access. Register SQLITE_INNOCUOUS only after disclosure and side-effect review. Leave DETERMINISTIC and DIRECTONLY clear for the mutable trigger predicate. Keep trusted_schema OFF. Nonposting connections have no arming route. Use an inactive function where legitimate DML needs trigger compilation.

Revoke between stages and unconditionally in cleanup even on cancellation. Retire on registration or cleanup failure. A postcommit cleanup error cannot undo a commit. Resolve uncertain outcomes before presenting a result. Verify the expected schema against a trusted external manifest. A same-user process with file write access could change schema or supply its own predicate. Evaluate a separate Windows service identity and authenticated IPC if hostile local processes are in scope. Require explicit residual-risk disposition before release.

## Failure, concurrency and reconciliation

```mermaid
flowchart TD
 A[Command failure] --> B[Known precommit fault]
 B --> C[Rollback and retire]
 A --> D[Commit uncertain]
 D --> E[Fresh reader checks key and lineage]
 E --> F[Matching seal returns prior result]
 E --> G[Indeterminate or conflicting evidence]
 G --> H[Hold for reconciliation]
 E --> I[Verified noncommit and lineage after writer ends]
 C --> J[Check retry eligibility]
 I --> J
 J --> K[Authorized fresh attempt only]
```

Serialize local commands and enforce ordering across processes with the SQLite writer lock. Bound provider waits and the overall retry budget. Retry only classified transient contention after verified rollback or confirmed noncommit. Dispose readers and diagnose persistent LOCKED conditions. Show busy, stale version or pending verification separately. Disable duplicate submission across windows using the same stable request ID. Never authorize a retry from absence in an older restored lineage.

## Actor identity and audit

```mermaid
flowchart TD
 A[Trusted actor] --> S[Immutable identity and times]
 S --> M[Stock movement]
 S --> T[Terminal audit]
 K[Unique command key] --> T
 K --> O[Successful operation]
 O --> M
 O --> F[Financial facts]
 F --> U[Success evidence]
 U --> T
 R[Rejected intent without posting] --> T
```

Enforce service checks on trusted identity. Deny manual protected posting without a complete authenticated operator. A walk-in customer does not remove cashier requirements. Require refund approval for returns and follow-ups, explicit target invoices, permission and reason for unrelated debt, validated settlement for wallet issue and reviewed correction authority for changes. Separate payout creation, confirmation, failed retry, recovery opening, actual receipt and formal resolution. Unknown outcomes and legacy activation require supervisor evidence. Separate inventory, operational and lifecycle permissions. Inactive servicing requires specific authority plus underlying action rights.

Capture actor/context, UTC occurrence and recording times, reason, references, evidence, approver where required, original and compensating IDs, versions, amounts and result. Historical receipts use captured facts. Unknown historical balances remain unavailable.

**CR-01 rejection contract.** Validate deterministic denials before staging writes under the lock. Commit only keyed rejection evidence under a narrowly scoped audit permission using the same owner context. Capture attempted benefit, cap, prior consumption and reason. A unique outcome key excludes simultaneous success and rejection. Replay identical denials. If any financial stage fails, roll back the entire attempt. Never salvage its tracker. Record infrastructure diagnostics separately without claiming a durable rejection. Hold failed or uncertain audit outcomes for reconciliation. The accepted precommit crash gap requires independent reconciliation procedures.

## Operational access and release

```mermaid
flowchart TD
 A[Operational boundary] --> B[Consistent SQLite backup]
 B --> C[Verify manifest and integrity]
 C --> D[Protected retention]
 A --> E[Drain both executors and block opens]
 E --> F[Verified safety backup]
 F --> G[Stage and validate candidate before swap]
 F --> H[Versioned migration]
 G --> I[Verify data and security objects]
 H --> I
 I --> J[Verified evidence permits controlled reopening]
 I --> K[Failure stays offline for recovery]
```

Use a SQLite backup snapshot including committed WAL data. Verify digest, store identity, schema, migration IDs, UTC time and integrity before retention. Protect copies and recovery evidence separately. Drain all instances and close handles before replacement. Rebuild under exclusive operational control, recreate indexes and triggers after table renames and compare definitions, foreign key checks, ledger, seals, counters and stock before admitting writers. Preserve external recovery logs across file replacement. Block incompatible binaries at startup and prove denial independently with prior executables. Rehearse interrupted nontransactional upgrades on copies. Refuse lossy downgrade after activation. Prefer forward repair or controlled verified restoration with intervening command reconciliation.

## Clarified contracts

The following constraints resolve documentation ambiguities. Physical schemas, guard implementation and recovery tooling remain proposals. No CR adds an authority or changes any approved decision.

### CR-01 · Terminal outcome ownership

1. Authenticate and authorize the submitter. Bind one stable CommandId to one logical store. The following composite key is a proposed representation of the required single outcome identity. Across operations and attempts use the unique pair (StoreId, CommandId), never include outcome, command kind or attempt in uniqueness. Record canonical intent, kind, actor, targets, amounts, expected versions and applicable policy with the request. Store lineage is checked separately so restoring an older copy cannot make an old ID safe to reuse.
2. Open one fresh writer, bind one context and acquire one explicit write transaction before reading decisions. Recheck permissions. Compare intent and identity before disclosing an existing outcome. Equal replay returns the same committed result without new writes. Changed content conflicts. A changed business request needs a new key after the original is resolved.
3. Validate business rules under lock before allocating counters or staging changes. For a known denial allow only the executor to append rejection evidence, including key, canonical request reference, actor snapshots, versions, calculation inputs, attempted amount, cap, consumption, reason and timestamps. No operation graph, stock, allocations, projections, success audit or sequence change. The same executor saves, revokes and commits. Never open a second persistence owner.
4. Otherwise post the success graph and one success terminal record in that same attempt. Each stage checks allowed tracked entries. Treat a late unexpected denial or invariant failure after staging as an aborted attempt, roll back fully and require review. Never convert provider or storage faults to audited denials.
5. On ambiguous commit retire the writer, await transaction termination and reconcile from a fresh read of the authoritative store. Check the unique outcome, matching intent, lineage, audit and complete dependent graph or its absence for rejection. Return the committed outcome only after verification. Hold missing, partial, mismatched or unavailable evidence for reconciliation. Absence alone cannot authorize resubmission. Require verified noncommit, resolution of the original issue and authorized fresh retry. Never repeat an external handoff on database evidence alone.

**Proposed storage mechanism.** Use a single append-only terminal audit key with a constrained outcome discriminator. Success requires an operation reference and verified effects. Rejection forbids an operation reference. Separate unique indexes on two tables cannot by themselves enforce exclusivity. Restart hold storage and exact schema remain OUTSTANDING.

```mermaid
flowchart TD
 A[Authenticated typed request] --> B[One executor writer and context]
 B --> C[Check terminal key under lock]
 C --> D[Existing outcome replay or conflict]
 C --> E[New request validate before staging]
 E --> F[Denial evidence only]
 E --> G[Posting and success evidence]
 F --> H[Owner save and revoke]
 G --> H
 H --> I[Commit once]
 B --> J[Precommit fault rollback if open]
 H --> J
 I --> K[Unknown outcome retire and reconcile]
 I --> L[Known outcome revoke again and retire]
 J --> M[No terminal claim and retire]
 K --> N[Verified result or hold]
```

All exits revoke in cleanup, including read-only replay, fault and cancellation. The audit report gives the failure matrix.

### CR-02 · Attribution

A named customer is optional only for eligible sales. Customer identity and actor identity are independent. Require service-side authenticated Employee or Owner and action permissions for every manual protected operation. Recheck under lock and store all seven TQ4 fields immutably. Never accept a caller-supplied ID alone. Record authorizers separately. Automated commands require a genuine allowlisted process with a provisioned System identity. No synthetic user for missing history.

### CR-03 · Writer routing

General DI exposes no protected writer, raw posting connection, arming delegate or capability. Deny direct tracked changes, graph traversal, bulk and alternate writers independently of service checks. Only the owning executor constructs a private attempt, enlists its one context and controls every save, commit, rollback and disposal. Reject unrelated changes before saving. Sequence and audit helpers stage only. A retry recreates every resource. Combined commands borrow no second executor. See the audit report for the proposed per-producer routing.

### CR-04 · Movement history

Restrict ProductId and UserId parent removal. Preserve actor ID and immutable snapshot even after deactivation. Historical nulls remain explicitly unresolved. No cascade, SET NULL, silent backfill or replacement of original rows. Require a matching authorized signed movement for every stock delta and reconcile quantities by product and applicable batch. A correction references the original, reverses once and records the replacement atomically under the same owner. Reconcile pre-existing gaps before activation.

### CR-05 · Guard lifecycle

Each executor verifies explicit private cache, nonpooling, both inactive guard states and actual pragma values before command use. Only the financial owner can arm finance. Inventory-only operations cannot gain that capability. Joint scopes authorize only the required stock rows. Failure to disarm before commit forbids commit. Retire on any fault, including failed final cleanup after a known commit. Never return an armed handle. Verify the callback safety claim and runtime identity per distribution.

### CR-06 · Operational recovery

Exclude both classes of writers across all instances before upgrade or restore. Never arm posting capabilities for migration, maintenance, restore audit or seed. Verify a consistent safety snapshot before replacement, keep recovery state outside the replaceable file and distinguish pre-swap from post-swap errors. Unknown phase stays offline. Require compatibility, manifest, integrity, reconciliation and recovery evidence before release of the operational lock.

## V3.2 recovery and admission detail

These constraints clarify the six contracts. The mechanisms for durable admission, process isolation, migration and restore coordination below are proposals. None has implementation approval.

### CR-01 · Evidence after restart

One logical command has at most one committed terminal outcome. A stable identity follows the intent across attempts. Attempt number, outcome and restore generation never partition uniqueness. A retry is not a new sale. Compare canonical payload bytes under the recorded format version, including authenticated principal, command type, source IDs, normalized integer amounts, scaled quantities, allocations, authorizations, policy and expected versions. Preserve significant order and field presence. Exclude transport timestamps and changing attempt IDs. Reject unknown versions and conflicts. A digest alone cannot establish semantic equality. Reauthorize access before returning an existing outcome.

| Observed state | Permitted conclusion and action |
|---|---|
| Known business denial before commit | Validation failed. Only the single owner may save rejection evidence. No claim of durability yet. |
| Confirmed committed rejection | Verify matching sealed denial with no posting graph. Replay the original denial once per lookup without another write. |
| Confirmed committed success | Verify matching seal and complete reconciled graph. Return recorded result without repeating handoff. |
| Infrastructure or rejection-storage failure | Roll back if possible and retire. No false business rejection. Hold unresolved work and disclose unsuccessful logging. |
| Unknown commit or lost acknowledgement | Fence the intent and query a fresh authoritative reader after writer termination. Resolve either verified outcome or continue holding. |
| Missing, conflicting or incomplete evidence | No assumption of noncommit. Reconcile independently including later restores and external effects. Never rebuild a terminal fact from guesswork. |

**A · Discovery — OPEN.** A crash before terminal commit can leave no row. This accepted gap remains. An independently durable admission receipt before first execution could bind a client intent ID and canonical request reference to a command. V3.1 does not require an implemented receipt store. Without a discoverable intent, automatic restart recovery cannot be guaranteed.

**B · New-key evasion — OPEN.** A proposed cross-instance admission index holds unresolved client intent and immutable source references, including when a new key is presented. A hash of amount and customer cannot distinguish two legitimate purchases. Require review of possible duplicates and suspend affected submissions if the index is unavailable. Scope, collision review and the handling of disconnected clients need approval.

**C · Absence and lineage — OPEN.** Compare authoritative store ID, generation ancestry, backup watermark and highest independently witnessed command progress with the active store and successor records. A locally valid backup can predate acknowledged work. Detect divergent or missing generations and freeze affected posting. Even matching watermarks cannot prove absence of an unwitnessed tail. Require direct evidence of rollback or equivalent adjudicated proof.

**D · External evidence — OPEN.** Independently retain admission and unresolved holds, observed acknowledgements, restore and migration transitions, store lineage and checkpoints, asset and database manifests, operator approvals and external disbursement references. Protect integrity and access separately. An external witness cannot commit financial effects or serve as a second terminal owner. Define durable ordering, tamper detection, retention and failure handling before adoption.

**E · Retry gate.** Require the previous writer to have ended, independently verified noncommit on the current lineage, no contradictory seal or unreconciled financial, stock or external effect, reconciled audit failure, resolved intent hold, current permission and eligibility, unchanged key and canonical intent, and an authorized retry within budget. Recheck under the new lock on a fresh context, connection and transaction. A committed rejection replays. A materially corrected request requires separately authorized new intent after resolution. An unresolved payout remains subject to BP-04 regardless of database outcome.

### CR-02 · Trusted subjects

Walk-in and named customers describe whom the sale serves. Neither supplies authority. Authenticate both cashier and owner as humans, check action permission and session validity at entry and again under lock against a trusted revocation source. Reject expired, revoked or substituted sessions and ignore no mismatch between supplied and trusted identity. An owner has no automatic bypass. Check privileged approvers separately. An allowlisted automated job must bind a provisioned System actor to a permitted command and provenance. Operations credentials authorize maintenance alone. Freeze all seven TQ4 fields. Legacy gaps remain unknown. Session revocation ordering, job list, negative tests and immutable evidence are prerequisites.

### CR-03 · Routing before execution

Use the audit report's method inventory and proposed field classification together. Treat every OPEN field as denied pending a reviewed mapping. Inspect full tracked changes at each stage, including navigation changes, generated SQL and implied deletes. Protect projections even when ordinary fields on the same row are editable. A joint owner alone allocates protected numbers and commits audit and movements. A pure stock command has no financial authority. Ordinary identifiers never grant posting rights.

### CR-04 · Migration proposal

1. Fence all writers. Take and verify a recovery snapshot. Inventory FK actions, indexes, triggers, movement IDs, original references, timestamps, actors and signed quantities. Retain the source map independently.
2. **Confirmed historical fact** requires source evidence. **Explainable discrepancy** retains both source and explanation for reviewed compensation. **Unresolved historical evidence** includes absent actor, ambiguous reference or unknown opening. Never synthesize a user, System attribution, opening zero or balancing movement.
3. Compare source line, event identity, product, role and occurrence. Multiple lines can share one invoice. Preserve all originals and quarantine duplicate or conflicting references without automatic merging. Require trusted actor fields for new rows while preserving legacy null provenance. Restrict both parent relationships.
4. For each product and applicable lot, validate previous plus signed delta equals new, continuity from a verified opening, and closing sum against projections. Distinguish batch allocation from new stock. Require evidence before activating affected histories. Append linked reversal and replacement once, never change the original.
5. Under operational exclusion, rebuild with verified row parity and key identity. After final renames restore indexes, restrictive FKs, and permanent update, delete and insertion guards. Compare definitions and probe destructive paths. Interruptions follow CR-06. No migration is authorized.

### CR-05 · Callback contract

Verify Pooling=False, Cache=Private, trusted_schema=OFF, foreign_keys=ON and recursive_triggers=ON on each posting open. Deny unverified settings. Root callback state until deregistration or physical close and all in-flight calls end. Validate arity, exact SQLite types, bounds, operation identity and phase against executor-owned state. Return denial on malformed input, NULL or callback failure. Prevent reentrant writes and sensitive logging. Review SQLITE_INNOCUOUS independently. Mutable authority cannot be DETERMINISTIC and persistent triggers cannot use DIRECTONLY. A missing, unsafe or unregistrable function stops posting. Separate callbacks and physical retirement evidence are mandatory. ACLs do not isolate executables running as the same user. The audit report separates the nine evidence classes.

### CR-06 · Proposed restore state machine

The operational coordinator records a durable external intent before each irreversible step and observations after it. Include operation, actor, time, build, source and destination generation, validated file and asset digests, snapshot checkpoints, fence ownership, phase, errors and recovery approval. Never infer the completed phase solely from the last marker.

| State | Required evidence and transition |
|---|---|
| Restore not started | Authenticate operator, establish external attempt ID and acquire cross-process fence. Reject new instances and both executors. Drain transactions and close handles before advancing. |
| Safety backup created | Capture SQLite-consistent committed WAL state and assets. Validate integrity, schema, identity and high-water marks before staging. |
| Restore candidate prepared | Stage database and matching assets separately. Keep active generation intact. |
| Candidate validated | Confirm source provenance, schema compatibility, migrations, ledger, movement totals, FKs, security objects and asset manifest. Reject bad candidates before swap. |
| Database replacement started | Persist intent and expected generations externally before touching active paths. Interrupted replacement is unknown until inspected. |
| Replacement completed | Identify active canonical path, actual file identity, generation and asset set against both manifests. Record observed replacement before local audit changes the file digest. |
| Post-replacement audit pending | Record local operational audit and externally acknowledge it. Audit failure leaves the swap possible or established. Stay fenced and reconcile by restore ID. |
| Restore success verified | Confirm active database identity, lineage, post-audit state, complete asset generation, integrity and external evidence. Reconcile commands newer than the snapshot. |
| Restore failure verified | Record failed phase and independently established active generation. Failure does not identify which database is active. |
| Restore outcome unknown | Preserve both candidates and external evidence. Do not retry swap or report original data intact. |
| Recovery required | On missing evidence, mixed assets, unresolved audit or interrupted migration retain exclusion. Identify actual database and sidecars, repair or restore a verified matching set under review. Repeat verification. |
| Reopening authorized | Only after verified successful restoration or verified recovery of a coherent baseline, complete audit, command reconciliation, compatible clients and recorded release approval may the coordinator reopen both writers. |

A process-local lock or pool clear is insufficient. Require an exclusive cross-process maintenance lease with restart-persistent admission denial and independently enforced exclusion of old clients. Verify active state through a fresh controlled reader with no posting authority. Reconcile logical identity and recorded transformations after audit writes rather than relying on a pre-audit byte hash. Never combine old WAL sidecars with a new generation.

Rehearse on isolated copies with committed WAL rows, multiple instances, old binaries, process loss at each phase, missing external records and failed asset promotion. For transactional DDL verify rollback and prior manifest. For interrupted nontransactional steps retain failed copies and repair forward or restore under the same fence. Refuse history-destroying downgrade. External journal placement, old-client enforcement, asset cutover and recovery authority remain OPEN.

## Acceptance and prerequisites

Require every applicable case in the acceptance catalog, including independent process and packaged provider runs. Missing callback safety review, actor mapping, factory enforcement, migration rehearsal or Release identity blocks deployment. See readiness for the approval boundary. No current component is certified by these diagrams.
