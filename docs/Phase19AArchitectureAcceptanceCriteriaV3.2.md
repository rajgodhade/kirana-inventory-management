# VyaparOS Phase 19A · Architecture acceptance criteria · V3.2

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Architecture](Phase19AConsolidatedTechnicalArchitectureV3.2.md) · [Decisions](Phase19AConsolidatedDecisionRegisterV3.2.md) · [Readiness](Phase19AImplementationReadinessV3.2.md) · [Traceability](Phase19AArchitectureTraceabilityMatrixV3.2.md) · [Audit report](Phase19AV3.2DocumentationAuditReport.md)

**212 inherited + 14 added = 226 unique criteria. All are NOT VERIFIED.** Duplicate IDs, orphan criteria, entries without traceability and entries without an evidence requirement each total zero. The traceability index assigns each ID to a control and a required capture. Its E codes identify inspection sources only. Each ID defines a future specification. No tests were run. All results are NOT VERIFIED. Use disposable fixtures, capture before and after rows on a fresh reader, record command, build, schema, handle and transaction identities, and compare counters, seals, balances and stock. A denial must leave business facts unchanged. Only the required rejection evidence may be appended. For failure injection repeat on both sides of each save and commit. Retain sanitized traces and exact error outcomes.

Amounts use paise. CASE and FACT distinguish the two legacy A series. V14 refers to the CASE series. Q1-nn refers to the SQLite review, distinct from TQ1. FACT-A8 exercises a walk-in customer with an authenticated cashier and must also run the CR-02 denial cases. No unauthenticated posting is allowed. The inherited IDs retain their original scope. Apply V3 ownership to all earlier procedures. Each range here and in companion files includes both endpoints.

## Historical source · [ImplementationReadiness](Phase19AImplementationReadiness.md)

| ID | Scenario, required outcome and evidence | Status |
|---|---|---|
| CASE-A1 | 10000 in thirds, midpoint 1/2 • 3333 + 3334 + 3333, midpoint 1 • Cumulative caps, basis and approvals | NOT VERIFIED |
| CASE-A2 | Equal lines 3333 each, payable 10000. Also half of 5001 and 4999 together • Lowest ID gets 3334, others 3333. Combined halves 5000 • Budget rank and grouped quantities | NOT VERIFIED |
| CASE-A3 | 333/1250 of 10000. Prior valid thirds total 6666 at final • 2664 and final 3334 respectively • Scaled inputs, prior consumption and cap | NOT VERIFIED |
| CASE-A4 | Excess quantity, approval one over cap, fractional paise, negative input or overflow • Reject, no stock or money change. Review calculation path for no float/double • Denial and keyed reconciliation error on excess entitlement | NOT VERIFIED |
| CASE-G1 | Original CGST/SGST 1 each, halves. Separate IGST 3 in thirds • First half 1 each, second 0 each. IGST 1 each time • Independent component deltas and snapshots | NOT VERIFIED |
| CASE-G2 | Missing tax evidence or changed discounts. Follow-up 6000 after 4000 of 10000 • Unknown stays unknown, original net preserved. Follow-up no stock/GST repeat • Evidence status and linked approval | NOT VERIFIED |
| CASE-F1 | Unpaid 49500 returned in full • Origin debt zero, wallet and payout zero • Relief 49500 and original credit ID | NOT VERIFIED |
| CASE-F2 | Sale 40000, cash 20000, credit 20000, repayment allocation 500, return 20000 twice • Relief 19500 then zero. Obligations 500 then 20000 • Two settlements with source reservations | NOT VERIFIED |
| CASE-F3 | Debt 74800 after repayment, then F1 relief • All screens show 25300. Reprint preserves original 74800 after repayment • One account version and frozen receipt, no new posting on read | NOT VERIFIED |
| CASE-F4 | Fully repaid 49500, return 1800 to wallet • Debt zero, wallet 1800, capacity consumed 1800 • Issue lot, allocation and consumption | NOT VERIFIED |
| CASE-F5 | Other invoice target 500 after origin cleared • Only approved identified target reduced by 500, otherwise unchanged • Permission, invoice, reason and approval or denial | NOT VERIFIED |
| CASE-W1 | Apply 700 of 1000 to same ID debt 900 • Wallet 300, debt 200 • Lot debit and linked relief | NOT VERIFIED |
| CASE-W2 | Different ID, even with matching name • Reject, both unchanged • Ownership denial | NOT VERIFIED |
| CASE-P1 | 50000 split cash 30000 and UPI 20000. Confirm cash • 30000 consumed, 20000 reserved and pending • One cash confirmation, register and consumption links | NOT VERIFIED |
| CASE-P2 | Confirm 10000 against 20000 leg • Reject, 20000 held • Partial-leg denial | NOT VERIFIED |
| CASE-P3 | Definitive failure and authorized retry • Same reservation, one consumption on success • Failure proof, new attempt, confirmation | NOT VERIFIED |
| CASE-P4 | Unknown outcome, cashier retry, supervisor investigation • Freeze reserve. Proof paid consumes once, unpaid retains reserve in Failed, inconclusive stays unknown • Retry denial, supervisor and evidence for each branch | NOT VERIFIED |
| CASE-P5 | Second confirmation with same or different key • One payout only • Replay original or conflict, one confirmation | NOT VERIFIED |
| CASE-R1 | Paid 500, claim 500, then actual matched recovery 500 • Open 500 until receipt. Paid stays 500, received 500, open zero, at most 500 restored once • Claim, distinct receipt and matched release | NOT VERIFIED |
| CASE-R2 | Formal closure without receipt • No recovery cash or renewed capacity • Resolution evidence only | NOT VERIFIED |
| CASE-C1 | Replace unused issue 1000 • Compensate lot and reallocate backing once. Entitlement unchanged • Original, compensation, replacement and approval | NOT VERIFIED |
| CASE-C2 | Used 700 or all of 1000 • Simple reversal blocked, no automatic unwinding • Dependency denial, reviewed entries if resolved | NOT VERIFIED |
| CASE-C3 | Later repayment, return or follow-up depends on target • Reject unsafe reversal. Preserve paid legs and tax • Linked dependency findings and review | NOT VERIFIED |
| CASE-I1 | Deactivate with debt 500, collect 200 • Inactive, debt 300, new sales and credit rejected • Status, authorized receipt and denials | NOT VERIFIED |
| CASE-I2 | Deactivate and reactivate with wallet 800 • Wallet unchanged throughout • Both lifecycle events | NOT VERIFIED |
| CASE-I3 | Inactive with pending payout and recovery • Authorized existing work proceeds, unauthorized unchanged • Inactive permission and leg/receipt evidence or denial | NOT VERIFIED |
| CASE-L1 | Verified zero and supported positive balance • Activate individually once, preserve originals • Verifier, supervisor, evidence and opening IDs | NOT VERIFIED |
| CASE-L2 | Negative cache, missing allocation, unknown funding or insufficient proof • Affected values unresolved, no reset or automatic wallet • Assessment with discrepancy evidence | NOT VERIFIED |
| CASE-L3 | Duplicate activation with new key, old refund already reported • No duplicate opening or drawer refund • Denial and distinct legacy recognition only | NOT VERIFIED |
| CASE-E1 | Return 100000 with debt 30000, replacement 80000 • Residual 70000 subject to funding. Replacement separately paid • Two linked operations and invoice | NOT VERIFIED |
| CASE-E2 | Replacement fails • Return remains, no replacement postings • Return success and sale failure diagnostics | NOT VERIFIED |
| CASE-X1 | Same key replay, changed payload, lost response • One result, conflict on mismatch • One committed operation and success audit | NOT VERIFIED |
| CASE-X2 | Inject sequence, batch, save or audit failure • Roll back all local effects including counters • No committed success audit, separate failure diagnostic | NOT VERIFIED |
| CASE-X3 | Concurrent final unit, repayment vs return, wallet race or busy retry • Serialized valid outcomes, no overuse • Winning versions and stale rejection or replay | NOT VERIFIED |
| CASE-X4 | Applied 7500 of 10000 tender, change 2500. Reserve 4000, consume another 3000 • Available 500, reject further 501 across destinations • Source-specific events and excess denial | NOT VERIFIED |

## Historical source · [Q1Condition1FactoryEnforcementAudit](Phase19AQ1Condition1FactoryEnforcementAudit.md)

| ID | Scenario, required outcome and evidence | Status |
|---|---|---|
| FACT-A1 | Omit pooling or cache, force True/Shared, inject URI or extra options • Static factory allowlist and effective-options assertions reject before arming. Positive control accepts only explicit private nonpooled writer. | NOT VERIFIED |
| FACT-A2 | Add direct EF save, raw command, bulk update/delete or tracked graph mutation from generic DI • Roslyn symbol and call-graph checks flag nonapproved owners. Persistent guards independently reject writes, including a later settings save flushing staged financial state. | NOT VERIFIED |
| FACT-A3 | Register or call raw function, native interop or arm method outside executor • CI fails on unapproved references and DI exposure. Other connections cannot authorize same key, even while executor is active. | NOT VERIFIED |
| FACT-A4 | Substitute a second context/connection for audit, stock or sequence • Runtime identity assertion aborts. No surviving counters, success audit, stock or balances. | NOT VERIFIED |
| FACT-A5 | Force busy retry, stale context, cancellation, rollback or dispose exception • Unique attempt resources, prior capability revoked, no stale write, physical handle closed or quarantined. No duplicate terminal result. | NOT VERIFIED |
| FACT-A6 | Startup, migration, seed, design tooling, backup, maintenance and restore • Capture every open including raw and internal read clones. None can arm. Verify real setup and ordinary RestorePerformed audit work while financial seals fail. | NOT VERIFIED |
| FACT-A7 | Run old executable and direct SQL against disposable upgraded copy • Reject protected parent/child edits, cascades, REPLACE and UPSERT. Allow legitimate unrelated writes. | NOT VERIFIED |
| FACT-A8 | Concurrent anonymous POS, repayment and return, independent inventory adjustment • No authority crossover. One serialized effect per key, correct stock linkage and refreshed account versions. | NOT VERIFIED |
| FACT-A9 | Lose commit acknowledgement or restore older lineage • Fresh lookup recovers one result or holds unresolved. No blind retry or external payout repetition. | NOT VERIFIED |
| FACT-A10 | New package, factory, connection string or context registration • CI diff of approved acquisition sites and assembly references requires review. Verify loaded release hashes and repeat lifecycle and pool controls. | NOT VERIFIED |

## Historical source · [Q1SQLiteFinancialIntegrityReview](Phase19AQ1SQLiteFinancialIntegrityReview.md)

| ID | Scenario, required outcome and evidence | Status |
|---|---|---|
| Q1-01 | Trace BEGIN, authorization, replay lookup, versions and writes • Writer slot before decision reads, one transaction identity across sequence, saves and audit. | NOT VERIFIED |
| Q1-02 | Post representative graphs spanning all twelve records, replacement, walk-in and follow-up • Valid generated FKs, no parent rewrite, correct snapshots, one terminal seal per key, no repeated stock/GST. | NOT VERIFIED |
| Q1-03 | Fail each group, counter save, final audit and trigger in turn • Baseline counts, stock, sequences, balances and allocations unchanged, no success seal. | NOT VERIFIED |
| Q1-04 | Reject one paise above cap twice, then change payload under same key • One durable reconciliation error, zero financial effects, changed payload conflicts. | NOT VERIFIED |
| Q1-05 | Exhaust audit storage and kill process before/after rejection commit • No false success or claim of recording, committed rejection replays, precommit gap documented. | NOT VERIFIED |
| Q1-06 | Use old binary, independent SQL, inactive or stale context, replacement collisions, cascade and direct mutation • Protected writes fail on each path. Legitimate authorized posting, unrelated edits and restore audit succeed. | NOT VERIFIED |
| Q1-07 | Test actual trust settings, reconnect, pooled negative control and permission revocation • No leaked capability, no trusted-schema relaxation, fail closed on missing predicates. | NOT VERIFIED |
| Q1-08 | Hold writer/read locks, leave reader open, induce busy commit • Measured bounded attempts, verified rollback, no retry storm or duplicated command. | NOT VERIFIED |
| Q1-09 | Kill before and after commit, lose response and replay concurrently • Entire graph absent or fully sealed once. Unavailable lookup returns unknown. | NOT VERIFIED |
| Q1-10 | Race repayment with return, final unit twice and two leg confirmations • Valid serialized state, one final unit and one confirmation with exactly matched consumption. | NOT VERIFIED |
| Q1-11 | Confirm 500, claim 500, receive and match 500 twice • Claim restores zero. Eligible release at most 500 once across roots, original payout still 500. | NOT VERIFIED |
| Q1-12 | Upgrade WAL-backed fixture, interrupt rebuild, restore, rehearse allowed Down and forbidden post-activation Down • Committed WAL data present, manifest and high-water marks match, FK check empty, integrity ok, no old-writer bypass or dropped posted history. | NOT VERIFIED |

## Historical source · [ConsolidatedTechnicalArchitectureV2](Phase19AConsolidatedTechnicalArchitectureV2.md)

| ID | Scenario, required outcome and evidence | Status |
|---|---|---|
| V01 | Explicit private nonpooled writer • Inspect effective options on every open and reject implicit settings | NOT VERIFIED |
| V02 | Typed commands only • Q1-06 direct EF, SQL, bulk, alternate context, UPSERT, REPLACE and cascade probes | NOT VERIFIED |
| V03 | Only executor arms predicate • Q1-07 test trust flags, stale borrowers, malicious callback input and concurrent handles | NOT VERIFIED |
| V04 | Single connection, tracker and transaction • Trace native handle and EF enlistment including all helper saves | NOT VERIFIED |
| V05 | Counter and terminal audit atomic • Fail each save and commit, verify no partial facts or counter drift | NOT VERIFIED |
| V06 | Every quantity movement immutable • All eight categories, batches, zero variance, reversal pair, deletion and joint rollback | NOT VERIFIED |
| V07 | Fresh retries and complete revocation • Force cancellation during waits, cleanup faults and retry identity checks in application | NOT VERIFIED |
| V08 | Operational isolation • Trace migration, seed, backup, restore audit, maintenance and design tooling | NOT VERIFIED |
| V09 | Old writers denied • Q1-06 run prior executable and SQL against isolated upgraded copy | NOT VERIFIED |
| V10 | Serialize overlapping commands • Race POS, repayment, final-unit return, wallet and count adjustment | NOT VERIFIED |
| V11 | Lost acknowledgement recovers once • Kill before and after commit, replay and restore older lineage | NOT VERIFIED |
| V12 | Release identity and compatibility • Hash actual distribution, manifest and loaded modules, rerun Q1-06/07 | NOT VERIFIED |
| V13 | Durable rejection after commit • Inject storage failure and pre/post-commit crashes, verify hold and deduplication | NOT VERIFIED |
| V14 | Exact D1–D10 outcomes • Execute A1–X4, including component midpoints, full-leg duplicates, inactive service and failed exchanges | NOT VERIFIED |
| V15 | Safe migration and recovery • Up/down/up, interrupted rebuild, WAL backup, FK and trigger parity, postactivation downgrade refusal | NOT VERIFIED |

## Historical source · [ArchitectureGapResolutionV1](Phase19AArchitectureGapResolutionV1.md)

| ID | Scenario, required outcome and evidence | Status |
|---|---|---|
| AR-01 | Financial-only operation cannot modify stock without inventory authority. | NOT VERIFIED |
| AR-02 | Inventory-only operation cannot write financial records. | NOT VERIFIED |
| AR-03 | Joint Sale commits financial and stock effects atomically. | NOT VERIFIED |
| AR-04 | Joint Return commits financial and stock effects atomically. | NOT VERIFIED |
| AR-05 | Failure during stock posting rolls back financial effects. | NOT VERIFIED |
| AR-06 | Failure during financial posting rolls back stock effects. | NOT VERIFIED |
| AR-07 | Inventory Executor has no financial posting capability. | NOT VERIFIED |
| AR-08 | Financial Executor receives only scoped inventory authority for joint commands. | NOT VERIFIED |
| AR-09 | Stock Movement UPDATE and DELETE are rejected. | NOT VERIFIED |
| AR-10 | Product deletion cannot cascade-delete historical movements. | NOT VERIFIED |
| AR-11 | User deletion cannot erase historical actor evidence. | NOT VERIFIED |
| AR-12 | Correction creates reversal and replacement movements. | NOT VERIFIED |
| AR-13 | Direct SQL and bulk writes cannot bypass movement requirements. | NOT VERIFIED |
| AR-14 | Stock projection reconciles with movement history. | NOT VERIFIED |
| AR-15 | Modified schema or triggers disable protected posting. | NOT VERIFIED |
| AR-16 | Backup and restore preserve ledger and security objects. | NOT VERIFIED |
| AR-17 | Old executable writes are rejected after incompatible upgrade. | NOT VERIFIED |
| AR-18 | Same-user process threat is explicitly assessed beyond Windows ACLs. | NOT VERIFIED |

## TQ1 · Owner coordinates distinct guards

| ID | Required observation | Status |
|---|---|---|
| TQ1-01 | Joint sale uses one writer and two disjoint scopes | NOT VERIFIED |
| TQ1-02 | Inventory-only count resolves no financial service | NOT VERIFIED |
| TQ1-03 | Shared engine cannot begin, save, commit or rollback | NOT VERIFIED |

## TQ2 · One owner, context, connection and transaction

| ID | Required observation | Status |
|---|---|---|
| TQ2-01 | Capture equal context, handle and transaction across all stages | NOT VERIFIED |
| TQ2-02 | Generated IDs resolve without independent commits | NOT VERIFIED |
| TQ2-03 | Foreign tracked changes remain unsaved on owner flush | NOT VERIFIED |

## TQ3 · Nonpooled default-deny scoped guards

| ID | Required observation | Status |
|---|---|---|
| TQ3-01 | Reject pooled or unregistered opens and initially deny both capabilities | NOT VERIFIED |
| TQ3-02 | Wrong table, key, phase or transaction denies mutation | NOT VERIFIED |
| TQ3-03 | Failed precommit revocation blocks commit and retires connection | NOT VERIFIED |
| TQ3-04 | Reopen and try stale key after cancellation, require denial | NOT VERIFIED |

## TQ4 · Immutable actor and dual timestamps

| ID | Required observation | Status |
|---|---|---|
| ACT-01 | Manual movement persists actor ID and name | NOT VERIFIED |
| ACT-02 | Persist role snapshot, code and actor type | NOT VERIFIED |
| ACT-03 | Reject incomplete manual identity | NOT VERIFIED |
| ACT-04 | Automated action records explicit System identity | NOT VERIFIED |
| ACT-05 | Rename preserves historical name | NOT VERIFIED |
| ACT-06 | Role change preserves historical role | NOT VERIFIED |
| ACT-07 | Deactivation and attempted delete preserve ID and snapshot | NOT VERIFIED |
| ACT-08 | Backdated event keeps separate occurrence and recording times with no secrets | NOT VERIFIED |

## TQ5 · Atomic failure and keyed recovery

| ID | Required observation | Status |
|---|---|---|
| TQ5-01 | Complete sale persists exactly one full graph | NOT VERIFIED |
| TQ5-02 | Stock exception rolls back earlier finance | NOT VERIFIED |
| TQ5-03 | Financial exception rolls back movements | NOT VERIFIED |
| TQ5-04 | Sequence exception leaves counter unchanged | NOT VERIFIED |
| TQ5-05 | Terminal audit failure leaves no posting | NOT VERIFIED |
| TQ5-06 | Lost acknowledgement resolves committed key without repost | NOT VERIFIED |
| TQ5-07 | Proven rollback permits authorized fresh retry | NOT VERIFIED |
| TQ5-08 | Inconclusive lookup blocks retry and shows reconciliation required | NOT VERIFIED |

## TQ6 · Database and domain integrity

| ID | Required observation | Status |
|---|---|---|
| Q6-01 | Missing mandatory field fails NOT NULL | NOT VERIFIED |
| Q6-02 | Duplicate operation key cannot create a second result | NOT VERIFIED |
| Q6-03 | Invalid sign or inconsistent row fails CHECK | NOT VERIFIED |
| Q6-04 | Orphan allocation fails FK | NOT VERIFIED |
| Q6-05 | Direct mutation of immutable fact fails | NOT VERIFIED |
| Q6-06 | Compensation links exact target and preserves original | NOT VERIFIED |
| Q6-07 | Reject fractional paise and overflow | NOT VERIFIED |
| Q6-08 | Detect mismatched ledger and cache without reset | NOT VERIFIED |
| Q6-09 | Reject wrong owner and invalid funding references | NOT VERIFIED |
| Q6-10 | Missing critical trigger prevents posting | NOT VERIFIED |

## TQ7 · Verified recovery and scheduled backups

| ID | Required observation | Status |
|---|---|---|
| Q7-01 | Observe daily automatic backup evidence | NOT VERIFIED |
| Q7-02 | Weekly separate protected copy survives primary loss | NOT VERIFIED |
| Q7-03 | Monthly archive verifies metadata | NOT VERIFIED |
| Q7-04 | Monthly isolated restore records outcome | NOT VERIFIED |
| Q7-05 | Committed WAL rows present in snapshot | NOT VERIFIED |
| Q7-06 | Unprivileged file access denied by ACL | NOT VERIFIED |
| Q7-07 | Restore blocks both writers and preserves safety backup | NOT VERIFIED |
| Q7-08 | Missing schema object or FK violation blocks reopening | NOT VERIFIED |
| Q7-09 | Restored stock, ledger and counters match baseline | NOT VERIFIED |
| Q7-10 | Restore audit survives and incompatible client cannot write | NOT VERIFIED |

## TQ8 · Serialize competing writes

| ID | Required observation | Status |
|---|---|---|
| Q8-01 | Two windows cannot sell last unit twice | NOT VERIFIED |
| Q8-02 | Competing processes serialize write acquisition | NOT VERIFIED |
| Q8-03 | Busy timeout ends with clear UI outcome | NOT VERIFIED |
| Q8-04 | Stale master edit rejected by version | NOT VERIFIED |
| Q8-05 | No shared tracked entities between windows | NOT VERIFIED |
| Q8-06 | Retry obtains new context, connection and transaction | NOT VERIFIED |
| Q8-07 | Concurrent repayment and return conserve debt | NOT VERIFIED |
| Q8-08 | Stock count and sale reconcile at current quantity | NOT VERIFIED |
| Q8-09 | Concurrent same-key requests commit once | NOT VERIFIED |
| Q8-10 | Uncertain commit cannot trigger blind retry | NOT VERIFIED |

## TQ9 · Append-only audit and durable rejection outcome

| ID | Required observation | Status |
|---|---|---|
| Q9-01 | Success has one linked terminal audit | NOT VERIFIED |
| Q9-02 | Audit UPDATE and DELETE fail | NOT VERIFIED |
| Q9-03 | Actor snapshot matches original action | NOT VERIFIED |
| Q9-04 | Adjustment and reversal require reasons | NOT VERIFIED |
| Q9-05 | Recovery and supervisor override require reasons | NOT VERIFIED |
| Q9-06 | Before and after or explicit delta reconciles | NOT VERIFIED |
| Q9-07 | Authentication secrets absent from evidence | NOT VERIFIED |
| Q9-08 | Committed rejection survives restart once | NOT VERIFIED |
| Q9-09 | Crash before rejection commit leaves no financial effects even if evidence absent | NOT VERIFIED |
| Q9-10 | Audit failure blocks resubmission pending reconciliation and missing seals are detected | NOT VERIFIED |

## TQ10 · Controlled compatible upgrades

| ID | Required observation | Status |
|---|---|---|
| Q10-01 | Unsupported schema rejected before writing | NOT VERIFIED |
| Q10-02 | Missing migration ID detected | NOT VERIFIED |
| Q10-03 | Only operational boundary can migrate | NOT VERIFIED |
| Q10-04 | Unverified backup prevents upgrade | NOT VERIFIED |
| Q10-05 | Transactional migration failure preserves baseline | NOT VERIFIED |
| Q10-06 | Interrupted nontransactional upgrade stays offline until verified recovery | NOT VERIFIED |
| Q10-07 | Old executable cannot write upgraded store | NOT VERIFIED |
| Q10-08 | Compare indexes, triggers, FKs, stock and financial totals after upgrade | NOT VERIFIED |
| Q10-09 | Repeat guard suite with Debug and identified Release modules | NOT VERIFIED |
| Q10-10 | Retain upgrade and recovery evidence with version and outcome | NOT VERIFIED |

## CR-01 · Terminal outcome ownership

| ID | Stimulus and required observation | Status |
|---|---|---|
| CR-01-01 | Trace deterministic denial before any save and require one context, handle and transaction with only rejection evidence committed | NOT VERIFIED |
| CR-01-02 | Race success and denial for the same key and assert exactly one terminal row across both kinds | NOT VERIFIED |
| CR-01-03 | Replay identical denial twice and require the original evidence ID and one row | NOT VERIFIED |
| CR-01-04 | Change amount, command kind or actor under the same key and deny without a second outcome | NOT VERIFIED |
| CR-01-05 | Fail rejection save or definite commit and verify no success, no recorded denial and resubmission held | NOT VERIFIED |
| CR-01-06 | Lose rejection acknowledgement and recover the same rejection on a fresh same-lineage read without posting | NOT VERIFIED |
| CR-01-07 | Crash before rejection commit and verify zero stock, counter or financial effects even if audit is missing | NOT VERIFIED |
| CR-01-08 | Inject a late validation fault after parent save and require full rollback without a business-denial seal | NOT VERIFIED |

## CR-02 · Attribution

| ID | Stimulus and required observation | Status |
|---|---|---|
| CR-02-01 | Complete eligible walk-in sale with authenticated cashier and verify null customer plus all seven actor fields | NOT VERIFIED |
| CR-02-02 | Submit walk-in and named sales without authenticated operator and reject both before mutation | NOT VERIFIED |
| CR-02-03 | Supply another user ID or System for a human and reject even with a valid customer | NOT VERIFIED |
| CR-02-04 | Expire the session before posting a manual adjustment and verify no movement or counter | NOT VERIFIED |
| CR-02-05 | Execute allowlisted automation and require explicit System identity, reject unlisted jobs | NOT VERIFIED |
| CR-02-06 | Rename, demote and deactivate operator then compare all seven stored fields byte for byte | NOT VERIFIED |

## CR-03 · Writer routing

| ID | Stimulus and required observation | Status |
|---|---|---|
| CR-03-01 | Compare all source saves and raw writes against a reviewed owner list and reject an unclassified addition | NOT VERIFIED |
| CR-03-02 | Stage a protected change before saving settings and require denial with identical protected rows | NOT VERIFIED |
| CR-03-03 | Post sale with credit and trace every generated ID save including sequence and audit to one executor transaction | NOT VERIFIED |
| CR-03-04 | Fail after purchase stock staging and verify supplier, tender, batch and quantity unchanged | NOT VERIFIED |
| CR-03-05 | Force contention and verify no previous context, connection object or transaction is reused | NOT VERIFIED |
| CR-03-06 | Attempt financial writes from both inventory engine and general DI and require independent denial | NOT VERIFIED |
| CR-03-07 | Try helper saves with unrelated dirty entities and assert no unrelated flush | NOT VERIFIED |
| CR-03-08 | Post a return after repayment and verify debt, wallet and funding match CASE-F4 with no negative cache | NOT VERIFIED |

## CR-04 · Movement history

| ID | Stimulus and required observation | Status |
|---|---|---|
| CR-04-01 | Inspect both FKs on a migrated fixture and require restrictive actions with foreign_keys enabled | NOT VERIFIED |
| CR-04-02 | Attempt parent deletes and verify IDs, snapshots and row counts unchanged | NOT VERIFIED |
| CR-04-03 | Attempt SQL UPDATE, DELETE and colliding REPLACE and verify original movement bytes remain | NOT VERIFIED |
| CR-04-04 | Reverse plus five and replace with plus three then require three linked records net plus three | NOT VERIFIED |
| CR-04-05 | Attempt a second reversal and an unpaired quantity update and deny both | NOT VERIFIED |
| CR-04-06 | Migrate a null historical user and preserve the original unknown evidence without synthetic identity | NOT VERIFIED |
| CR-04-07 | Fail the damage movement of a damaged return and roll back all stock and financial effects | NOT VERIFIED |

## CR-05 · Guard lifecycle

| ID | Stimulus and required observation | Status |
|---|---|---|
| CR-05-01 | Reject omitted pooling, shared cache or trusted_schema enabled before arming | NOT VERIFIED |
| CR-05-02 | Capture actual loaded path, runtime version, source ID and SHA-256 against approved distribution and reject mismatch | NOT VERIFIED |
| CR-05-03 | Probe each scope from a concurrent handle and verify zero cross-handle grants | NOT VERIFIED |
| CR-05-04 | Fail registration or precommit revoke and assert no commit plus retirement evidence | NOT VERIFIED |
| CR-05-05 | Fail final cleanup after acknowledged commit and verify retirement and one result on replay | NOT VERIFIED |
| CR-05-06 | Run Q1-06 on generated EF statements and each unique collision with zero unauthorized changes | NOT VERIFIED |
| CR-05-07 | Run Q1-07 including cancellation at each stage and require no stale grants on reopen | NOT VERIFIED |
| CR-05-08 | Verify innocuous flag only, deny malformed inputs and block deployment without independent callback review | NOT VERIFIED |

## CR-06 · Operational recovery

| ID | Stimulus and required observation | Status |
|---|---|---|
| CR-06-01 | Capture startup, seed, maintenance and design-time handles and deny all protected DML | NOT VERIFIED |
| CR-06-02 | Restore committed WAL data to an isolated target and compare digest, lineage and high-water marks | NOT VERIFIED |
| CR-06-03 | Hold a second application writer and require restore to wait or fail before swap | NOT VERIFIED |
| CR-06-04 | Fail safety backup and verify unchanged target and assets | NOT VERIFIED |
| CR-06-05 | Interrupt rebuild before and after nontransactional DDL and keep writers blocked until verified recovery | NOT VERIFIED |
| CR-06-06 | Fail audit immediately after replacement and report swapped or uncertain state without claiming old data intact | NOT VERIFIED |
| CR-06-07 | Attempt older client writes after upgrade and verify no protected changes | NOT VERIFIED |
| CR-06-08 | Review one month of daily snapshots, weekly protected copies, archive and restore evidence against calendar with no missed due event | NOT VERIFIED |
| CR-06-09 | Inject missing trigger, FK error, ledger mismatch and stock mismatch separately and block reopening each time | NOT VERIFIED |

## Additional evidence gaps in V3.2

These scenarios specify future verification. Proposed admission and recovery mechanisms must be reviewed before results can be accepted. V14 uses the full CASE series. A denial changes no business facts, even if a durable rejection is recorded.

| ID | Scenario, required observation and retained evidence | Status |
|---|---|---|
| CR-01-09 | Terminate after admission but before terminal commit, restart with no terminal row and require independently retained intent evidence or a fail-closed reconciliation hold. Capture admission and restart records. | NOT VERIFIED |
| CR-01-10 | Submit an unresolved intent from a second window under a new ID. Require no posting until reviewed, then admit a distinct legitimate identical purchase. Retain both intent links and reviewer decision. | NOT VERIFIED |
| CR-01-11 | Restore a valid older snapshot lacking an acknowledged command. Require external lineage comparison to detect the gap, preserve the original outcome and deny retry. Retain watermarks and branch history. | NOT VERIFIED |
| CR-01-12 | Replay equivalent paise and scaled quantities with reordered object properties versus changed allocations or missing fields. Preserve semantic equality only under the reviewed canonical version. Keep sanitized canonical vectors. | NOT VERIFIED |
| CR-02-07 | Revoke an authenticated owner session while it waits on the writer. Require revalidation to deny sale and count even if the cached user still exists. Capture lock and revocation ordering. | NOT VERIFIED |
| CR-03-09 | Complete a goods receipt then finalize its purchase twice with different keys. Show one stock increase and one payable, no earlier receipt stock delta and one source consumption link. Retain PO, batch and ledger deltas. | NOT VERIFIED |
| CR-03-10 | Compare standalone supplier payment with payment at purchase. Verify equal supplier and purchase reductions where linked, zero extra stock and no independent payment commit in the joint case. Retain transaction IDs. | NOT VERIFIED |
| CR-03-11 | Submit a product or customer metadata edit carrying a dirty quantity or credit projection. Verify no protected change or protected counter allocation. Capture field allowlist and generated DML. | NOT VERIFIED |
| CR-04-08 | Migrate two valid lines sharing an invoice reference plus a conflicting duplicate line. Preserve both valid occurrences and quarantine ambiguity without deleting originals. Retain the source-to-target map. | NOT VERIFIED |
| CR-04-09 | Supply movement chains with a known opening, an evidenced gap and an unknown opening. Verify three distinct evidence states, unchanged facts and no inferred zero. Record reconciliation per product. | NOT VERIFIED |
| CR-05-09 | Force collection pressure while a callback is registered and during retirement. Verify the callback root outlives native use and no calls remain after close. Capture registration, in-flight count and release order. | NOT VERIFIED |
| CR-06-10 | Interrupt every restore transition including before its completion marker. Require restart to identify the active generation or remain fenced. Preserve external phase records and observed identities. | NOT VERIFIED |
| CR-06-11 | Change assets before a failed swap and fail asset promotion after a successful swap. Deny reopening for either mixed generation. Record matching database and asset manifests before release. | NOT VERIFIED |
| CR-06-12 | Remove or alter the external recovery witness while local integrity checks pass. Reject reopening and fresh command submission. Keep independent tamper or missing-evidence alerts. | NOT VERIFIED |
