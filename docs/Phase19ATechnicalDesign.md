# Phase 19A Technical Design v1.2

Proposed for technical approval. The [business policy](Phase19ABusinessPolicy.md) governs. See the [register](Phase19ADecisionRegister.md) and [readiness checklist](Phase19AImplementationReadiness.md). Amounts are INR paise.

## T1 — Baseline and changes

At dev 8e0ea68934b640d1b0298a4a42127361bffd2096 the existing Domain, Application, Infrastructure and WinUI layers remain the boundaries. No new runtime behavior is described as deployed.

- [SalesReturnService.ProcessReturnAsync](../src/Kirana.Application/Returns/SalesReturnService.cs) stages stock before final refund validation and subtracts store credit from the customer cache. ResolveRefundAmount uses current goods value.
- [CustomerCreditService](../src/Kirana.Application/Customers/CustomerCreditService.cs) uses remaining credits for overview and repayment, permits a one-paise excess and omits return adjustments from ledger history. [SaleService](../src/Kirana.Application/Billing/SaleService.cs) allows two paise of tender mismatch. Neither tolerance can establish funding.
- [CustomerService](../src/Kirana.Application/Customers/CustomerService.cs) blocks deactivation for positive cached debt. [CustomerReceiptService](../src/Kirana.Application/Printing/CustomerReceiptService.cs) reads current balances. [CashRegisterService](../src/Kirana.Application/CashRegisters/CashRegisterService.cs) counts cash by scalar return method.
- [GstCalculationService](../src/Kirana.Application/Taxation/GstCalculationService.cs) captures discounted net line amounts and separate invoice rounding. [SalesReportService](../src/Kirana.Application/Reports/SalesReportService.cs) prorates return aggregates. Preserve historical report populations while replacing new return arithmetic.

History retained in the prior discussion covers Stage 1 investigation, Stage 2 design, 19A-0 policy freeze, 0.2 interactive evidence, 0.3 alternatives and designs v1.0–1.1. The 20 December 2026 isolated WinUI findings map to F1–F4 in the checklist. No earlier Phase 19A repository document was found. This revision retains v1.1's allocation events and multi-row commands. D2 replaces aggregate GST splitting, D3 removes partial confirmation, D5 excludes automatic dependency repair, D6 adds recovery, D8 supersedes balance-based deactivation blocks and D10 separates exchange commits.

## T2 — Records, keys and invariants

EF maps named navigations explicitly, including each self-reference. Existing keys and matching FKs stay int. New keys and their FKs are long INTEGER on a separate financial base. All new financial FKs restrict deletion. Index every FK. Fields below are required unless optional by kind or marked ?. Use checked long paise, stable checked codes, UTC times, exact integer type/sign checks and no floating-point fallback. Ledger facts are immutable. Child records inherit creator, evidence and policy from their operation. Use unique (operation, ordinal) for ordered siblings in each table.

| Record | Ownership, persistence and constraints |
|---|---|
| RetailFinancialOperation | Unique canonical GUID command key, kind, canonical request and result with schema versions, policy versions, timestamp, actor context, evidence, optional customer, actor and approver FKs, source/correction references, before/after snapshots with completeness. Unique filtered (customer, version after). Optional exchange ID and role, unique pair when present. |
| CustomerReturnSettlement | Operation 1 to many, existing SalesReturn 1 to many, one basis per row. Initial, follow-up, compensation or replacement. Record classification, signed effect, approval root and corrected row where applicable, goods, cumulative cap, prior consumption, entitlement delta, F/O/U/W/X magnitudes. One initial per return via filtered unique index. Check F = O + U + W + X with bounded operands. |
| CustomerCreditAdjustment | Many per operation and credit, optional settlement and wallet application. Positive amount, purpose, reduce/restore direction, unique optional full compensation target. Several credits may belong to one sale. |
| CustomerStoreCreditMovement | Many per customer and operation, optional settlement. Signed nonzero delta, kind, optional issue-lot self FK and unique full reversal target. Applications reference original lot. Index customer/lot and posting order. |
| ReturnFundingAllocation | Immutable positive amount per source/destination pair and creation operation, provenance class and optional settlement. Exactly one source and destination by explicit null-count checks in T4. Allow many allocations on both sides. |
| ReturnFundingAllocationEvent | Many per allocation and operation. Unique (allocation, sequence), positive amount, transition, related event and applicable payout-event or compensation FK. |
| ReturnExternalPayout | Many per settlement. Unique (settlement, leg number), positive amount, channel, recipient evidence, optional predecessor. State/version are projections. Index outstanding work by state/date. |
| ReturnExternalPayoutEvent | Many per leg and operation. Unique (leg, sequence), filtered unique leg for Confirmed. Kind, occurrence and recording times, evidence, related attempt, reference and register as applicable. Confirmation amount must equal leg in transaction. |
| SaleReturnValuationBasis | One immutable basis per sale via unique sale FK. Creating operation, policy versions, original payable, line sum, signed round-off, tax evidence status and original jurisdiction. |
| SaleReturnLineBudget | Many per basis, unique original SaleItem FK. Original scaled quantity, scale, unit, budget, line total, rank, rate, discount and taxable snapshots, GST and nullable component evidence. Missing bill-discount breakdown stays null. |
| PayoutRecoveryReceivable | New. Many claims per confirmed event, each with creating operation, positive amount, external claim reference, evidence and reason. Unique (confirmation, claim reference). Aggregate claims bounded by confirmed amount. |
| PayoutRecoveryEvent | New. Many per claim, unique (claim, sequence). Operation, kind Received or FormalResolution, positive amount, evidence, reference, occurrence time and applicable channel/register. Received has unique receipt identity. Resolution never counts as receipt. |

Separate claim and event records let one payout retain payment history, open claims and evidenced receipts without confusing them with Udhaar. Exchange needs only indexed operation references. Replacement operation references the committed return operation. No synthetic exchange tender.

Existing Sale, CreditPayment and SalesReturn each gain a nullable unique creator-operation FK for new postings. Preserve Sale → items/payments, Customer → credits/receipts, receipt → allocations → credits and return → items → sale items. New return lines link budgets and capture prior/after quantities, taxable and independent component deltas, evidence status and rounding bridge. New receipts capture immutable rendered facts and allocation remaining-after. Customer stores lifecycle, version and nullable verified projections. Sale stores a separate return version. Legacy assessment evidence belongs to immutable review operations with customer, balance identity, original amount, provenance, verifier, status and evidence version. Activation references the verified review and supervisor. Filtered unique (customer, opening balance identity) on activation operations prevents repeat activation even with a new command key.

## T3 — Calculation and posting contracts

Domain calculators use exact rational arithmetic with BigInteger intermediates and checked long outputs. Convert decimal amounts only if multiplying by 100 gives an exact in-range integer. Scale original quantities exactly using original unit rules, including thousandths where supported. Reject invalid precision, overflow, zero denominators and excess quantities grouped by original line.

1. Pin R1 once. For payable G and original discounted line totals L, floor G × Lᵢ / sum(L). Distribute residual paise by descending exact remainder then ascending SaleItemId. Zero lines get zero. All-zero lines require zero payable. Verify sum of budgets equals G. Never reprice or guess historical discounts.
2. Round the sum of budget × cumulative returned quantity / sold quantity once, half away from zero. For magnitude n/d use floor((2n+d)/(2d)) then restore sign. Subtract previous approved consumption once across all returns and follow-ups. Reject negative headroom or excess requests with reconciliation error per T8. At full quantity cap equals G.
3. For each original line and each original CGST, SGST and IGST snapshot separately, apply the same rational rounding to component × cumulative fraction and subtract prior approved component reversals. Check cumulative bounds and final exact exhaustion. Do not split rounded total GST or force one component to absorb differences. Show any interim difference from prorated goods as a rounding bridge. Missing component evidence stays unknown even if aggregate GST exists. Statutory treatment requires separate verification.
4. Calculate O from full F before residual preferences. Require explicit permission, reason, invoice IDs and exact allocations for U. Verify sum of children equals each component. Only initial/follow-up approvals consume entitlement. Follow-up references the original return and posts no goods, stock or tax. Reject incompatible requested breakdowns.
5. PostCreditSale validates active customer and exact tender equality. PostRepayment validates real channel and 0 < payment ≤ gross debt, applies FIFO by date then ID, and requires receipt = sum of allocations. Remaining per credit = principal − actual allocations − net reduction adjustments. Validate every credit ≥ 0 and gross debt = sum of remaining.
6. ApplyWallet validates exact customer ID on every lot and invoice, sufficient lot and total availability, and equal wallet debit and target credit adjustments for debt use. No implicit netting or customer transfer. Separate cross-customer allocation is outside this design.

## T4 — Funding ledger

Eligible funding = available + reserved + consumed per source. Allocation amount = reserved + consumed + released per allocation. All terms nonnegative. Enforce across rows under T8.

- Exactly one source FK to applied sale Payment (cash/UPI/card only, excluding tendered change), reconciled CreditPaymentAllocation on the originating sale, or verified noncash wallet application adjustment for compatible noncash benefit only. Require actual recorded receipt by posting time, correct owner, invoice and channel eligibility. No future receipts, wallet issues, generic debt cancellation or entire multi-invoice receipts as capacity.
- Exactly one destination FK to a payout leg, wallet issue, other-debt adjustment or evidenced legacy return. Sum across all roots sharing a source. Several sources can back a leg. Require full backing before commit.
- Reserve once for the root amount. Consume moves reserved to consumed. Immediate account benefit reserves and consumes together. Pending, failed and unknown hold reservations. Confirmed leg consumption events reference the confirmation and sum to the entire leg. Never count reservation again as consumption.
- Release moves reserved to released only with evidenced nonpayment and authorized reallocation or matching correction. Create replacement roots atomically. For reversed unused noncash benefits, compensate consumption back to reserved against the reversing entry before release. Never release an unknown or paid leg by changing status.
- Example with capacity 20500, reserve 500 gives available/reserved/consumed 20000/500/0. Confirmation gives 20000/0/500. T6 handles real recovery.

## T5 — Manual payout transitions

| From | Evidence and command | Result |
|---|---|---|
| Created | Approve fully backed legs | Pending, each independently reserved |
| Pending or Failed | Record authorized manual attempt with new attempt ID | Attempt recorded, retain reservation |
| Attempt recorded | Definitive nonpayment | Failed, retain reservation for authorized retry |
| Attempt recorded | Uncertain outcome or interrupted attempt | Unknown, freeze retry and release |
| Unknown | Supervisor verification with supporting evidence | Proved paid → confirm, proved unpaid → Failed, inconclusive → remain Unknown |
| Attempt recorded | Evidence customer received full amount | Confirmed, consume matching funding once |
| Pending or definitively Failed | Authorized unpaid replacement with no unresolved attempt | Reallocated atomically under T4 |
| Confirmed | Later error | Preserve payment, use T6 |

Reject partial leg confirmation, duplicated outcomes and stale attempts. An actual short payment needs investigated evidence and escalation, never false full confirmation or blind retry. A confirmed leg cannot confirm siblings. Outstanding equals sum of effective unpaid legs including failed and unknown. Register controls apply to real cash actions, never to an extinguished cash preference. Closed Z reports stay immutable.

## T6 — Corrections and recovery

CorrectEntries requires identified effective entries, expected versions, dependencies, actor, reason, evidence and approval. Preserve every original. Block generic reversal and automatic dependency unwinding. For unused wallet, compensate the issue and matched consumption with replacement in one command. For partially or fully used lots, dependent repayments, subsequent returns or follow-ups, stop for reviewed individual compensations. Revalidate restored debt against principal, other allocations and intervening payments. Recompute the replacement plan on current facts. Signed compensation and replacement rows conserve original approval without releasing entitlement. Keep stock and GST corrections separate.

OpenRecovery links the confirmed event and creates only a visible receivable. RecordRecoveryReceived requires actual money, evidence and receipt identity. Open amount = claims − actual receipts − evidenced formal resolutions. Reject excess, duplicate or unsupported closure. Preserve gross confirmed payouts and show actual recovery separately. A receivable, approval or noncash resolution never replenishes funding.

Proposed funding treatment for technical approval: map actual receipt amounts to original consumption events through RecoveryRelease funding events referencing both the receipt and prior consumption. Move consumed to released on those allocations, making source capacity available only to the extent independently eligible. Bound by original consumption less earlier releases and receipt amount. Hold unmatched receipts unavailable pending review. Do not also create a fresh eligible source. For a fully consumed 500 leg, a 500 claim restores zero. Verified receipt and eligible matching of 500 permits 500 released, with original confirmation still 500. No automatic new return entitlement.

## T7 — Exchanges and lifecycle

Commit the original return under its own key, exchange ID and Return role. Commit a distinct replacement sale under its own key, shared exchange ID, Sale role and original operation FK. Validate customer status again, invoice, payment and wallet ownership. On sale failure expose the linked return as awaiting replacement. Retry the sale only after operation lookup. No reversal of the return. Corrections follow T6.

Deactivate changes status and version only, even with unresolved balances. Enforce active status at sale posting and new credit creation. Inactive collection, payout and recovery require T10 and their normal validation. A replacement sale is a new sale. Reactivation preserves amounts and does not activate unknown legacy balances.

## T8 — Transaction and replay

Application commands use a fresh scoped IKiranaDbContext and Infrastructure executor. Authorize trusted context, acquire non-deferred SQLite write transaction before decision reads, then look up globally unique key. Compare versioned canonical economic inputs, target IDs, references and expected versions, excluding authentication secrets. Matching replay returns original immutable result before stale-version rejection. Different payload conflicts. Revalidate customer, invoice (including walk-ins), lot, claim, payout, source capacity and policy preview. Plan before mutation.

Stage operation, sequences, stock, batches, financial entries, versions, result and success audit in one transaction. EfSequenceGenerator and EfAuditLogger must enlist the same context. Intermediate saves may obtain IDs, only the executor commits. Increment affected account, invoice and payout versions with compare-and-swap guards. Roll back and dispose on any failure. Busy retries repeat the entire local command with bounded attempts. Unknown commit requires fresh key lookup before resubmission.

For excess entitlement, reject all financial effects and persist a keyed reconciliation error with attempted amount, cap, reason and source through a separate rejection audit after rollback. Deduplicate identical rejected attempts. Surface logging failure and require reconciliation, never post the rejected return. Keep other denial diagnostics distinct from success audits.

Commit the attempt before human payment. Record actual outcome in another transaction. Interrupted attempts require verification. Never automate a payment retry.

## T9 — Customer position and reports

GetAccountPosition returns one consistent snapshot with nullable gross debt, wallet total, unavailable wallet, available wallet (total less unavailable), informational net (gross debt less available wallet), unpaid external legs, open recovery, cumulative recovery received, active flag, per-balance legacy status, completeness by dimension, discrepancies, account version and relevant invoice/leg versions. Do not infer unavailable wallet from payout reservations. Unknown inputs propagate to dependent values. Display unknown explicitly. Reconcile caches against ledger and flag differences.

Overview, detail, POS, return preview, ledger, dashboard, exports and reports consume this projection. Full payment and credit controls use gross debt. Replan stale previews. Report incomplete totals with exclusions. Reprints use immutable receipt identities, allocation and before/after snapshots, disclosing absent historical facts. New cash reporting counts actual confirmed cash by register and actual cash recovery separately. Exclude new-model return headers from legacy cash aggregation. Do not mirror the same event as manual cash movement.

## T10 — Authorization and evidence

Proposed service capabilities below are separate checks. Supervisor verification for unknown outcomes and supervisor approval for legacy activation are mandatory. No cashier inherits elevated rights by default.

| Action | Required capability or check |
|---|---|
| Return and follow-up | Refund approval and classification evidence |
| Other invoice | Explicit allocation authority, target invoice IDs, reason and approval |
| Wallet issue / adjustment | Authorized settlement issue / reviewed correction authority |
| Create payout / confirm | Create obligation / confirm actual payment with channel proof |
| Failed retry / unknown verification | Retry permission on definitive failure / supervisor with evidence |
| Recovery | Separate open, record actual receipt and formal resolution capabilities |
| Corrections | Reviewed entry compensation approval with dependency evidence |
| Legacy | Verify individual evidence / supervisor approve activation |
| Deactivate / reactivate | Separate lifecycle permissions and account version |
| Inactive financial work | Inactive-account servicing permission plus underlying collection, payout or recovery permission |

Each sensitive action records authenticated actor, UTC occurrence and recording times, reason, evidence/reference, applicable approver, customer and source IDs, original and compensating operations where applicable, versions, amounts and result. Root actions carry their own reference. Preserve existing anonymous ordinary billing context only where already permitted. No anonymous sensitive approval.

## T11 — Migration and compatibility

Add structures with behavior disabled. Preserve legacy decimal text, IDs, principals and historical amounts. Reconcile credit tender against all sale principals, receipts against allocations, remaining amounts against T3, cache against gross debt, and historical approvals and encumbrances against original evidence. Never fabricate missing allocations, negative-cache wallet or tax evidence. Classify each balance Unassessed → Verified consistent, Explained discrepancy or Unresolved. An explained discrepancy requires reviewed compensation and reassessment. Accept only individually verified, supervisor-approved evidence with original provenance. Keep unknown balances null and restrict affected actions. Recognize proved legacy funding use without creating new confirmations, drawer movements or GST reopening.

Rehearse FK changes on consistent isolated backups. Preserve indexes, triggers, row counts, IDs and totals. Check FK enforcement per connection, integrity, backup restore and immutable artifacts. Replace financial cascades with restrict. Guard append-only rows against update/delete and protect original amounts on projection-bearing tables. At cutover reject old-style writes without current posting context and version progression. Test old binaries against copies. Before activation rollback only after verifying no new facts. After posting use forward correction or controlled read-only recovery.

## T12 — Open questions for review

- Q1. Select the EF insertion order, database posting guards, trigger preservation and downgrade rehearsal for SQLite. Validate lock retry limits and audit failure recovery.
- Q2. Verify channel exceptions, reference uniqueness scope, actual short-payment escalation, late cash confirmation against closed registers and recovery matching for multiple original sources. Confirm treatment of formally resolved claims and receipt evidence.
- Q3. Map capabilities to local roles, evidence retention and historical unknown-value restrictions. Verify any wallet POS tender workflow, exceptional return classifications and support for cross-customer debt allocation separately. No wallet transfer.
- Q4. Verify statutory credit-note requirements and report treatment of missing tax evidence and interim rounding differences separately. No statutory conclusion follows from this design.
