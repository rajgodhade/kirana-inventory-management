# VyaparOS — Phase 19A Consolidated Technical Architecture v2

**READY WITH CONDITIONS** for technical review. Production factory enforcement remains blocked. Q1 Condition 1 remains conditional. Implementation is unauthorized.

## 1. Purpose and Scope

This document consolidates customer credit, Udhaar, returns, wallet, payouts, inventory integrity and SQLite ownership. The [v2 register](Phase19AConsolidatedDecisionRegisterV2.md) identifies approval boundaries. The current owner directive governs conflicts with historical proposals. Sections 4–5 and the durability boundary in §14 state approved requirements. Mechanisms below are proposed unless identified as observations. Approval of a requirement does not demonstrate enforcement.

## 2. Current Repository Baseline

Verified on dev at `8e0ea68934b640d1b0298a4a42127361bffd2096`. Initially seven untracked Phase19A source documents listed below and no tracked changes. Both v2 paths were absent. This review used files only. No application, test suite, EF tooling or database was run.

- Recounted 93 direct save calls in 35 production files, excluding the interface declaration. All 49 source hashes in the factory audit matched. The count includes ordinary CRUD. A shared tracker can flush unrelated staged changes.
- [Infrastructure DI](../src/Kirana.Infrastructure/DependencyInjection.cs#L25) still supplies Data Source alone, with a scoped concrete context and interface alias. The audit verified pooling enabled and cache Default on the inspected provider. [Design tooling](../src/Kirana.Infrastructure/Persistence/KiranaDbContextFactory.cs#L22) falls back to the store path without an override. [Backup](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs#L290) explicitly disables pooling on raw connections.
- [Sales](../src/Kirana.Application/Billing/SaleService.cs#L374), [repayments](../src/Kirana.Application/Customers/CustomerCreditService.cs#L102) and [returns](../src/Kirana.Application/Returns/SalesReturnService.cs#L268) still save through general EF. Store credit directly subtracts cached debt at return line 260. No exclusive executor or production predicate registration was found. Debug application manifests were present. Distributable identity remains unverified.

## 3. Source Documents and Evidence Register

| Current file | Authority and use |
|---|---|
| [Business Policy v1.1](Phase19ABusinessPolicy.md) | D1–D10 and accounting invariants |
| [Decision Register](Phase19ADecisionRegister.md) | Approved policy mapping and previous open details |
| [Technical Design v1.2](Phase19ATechnicalDesign.md) | T1–T12 proposed records, commands and lifecycle |
| [Implementation Readiness](Phase19AImplementationReadiness.md) | Planned scenarios A1–X4 including F1–F5, not execution evidence |
| [SQLite Financial Integrity Review](Phase19AQ1SQLiteFinancialIntegrityReview.md) | Q1 proposed insertion order, terminal seal, savepoint, retry and recovery |
| [Provider Evidence](Phase19AQ1Condition1ProviderEvidence.md) | Reported Debug experiments and pooled leak, conditional |
| [Factory Enforcement Audit](Phase19AQ1Condition1FactoryEnforcementAudit.md) | Source inventory, A1–A10 architecture checks and blocked production enforcement |

Supporting references include [stock counting](PhysicalStockCounting.md), [inventory adjustments](InventoryAdjustments.md) and [cash register](CashRegister.md). Original documents remain historical records. V2 resolves prior open questions only where the owner supplied decisions or the proposed resolution is marked for review.

## 4. Approved Business Policy Decisions

All amounts below are INR paise unless marked ₹. Preserve historical invoices, discounts, receipts, approvals, valuations and audit facts.

1. **D1.** Pin original payable G to original net line budgets using R1. Floor each G × line / total and distribute remaining paise by descending exact remainder, ties by ascending original SaleItemId. Use checked long amounts, scaled original quantities and exact rational intermediates, never float or double. Round the sum of budget × cumulative returned fraction half away from zero. Subtract previous approved consumption once across the invoice. Final eligible quantity gets the exact remaining paise. Reject invalid quantities, overflow and excess without clamping. Record excess entitlement as a reconciliation error. Thirds of 10000 give 3333, 3334, 3333.
2. **D2.** For each original line independently round cumulative CGST, SGST and IGST from their own snapshots half away from zero. Subtract prior approved component reversals. Cap by rejecting excess. Two one-paise components at half quantity reverse one each, then zero each. Preserve unknown evidence. Statutory credit-note eligibility requires separate verification.
3. **D3.** Manual external confirmation covers exactly one entire leg. Confirming 30000 cash of a 50000 split leaves the separate 20000 UPI leg pending.
4. **D4.** Only definitive failure permits authorized retry. Unknown outcome freezes reservation and retry until evidenced supervisor verification proves payment or nonpayment.
5. **D5.** Preserve originals. Require reviewed entry-level compensation with reasons and applicable approval. Never auto-reverse dependencies or a whole operation.
6. **D6.** Confirmed payout stays immutable. Separate recovery owed from actual evidenced money received. Outstanding claims stay visible until settled or formally resolved. Expected recovery and noncash closure restore no funding.
7. **D7.** Wallet use requires the same Customer ID. No transfer. Any separate cross-customer debt process needs explicit authority and is outside this design.
8. **D8.** Allow deactivation with balances or unresolved items. Block all new sales and credit. Preserve controlled existing collections, payouts and recoveries. Neither status change settles funds.
9. **D9.** Verify each legacy balance individually with provenance and supervisor approval. Prevent duplicate activation. Insufficient evidence stays unresolved, never zero.
10. **D10.** Exchange links an independently committed return and a separately invoiced and settled sale. No silent netting or automatic undo of the return.

## 5. Approved Technical Architecture Decisions

| ID | Binding boundary |
|---|---|
| A | Every quantity change requires an authorized immutable movement. Reversal and new correction movement preserve originals. Inventory authority is distinct. Joint financial and stock effects commit together. |
| B | Executor owns financial sequences and success audit in the same transaction as the posting. No unrelated tracker flush. General audit stays separate. |
| C | Dedicated operational database boundary for startup, migrations, backup, restore and maintenance. Least privilege, no posting authority. |
| D | Ordinary DI context may serve CRUD only within its permitted scope. Protected writes require typed commands. EF interception alone is insufficient. |
| E | Only the Financial Command Executor owns the private connection, posting guard, transaction, postings, counters, audit, revocation, retries and cleanup. No exposed token, writable context delegate, static or AsyncLocal authority. |

## 6. Layered Architecture and Component Responsibilities

Domain owns exact calculations and invariants. Application defines typed commands, permission rules, inventory planning and consistent reads. Infrastructure implements EF mappings, execution and database boundaries. WinUI submits stable requests and displays outcomes. It receives no armable capability.

```mermaid
flowchart TD
 UI[WinUI] --> C[Typed commands]
 C --> F[Financial Command Executor]
 C --> I[Inventory command handler]
 F -->|Request validated stock plan| I
 F --> T[Private joint transaction]
 I -->|Stock only| S[Inventory transaction]
 UI --> G[General DI CRUD and reads]
 O[Operational database boundary] --> DB[(SQLite)]
 T --> DB
 S --> DB
 G --> DB
```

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

## 7. Financial Command Execution Lifecycle

```mermaid
sequenceDiagram
 participant U as Authorized caller
 participant E as Financial executor
 participant I as Inventory handler
 participant D as SQLite
 U->>E: Typed request and stable key
 E->>D: Private open and immediate transaction
 E->>D: Replay lookup and authoritative reads
 alt Existing matching result
 E-->>U: Return original after cleanup
 else New valid command
 E->>I: Validate required inventory effects
 I-->>E: Scoped movement plan
 E->>D: Operation, counters, parent and child rows
 E->>D: Stock and financial effects, versions and terminal audit
 E->>E: Revoke capabilities
 E->>D: Commit once
 E-->>U: Known committed result after cleanup
 end
```

Authorize before replay disclosure. Recheck permissions inside the writer transaction. Create a financial savepoint before mutation. Plan before staging. Flush only applicable dependency groups from §6. Obtain EF-generated keys after parent saves. Save sale then lines and tenders or receipt then allocations. Pin basis before return lines. Save settlement before adjustments, issues and legs. Save outcome or recovery evidence before dependent funding events. Verify aggregate invariants and versions before sealing. Intermediate saves never commit separately. Failures follow §§13–14.

## 8. Inventory Command and Stock Movement Lifecycle

Reuse [StockMovement](../src/Kirana.Domain/Entities/StockMovement.cs) with immutable origin, actor context, reason, timestamp, scaled signed delta, before/after, product, relevant batch and unique command-line identity. Add reversal and corrected-source references. Existing [configuration](../src/Kirana.Infrastructure/Persistence/Configurations/StockMovementConfiguration.cs) cascades product deletion and nulls deleted user references. Replace destructive relationships with restrictive history protection and retained actor evidence. The entity comment alone offers no enforcement.

```mermaid
sequenceDiagram
 participant C as Command owner
 participant I as Inventory authority
 participant D as SQLite
 C->>D: Begin or reuse owner transaction
 C->>I: Source, quantities and permissions
 I->>D: Read live stock and batches in owner transaction
 I->>I: Verify origin, deltas and versions
 I->>D: Append movements and update projections
 I-->>C: Reconciled movement identities
 C->>D: Commit all effects or roll back all
```

Proposed inventory handler validates independently and supplies only a bounded movement plan. The internal inventory writer applies it on the owning connection with a separate inventory predicate. No financial token passes to inventory. Stock-only commands own their own inventory transaction with no financial authority. Joint commands use the executor's single tracker and transaction, never a nested commit.

| Source | Movement and required reconciliation |
|---|---|
| ProductService / ProductImportService | Opening stock backed by positive movement for nonzero opening |
| PurchaseService / PurchaseReturnService | Purchase increases and purchase return decreases with matching batch effects |
| SaleService / SalesReturnService | Sale decreases and customer return increases on original line references |
| Damaged return | Linked return increase then damaged write-off decrease as in current return service. Net sellable change zero, both movements retained. |
| InventoryService / InventoryAdjustmentService | Explicit authorized adjustment. No generic quantity overwrite. |
| StockCountService | Recalculate variance against live stock at finalization. Zero variance creates no change. |

Require previous + delta = new, continuous product and batch history and exact projection change equal to movements. Prevent double counting batch breakdowns. Deny direct changes without a matching plan, including bulk writes and deletes. Correction appends linked inverse then corrected movement against current state. Preserve original rows. Verify legacy gaps separately.

## 9. Financial Sequence and Audit Ownership

[EfSequenceGenerator](../src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs#L33) and [EfAuditLogger](../src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs#L29) independently save the whole scoped tracker today. Replace financial use with attempt-only stages. Allocate invoice, credit receipt and return numbers under writer lock. Seal success with unique command key, operation FK, generated IDs, captured before/after and result version. This resolves the T2 generated-ID cycle without updating the immutable parent. Fail any stage and roll back counters, movements, projections, postings and success audit. General logging, restore notices and print requests have no rights to financial seals or reserved counters.

## 10. SQLite Connection and Posting Guard Architecture

The provider report documents Microsoft.Data.Sqlite 10.0.10, SQLitePCLRaw 3.0.5 and SQLite 3.53.4 from Debug. A pooled handle retained an armed callback and accepted a stale write. Nine isolated nonpooling lifecycle cases passed. Neither observation proves release compatibility or application enforcement.

Proposed private factory requires explicit Pooling=False, Cache=Private and a validated existing database path. Verify actual options, FK and recursive triggers ON, trusted_schema OFF, schema manifest and durability settings. Register inactive per physical open. The isolated raw callback used INNOCUOUS without DETERMINISTIC or DIRECTONLY. Review disclosure risk before asserting innocuousness. Missing or unsafe registration must fail closed.

Permanent BEFORE guards check exact command, phase, row scope and values with null-safe denial. Protect inserts, immutable columns, alternate-key collisions, REPLACE, UPSERT, cascades and raw DML. Limit projection updates by version. Forbid changes to posted facts. Cross-row conservation requires transaction validation. File owners able to rewrite schema or replace functions exceed this protection.

## 11. Operational Database Access Boundary

```mermaid
flowchart LR
 A[Startup and tools] --> B[Task-specific operational access]
 B --> M[Version check, migration and seed]
 B --> V[Verified backup or offline restore]
 B --> H[Diagnostics and maintenance]
 M --> D[(SQLite)]
 V --> D
 H --> D
```

Gate startup before existing App.OnLaunched migration. Allow only approved schema versions and scoped seed tasks. Require explicit validated tooling target. Drain users before privileged work. Backup metadata, restore audit, integrity reads, VACUUM and ANALYZE need separate task rights. Operational paths never arm financial predicates. Schema changes and file swaps require deployment controls outside trigger enforcement.

## 12. General DI DbContext Restrictions

Keep ordinary catalog, preferences and unrelated CRUD isolated. Remove protected sets from generic mutation contracts and enforce database guards even for alternate contexts, direct SQL and bulk APIs. Restrict sequence keys, audit kinds and inventory columns. Never inject the executor's writable context into a UI, helper or background scope. Service lifetime alone cannot prevent accidental tracker flushes.

## 13. Transaction, Idempotency, Retry and Unknown Commit Handling

Acquire the SQLite writer slot before economic reads using a non-deferred transaction and EF UseTransaction on the same connection. Compare canonical payload and unique key before stale-version rejection. Matching replay returns the sealed result, changed payload conflicts. Compare-and-swap affected customer, invoice including walk-in, payout and inventory versions. Reserve entitlement and funding only under lock.

Revoke before commit and on exceptions before rollback. Revoke again unconditionally in finally. Use nested noncancelable cleanup for tracker, transaction and physical handle. After confirmed rollback retry transient contention only with a fresh attempt and stable key. Q1's candidate limits are three attempts within a five-second scheduling budget counting provider waits. Persistent lock or integrity errors require diagnosis. Never retry a human payment.

```mermaid
flowchart TD
 F[Failure] --> K{Commit outcome known?}
 K -->|No| L[Retire attempt and serialize fresh lookup]
 L -->|Matching seal| S[Return recorded outcome]
 L -->|Uncertain or changed lineage| H[Hold and reconcile]
 L -->|Proved absent| R{Safe local retry?}
 K -->|Rolled back| R
 K -->|Committed| S
 R -->|Transient within budget| N[New attempt, same key]
 R -->|No| H
```

## 14. Rejection Audit Durability Boundary

**Approved.** Durability is mandatory after rejection-audit commit. The precommit crash gap is accepted. A failed rejection audit cannot lead to posting. Require reconciliation before resubmission.

**Proposed refinement of T8.** For deterministic excess entitlement, roll back financial work to the savepoint, discard tracked changes and revoke posting rights. Retain the writer lock. Use an audit-only context with the same transaction for the keyed rejection, attempted amount, cap, consumption, actor, reason and evidence. Commit only rejection evidence. Unique terminal keys exclude success plus rejection. Replay identical rejection without duplicate logging. This avoids T8's separate-transaction race. Infrastructure failures require full rollback. On failed or ambiguous rejection logging, disclose uncertainty and hold for reconciliation. A crash before commit can leave no record. Absence alone cannot establish that an earlier rejection was reconciled.

## 15. Migration, Backup, Restore and Recovery

Rehearse additive migration on isolated consistent SQLite backups. Use BackupDatabase with committed WAL state, never a lone active main-file copy. Validate archive, staged database and restored result with integrity_check, empty foreign_key_check, expected migration IDs, row counts, ledger totals and replay state. Inventory schema SQL, indexes including partial predicates, FK actions, views, triggers and sequence high-water marks. In exclusive maintenance remove affected guards and views only during controlled rebuild, preserve identifiers and exact original values, recreate keys and indexes then views and triggers. Verify enforcement per connection and test positive and negative writes before reopening.

Require a verified safety backup, closed handles and offline swap. Clearing pools alone is insufficient. Verify restore audit, pending payments and external events since the snapshot. Reject old writers after activation. Rehearse downgrade only before new facts exist. After activation prefer forward repair or controlled recovery with reconciliation. Do not drop posted ledgers.

## 16. Authorization and Supervisor Controls

Enforce service checks on trusted identity. Preserve permitted anonymous ordinary billing without extending elevated actions. Require refund approval for returns and follow-ups, explicit target invoices, permission and reason for unrelated debt, validated settlement for wallet issue and reviewed correction authority for changes. Separate payout creation, confirmation, failed retry, recovery opening, actual receipt and formal resolution. Unknown outcomes and legacy activation require supervisor evidence. Separate inventory, operational and lifecycle permissions. Inactive servicing requires specific authority plus underlying action rights.

Capture actor/context, UTC occurrence and recording times, reason, references, evidence, approver where required, original and compensating IDs, versions, amounts and result. Historical receipts use captured facts. Unknown historical balances remain unavailable.

## 17. Legacy Balance Activation

Unassessed → verified consistent, explained discrepancy or unresolved per balance. Reconcile principals against credit tenders, receipts against allocations, remaining amounts against adjustments, old cache against gross debt and legacy returns against available evidence. Preserve multiple credits per sale. Hold fractional paise, missing allocations, negative caches and unknown provenance for review. Correct explained differences only with supported append-only entries and reassess. Bind supervisor approval to immutable evidence, verifier and original balance identity with unique activation. Never fabricate wallet, historical tax, receipts or payouts.

One versioned position feeds overview, detail, POS, ledger, repayment, returns, dashboard, reports and exports. Show gross debt, total/unavailable/available wallet, informational debt less available wallet, outstanding payout, open recovery, actual recovery received, lifecycle, legacy status and completeness. Unknown propagates. Gross debt alone governs repayment. Customer.CreditBalance is a checked projection.

## 18. Exchange and Return Workflows

- Remaining per credit = principal − actual repayment allocations − net reduction adjustments. Require positive repayment ≤ gross debt, exact receipt allocation, and nonnegative credits and wallet lots. No implicit wallet netting.
- Allocate approved F as O + U + W + X. O = min(F, open originating debt) first. U requires explicitly authorized other invoices. W issues wallet and X creates external obligations. A follow-up consumes remaining headroom once without repeating stock or tax. Preserve explicit classifications. A zero payout does not imply forfeiture.
- Eligible source = available + reserved + consumed. Allocation = reserved + consumed + released. Use applied external tender excluding change or actual allocation to this sale, never future receipts. Verified wallet applications can back compatible noncash only. Debt relief and wallet issuance create no cash. Reserve once, consume immediate account benefits together, and link each full payout confirmation to exactly matching consumption. Recognized legacy encumbrances never generate new payouts.
- Commit pending obligation and reservation, then record attempt before manual handoff. Failure retains reservation for authorized retry. Interrupted or unknown attempts freeze it until supervisor proof leads to confirmed or failed. Release unused backing only with evidenced authorized reallocation. Count confirmed cash once in the correct register. Preserve closed Z snapshots.
- Claim outstanding = claim − actual receipts − formal resolutions. Proposed matched recovery release moves consumed to released only against original consumption and actual receipt, bounded by both. Hold unmatched amounts unavailable. No second source or renewed entitlement.
- Example in paise. Sale 40000 includes 20000 cash and 20000 credit. Repayment allocation 500 leaves 19500 debt. First 20000 return relieves 19500 and reserves 500. Second reserves 20000. Total external capacity 20500. Full unpaid 49500 return clears that debt once. A funded 1800 wallet return after repayment leaves debt zero.
- Exchange return and replacement use distinct keys, shared exchange ID and unique roles. Recheck active status and tender on the sale. Failure preserves the return. For 100000 benefit and 30000 origin debt, residual is 70000 before settlement. An 80000 replacement needs independent payment. No automatic 20000 wallet issue.

## 19. Failure Scenarios and Recovery Matrix

| Failure | Required result |
|---|---|
| Invalid amount, entitlement or evidence | No posting. Record excess per §14. Keep unknown evidence visible. |
| Counter, trigger, stock, intermediate save or success audit failure | Roll back entire command, revoke and discard tracker. |
| Busy writer, cancellation or process death | Bound retries, clean up and check durable outcome before repeating. |
| Lost acknowledgement or missing terminal seal | Fresh lookup. Hold conflicting, incomplete or stale restored history. |
| Partial payment observed or unknown handoff | No partial confirmation. Preserve reservation and escalate for evidence. |
| Consumed wallet or dependent repayment | Block simple reversal. Review each compensating entry. |
| Failed replacement sale | Preserve return and link. Check sale key before retry. |
| Failed rebuild or restore | Keep offline, verify actual file state and recover from consistent evidence. |

## 20. Integration and Architecture Test Requirements

Status describes present evidence. FAIL marks an observed incompatible path. CONDITIONAL means limited or pending proof. No new runtime tests were executed.

| ID | Expected behavior | Existing evidence | Class | Outstanding test | Status |
|---|---|---|---|---|---|
| V01 | Explicit private nonpooled writer | DI omits both | Source | Inspect effective options on every open and reject implicit settings | FAIL |
| V02 | Typed commands only | Three general EF paths | Source | Q1-06 direct EF, SQL, bulk, alternate context, UPSERT, REPLACE and cascade probes | FAIL |
| V03 | Only executor arms predicate | Debug callback worked, pooled token leaked | Isolated | Q1-07 test trust flags, stale borrowers, malicious callback input and concurrent handles | CONDITIONAL |
| V04 | Single connection, tracker and transaction | No shared executor | Source | Trace native handle and EF enlistment including all helper saves | FAIL |
| V05 | Counter and terminal audit atomic | Independent saves | Source | Fail each save and commit, verify no partial facts or counter drift | FAIL |
| V06 | Every quantity movement immutable | Movement paths exist, FK cascade remains | Source | All eight categories, batches, zero variance, reversal pair, deletion and joint rollback | FAIL |
| V07 | Fresh retries and complete revocation | Nine isolated paths passed | Isolated | Force cancellation during waits, cleanup faults and retry identity checks in application | CONDITIONAL |
| V08 | Operational isolation | Startup and maintenance share DI | Source | Trace migration, seed, backup, restore audit, maintenance and design tooling | FAIL |
| V09 | Old writers denied | Synthetic guards only | Isolated | Q1-06 run prior executable and SQL against isolated upgraded copy | CONDITIONAL |
| V10 | Serialize overlapping commands | Planned only | Design | Race POS, repayment, final-unit return, wallet and count adjustment | CONDITIONAL |
| V11 | Lost acknowledgement recovers once | Q1 protocol | Design | Kill before and after commit, replay and restore older lineage | CONDITIONAL |
| V12 | Release identity and compatibility | Debug only | Artifact gap | Hash actual distribution, manifest and loaded modules, rerun Q1-06/07 | CONDITIONAL |
| V13 | Durable rejection after commit | Accepted boundary | Policy | Inject storage failure and pre/post-commit crashes, verify hold and deduplication | CONDITIONAL |
| V14 | Exact D1–D10 outcomes | Readiness scenarios | Policy | Execute A1–X4, including component midpoints, full-leg duplicates, inactive service and failed exchanges | CONDITIONAL |
| V15 | Safe migration and recovery | Backup helper and proposed checks | Source/design | Up/down/up, interrupted rebuild, WAL backup, FK and trigger parity, postactivation downgrade refusal | CONDITIONAL |

## 21. Outstanding Technical Questions

- **Q1.** Prove actual provider flags, callback disclosure safety, writer routing, inventory predicate coordination, save ordering, timeouts, trigger preservation and production cleanup. Decide how unresolved rejection attempts are held across restart within the accepted gap.
- **Q2.** Specify channel exceptions, short-payment evidence, closed-register late confirmation and multi-source recovery matching.
- **Q3.** Map local permissions, retention, shared inventory writers, exceptional classifications and wallet tender paths. No cross-customer wallet transfer.
- **Q4.** Verify statutory credit-note and reporting requirements separately, including incomplete historical component evidence.

## 22. Implementation Readiness Assessment

**READY WITH CONDITIONS** for technical review only. The approved boundaries are consolidated. Factory enforcement remains blocked because general writers still bypass it. Q1-06 and Q1-07 remain open because isolated provider tests cannot demonstrate real EF, old-client and lifecycle behavior. Without release identity the delivered provider cannot be certified. No implementation permission follows.

After separate authorization, sequence the work through schema and exact money, executor and operational isolation, sales and repayments, returns and funding, corrections and exchange, unified readers, then reconciliation and release audit. Establish stock enforcement before enabling joint postings. Do not activate until V01–V15 have applicable passing evidence and the open decisions are dispositioned.

## 23. Decision Register and Approval Status

[Consolidated Decision Register v2](Phase19AConsolidatedDecisionRegisterV2.md) separates mandatory business and architecture rules from candidate mechanisms, evidence and remaining decisions. Earlier readiness and conditional findings describe different scopes. None is a production sign-off.
