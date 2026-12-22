# VyaparOS Phase 19A · Architecture acceptance criteria · V3

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Architecture](Phase19AConsolidatedTechnicalArchitectureV3.md) · [Decisions](Phase19AConsolidatedDecisionRegisterV3.md) · [Readiness](Phase19AImplementationReadinessV3.md) · [Traceability](Phase19AArchitectureTraceabilityMatrixV3.md)

Each ID defines a future specification. No tests were run. All results are NOT VERIFIED. Use disposable fixtures, capture before and after rows on a fresh reader, record command, build, schema, handle and transaction identities, and compare counters, seals, balances and stock. A denial must leave protected facts unchanged. For failure injection repeat on both sides of each save and commit. Retain sanitized traces and exact error outcomes.

Amounts use paise. CASE and FACT distinguish the two legacy A series. V14 refers to the CASE series. Q1-nn refers to the SQLite review, distinct from TQ1. The inherited IDs retain their original scope. Apply V3 ownership to all earlier procedures. Each range here and in companion files includes both endpoints.

## [ImplementationReadiness](Phase19AImplementationReadiness.md)

| ID | Scenario, required outcome and evidence |
|---|---|
| CASE-A1 | 10000 in thirds, midpoint 1/2 • 3333 + 3334 + 3333, midpoint 1 • Cumulative caps, basis and approvals |
| CASE-A2 | Equal lines 3333 each, payable 10000. Also half of 5001 and 4999 together • Lowest ID gets 3334, others 3333. Combined halves 5000 • Budget rank and grouped quantities |
| CASE-A3 | 333/1250 of 10000. Prior valid thirds total 6666 at final • 2664 and final 3334 respectively • Scaled inputs, prior consumption and cap |
| CASE-A4 | Excess quantity, approval one over cap, fractional paise, negative input or overflow • Reject, no stock or money change. Review calculation path for no float/double • Denial and keyed reconciliation error on excess entitlement |
| CASE-G1 | Original CGST/SGST 1 each, halves. Separate IGST 3 in thirds • First half 1 each, second 0 each. IGST 1 each time • Independent component deltas and snapshots |
| CASE-G2 | Missing tax evidence or changed discounts. Follow-up 6000 after 4000 of 10000 • Unknown stays unknown, original net preserved. Follow-up no stock/GST repeat • Evidence status and linked approval |
| CASE-F1 | Unpaid 49500 returned in full • Origin debt zero, wallet and payout zero • Relief 49500 and original credit ID |
| CASE-F2 | Sale 40000, cash 20000, credit 20000, repayment allocation 500, return 20000 twice • Relief 19500 then zero. Obligations 500 then 20000 • Two settlements with source reservations |
| CASE-F3 | Debt 74800 after repayment, then F1 relief • All screens show 25300. Reprint preserves original 74800 after repayment • One account version and frozen receipt, no new posting on read |
| CASE-F4 | Fully repaid 49500, return 1800 to wallet • Debt zero, wallet 1800, capacity consumed 1800 • Issue lot, allocation and consumption |
| CASE-F5 | Other invoice target 500 after origin cleared • Only approved identified target reduced by 500, otherwise unchanged • Permission, invoice, reason and approval or denial |
| CASE-W1 | Apply 700 of 1000 to same ID debt 900 • Wallet 300, debt 200 • Lot debit and linked relief |
| CASE-W2 | Different ID, even with matching name • Reject, both unchanged • Ownership denial |
| CASE-P1 | 50000 split cash 30000 and UPI 20000. Confirm cash • 30000 consumed, 20000 reserved and pending • One cash confirmation, register and consumption links |
| CASE-P2 | Confirm 10000 against 20000 leg • Reject, 20000 held • Partial-leg denial |
| CASE-P3 | Definitive failure and authorized retry • Same reservation, one consumption on success • Failure proof, new attempt, confirmation |
| CASE-P4 | Unknown outcome, cashier retry, supervisor investigation • Freeze reserve. Proof paid consumes once, unpaid retains reserve in Failed, inconclusive stays unknown • Retry denial, supervisor and evidence for each branch |
| CASE-P5 | Second confirmation with same or different key • One payout only • Replay original or conflict, one confirmation |
| CASE-R1 | Paid 500, claim 500, then actual matched recovery 500 • Open 500 until receipt. Paid stays 500, received 500, open zero, at most 500 restored once • Claim, distinct receipt and matched release |
| CASE-R2 | Formal closure without receipt • No recovery cash or renewed capacity • Resolution evidence only |
| CASE-C1 | Replace unused issue 1000 • Compensate lot and reallocate backing once. Entitlement unchanged • Original, compensation, replacement and approval |
| CASE-C2 | Used 700 or all of 1000 • Simple reversal blocked, no automatic unwinding • Dependency denial, reviewed entries if resolved |
| CASE-C3 | Later repayment, return or follow-up depends on target • Reject unsafe reversal. Preserve paid legs and tax • Linked dependency findings and review |
| CASE-I1 | Deactivate with debt 500, collect 200 • Inactive, debt 300, new sales and credit rejected • Status, authorized receipt and denials |
| CASE-I2 | Deactivate and reactivate with wallet 800 • Wallet unchanged throughout • Both lifecycle events |
| CASE-I3 | Inactive with pending payout and recovery • Authorized existing work proceeds, unauthorized unchanged • Inactive permission and leg/receipt evidence or denial |
| CASE-L1 | Verified zero and supported positive balance • Activate individually once, preserve originals • Verifier, supervisor, evidence and opening IDs |
| CASE-L2 | Negative cache, missing allocation, unknown funding or insufficient proof • Affected values unresolved, no reset or automatic wallet • Assessment with discrepancy evidence |
| CASE-L3 | Duplicate activation with new key, old refund already reported • No duplicate opening or drawer refund • Denial and distinct legacy recognition only |
| CASE-E1 | Return 100000 with debt 30000, replacement 80000 • Residual 70000 subject to funding. Replacement separately paid • Two linked operations and invoice |
| CASE-E2 | Replacement fails • Return remains, no replacement postings • Return success and sale failure diagnostics |
| CASE-X1 | Same key replay, changed payload, lost response • One result, conflict on mismatch • One committed operation and success audit |
| CASE-X2 | Inject sequence, batch, save or audit failure • Roll back all local effects including counters • No committed success audit, separate failure diagnostic |
| CASE-X3 | Concurrent final unit, repayment vs return, wallet race or busy retry • Serialized valid outcomes, no overuse • Winning versions and stale rejection or replay |
| CASE-X4 | Applied 7500 of 10000 tender, change 2500. Reserve 4000, consume another 3000 • Available 500, reject further 501 across destinations • Source-specific events and excess denial |

## [Q1Condition1FactoryEnforcementAudit](Phase19AQ1Condition1FactoryEnforcementAudit.md)

| ID | Scenario, required outcome and evidence |
|---|---|
| FACT-A1 | Omit pooling or cache, force True/Shared, inject URI or extra options • Static factory allowlist and effective-options assertions reject before arming. Positive control accepts only explicit private nonpooled writer. |
| FACT-A2 | Add direct EF save, raw command, bulk update/delete or tracked graph mutation from generic DI • Roslyn symbol and call-graph checks flag nonapproved owners. Persistent guards independently reject writes, including a later settings save flushing staged financial state. |
| FACT-A3 | Register or call raw function, native interop or arm method outside executor • CI fails on unapproved references and DI exposure. Other connections cannot authorize same key, even while executor is active. |
| FACT-A4 | Substitute a second context/connection for audit, stock or sequence • Runtime identity assertion aborts. No surviving counters, success audit, stock or balances. |
| FACT-A5 | Force busy retry, stale context, cancellation, rollback or dispose exception • Unique attempt resources, prior capability revoked, no stale write, physical handle closed or quarantined. No duplicate terminal result. |
| FACT-A6 | Startup, migration, seed, design tooling, backup, maintenance and restore • Capture every open including raw and internal read clones. None can arm. Verify real setup and ordinary RestorePerformed audit work while financial seals fail. |
| FACT-A7 | Run old executable and direct SQL against disposable upgraded copy • Reject protected parent/child edits, cascades, REPLACE and UPSERT. Allow legitimate unrelated writes. |
| FACT-A8 | Concurrent anonymous POS, repayment and return, independent inventory adjustment • No authority crossover. One serialized effect per key, correct stock linkage and refreshed account versions. |
| FACT-A9 | Lose commit acknowledgement or restore older lineage • Fresh lookup recovers one result or holds unresolved. No blind retry or external payout repetition. |
| FACT-A10 | New package, factory, connection string or context registration • CI diff of approved acquisition sites and assembly references requires review. Verify loaded release hashes and repeat lifecycle and pool controls. |

## [Q1SQLiteFinancialIntegrityReview](Phase19AQ1SQLiteFinancialIntegrityReview.md)

| ID | Scenario, required outcome and evidence |
|---|---|
| Q1-01 | Trace BEGIN, authorization, replay lookup, versions and writes • Writer slot before decision reads, one transaction identity across sequence, saves and audit. |
| Q1-02 | Post representative graphs spanning all twelve records, replacement, walk-in and follow-up • Valid generated FKs, no parent rewrite, correct snapshots, one terminal seal per key, no repeated stock/GST. |
| Q1-03 | Fail each group, counter save, final audit and trigger in turn • Baseline counts, stock, sequences, balances and allocations unchanged, no success seal. |
| Q1-04 | Reject one paise above cap twice, then change payload under same key • One durable reconciliation error, zero financial effects, changed payload conflicts. |
| Q1-05 | Exhaust audit storage and kill process before/after rejection commit • No false success or claim of recording, committed rejection replays, precommit gap documented. |
| Q1-06 | Use old binary, independent SQL, inactive or stale context, replacement collisions, cascade and direct mutation • Protected writes fail on each path. Legitimate authorized posting, unrelated edits and restore audit succeed. |
| Q1-07 | Test actual trust settings, reconnect, pooled negative control and permission revocation • No leaked capability, no trusted-schema relaxation, fail closed on missing predicates. |
| Q1-08 | Hold writer/read locks, leave reader open, induce busy commit • Measured bounded attempts, verified rollback, no retry storm or duplicated command. |
| Q1-09 | Kill before and after commit, lose response and replay concurrently • Entire graph absent or fully sealed once. Unavailable lookup returns unknown. |
| Q1-10 | Race repayment with return, final unit twice and two leg confirmations • Valid serialized state, one final unit and one confirmation with exactly matched consumption. |
| Q1-11 | Confirm 500, claim 500, receive and match 500 twice • Claim restores zero. Eligible release at most 500 once across roots, original payout still 500. |
| Q1-12 | Upgrade WAL-backed fixture, interrupt rebuild, restore, rehearse allowed Down and forbidden post-activation Down • Committed WAL data present, manifest and high-water marks match, FK check empty, integrity ok, no old-writer bypass or dropped posted history. |

## [ConsolidatedTechnicalArchitectureV2](Phase19AConsolidatedTechnicalArchitectureV2.md)

| ID | Scenario, required outcome and evidence |
|---|---|
| V01 | Explicit private nonpooled writer • Inspect effective options on every open and reject implicit settings |
| V02 | Typed commands only • Q1-06 direct EF, SQL, bulk, alternate context, UPSERT, REPLACE and cascade probes |
| V03 | Only executor arms predicate • Q1-07 test trust flags, stale borrowers, malicious callback input and concurrent handles |
| V04 | Single connection, tracker and transaction • Trace native handle and EF enlistment including all helper saves |
| V05 | Counter and terminal audit atomic • Fail each save and commit, verify no partial facts or counter drift |
| V06 | Every quantity movement immutable • All eight categories, batches, zero variance, reversal pair, deletion and joint rollback |
| V07 | Fresh retries and complete revocation • Force cancellation during waits, cleanup faults and retry identity checks in application |
| V08 | Operational isolation • Trace migration, seed, backup, restore audit, maintenance and design tooling |
| V09 | Old writers denied • Q1-06 run prior executable and SQL against isolated upgraded copy |
| V10 | Serialize overlapping commands • Race POS, repayment, final-unit return, wallet and count adjustment |
| V11 | Lost acknowledgement recovers once • Kill before and after commit, replay and restore older lineage |
| V12 | Release identity and compatibility • Hash actual distribution, manifest and loaded modules, rerun Q1-06/07 |
| V13 | Durable rejection after commit • Inject storage failure and pre/post-commit crashes, verify hold and deduplication |
| V14 | Exact D1–D10 outcomes • Execute A1–X4, including component midpoints, full-leg duplicates, inactive service and failed exchanges |
| V15 | Safe migration and recovery • Up/down/up, interrupted rebuild, WAL backup, FK and trigger parity, postactivation downgrade refusal |

## [ArchitectureGapResolutionV1](Phase19AArchitectureGapResolutionV1.md)

| ID | Scenario, required outcome and evidence |
|---|---|
| AR-01 | Financial-only operation cannot modify stock without inventory authority. |
| AR-02 | Inventory-only operation cannot write financial records. |
| AR-03 | Joint Sale commits financial and stock effects atomically. |
| AR-04 | Joint Return commits financial and stock effects atomically. |
| AR-05 | Failure during stock posting rolls back financial effects. |
| AR-06 | Failure during financial posting rolls back stock effects. |
| AR-07 | Inventory Executor has no financial posting capability. |
| AR-08 | Financial Executor receives only scoped inventory authority for joint commands. |
| AR-09 | Stock Movement UPDATE and DELETE are rejected. |
| AR-10 | Product deletion cannot cascade-delete historical movements. |
| AR-11 | User deletion cannot erase historical actor evidence. |
| AR-12 | Correction creates reversal and replacement movements. |
| AR-13 | Direct SQL and bulk writes cannot bypass movement requirements. |
| AR-14 | Stock projection reconciles with movement history. |
| AR-15 | Modified schema or triggers disable protected posting. |
| AR-16 | Backup and restore preserve ledger and security objects. |
| AR-17 | Old executable writes are rejected after incompatible upgrade. |
| AR-18 | Same-user process threat is explicitly assessed beyond Windows ACLs. |

## TQ1 · Owner coordinates distinct guards

| ID | Required observation |
|---|---|
| TQ1-01 | Joint sale uses one writer and two disjoint scopes |
| TQ1-02 | Inventory-only count resolves no financial service |
| TQ1-03 | Shared engine cannot begin, save, commit or rollback |

## TQ2 · One owner, context, connection and transaction

| ID | Required observation |
|---|---|
| TQ2-01 | Capture equal context, handle and transaction across all stages |
| TQ2-02 | Generated IDs resolve without independent commits |
| TQ2-03 | Foreign tracked changes remain unsaved on owner flush |

## TQ3 · Nonpooled default-deny scoped guards

| ID | Required observation |
|---|---|
| TQ3-01 | Reject pooled or unregistered opens and initially deny both capabilities |
| TQ3-02 | Wrong table, key, phase or transaction denies mutation |
| TQ3-03 | Failed precommit revocation blocks commit and retires connection |
| TQ3-04 | Reopen and try stale key after cancellation, require denial |

## TQ4 · Immutable actor and dual timestamps

| ID | Required observation |
|---|---|
| ACT-01 | Manual movement persists actor ID and name |
| ACT-02 | Persist role snapshot, code and actor type |
| ACT-03 | Reject incomplete manual identity |
| ACT-04 | Automated action records explicit System identity |
| ACT-05 | Rename preserves historical name |
| ACT-06 | Role change preserves historical role |
| ACT-07 | Deactivation and attempted delete preserve ID and snapshot |
| ACT-08 | Backdated event keeps separate occurrence and recording times with no secrets |

## TQ5 · Atomic failure and keyed recovery

| ID | Required observation |
|---|---|
| TQ5-01 | Complete sale persists exactly one full graph |
| TQ5-02 | Stock exception rolls back earlier finance |
| TQ5-03 | Financial exception rolls back movements |
| TQ5-04 | Sequence exception leaves counter unchanged |
| TQ5-05 | Terminal audit failure leaves no posting |
| TQ5-06 | Lost acknowledgement resolves committed key without repost |
| TQ5-07 | Proven rollback permits authorized fresh retry |
| TQ5-08 | Inconclusive lookup blocks retry and shows reconciliation required |

## TQ6 · Database and domain integrity

| ID | Required observation |
|---|---|
| Q6-01 | Missing mandatory field fails NOT NULL |
| Q6-02 | Duplicate operation key cannot create a second result |
| Q6-03 | Invalid sign or inconsistent row fails CHECK |
| Q6-04 | Orphan allocation fails FK |
| Q6-05 | Direct mutation of immutable fact fails |
| Q6-06 | Compensation links exact target and preserves original |
| Q6-07 | Reject fractional paise and overflow |
| Q6-08 | Detect mismatched ledger and cache without reset |
| Q6-09 | Reject wrong owner and invalid funding references |
| Q6-10 | Missing critical trigger prevents posting |

## TQ7 · Verified recovery and scheduled backups

| ID | Required observation |
|---|---|
| Q7-01 | Observe daily automatic backup evidence |
| Q7-02 | Weekly separate protected copy survives primary loss |
| Q7-03 | Monthly archive verifies metadata |
| Q7-04 | Monthly isolated restore records outcome |
| Q7-05 | Committed WAL rows present in snapshot |
| Q7-06 | Unprivileged file access denied by ACL |
| Q7-07 | Restore blocks both writers and preserves safety backup |
| Q7-08 | Missing schema object or FK violation blocks reopening |
| Q7-09 | Restored stock, ledger and counters match baseline |
| Q7-10 | Restore audit survives and incompatible client cannot write |

## TQ8 · Serialize competing writes

| ID | Required observation |
|---|---|
| Q8-01 | Two windows cannot sell last unit twice |
| Q8-02 | Competing processes serialize write acquisition |
| Q8-03 | Busy timeout ends with clear UI outcome |
| Q8-04 | Stale master edit rejected by version |
| Q8-05 | No shared tracked entities between windows |
| Q8-06 | Retry obtains new context, connection and transaction |
| Q8-07 | Concurrent repayment and return conserve debt |
| Q8-08 | Stock count and sale reconcile at current quantity |
| Q8-09 | Concurrent same-key requests commit once |
| Q8-10 | Uncertain commit cannot trigger blind retry |

## TQ9 · Append-only audit and durable rejection outcome

| ID | Required observation |
|---|---|
| Q9-01 | Success has one linked terminal audit |
| Q9-02 | Audit UPDATE and DELETE fail |
| Q9-03 | Actor snapshot matches original action |
| Q9-04 | Adjustment and reversal require reasons |
| Q9-05 | Recovery and supervisor override require reasons |
| Q9-06 | Before and after or explicit delta reconciles |
| Q9-07 | Authentication secrets absent from evidence |
| Q9-08 | Committed rejection survives restart once |
| Q9-09 | Crash before rejection commit leaves no financial effects even if evidence absent |
| Q9-10 | Audit failure blocks resubmission pending reconciliation and missing seals are detected |

## TQ10 · Controlled compatible upgrades

| ID | Required observation |
|---|---|
| Q10-01 | Unsupported schema rejected before writing |
| Q10-02 | Missing migration ID detected |
| Q10-03 | Only operational boundary can migrate |
| Q10-04 | Unverified backup prevents upgrade |
| Q10-05 | Transactional migration failure preserves baseline |
| Q10-06 | Interrupted nontransactional upgrade stays offline until verified recovery |
| Q10-07 | Old executable cannot write upgraded store |
| Q10-08 | Compare indexes, triggers, FKs, stock and financial totals after upgrade |
| Q10-09 | Repeat guard suite with Debug and identified Release modules |
| Q10-10 | Retain upgrade and recovery evidence with version and outcome |
