# VyaparOS Phase 19A · Architecture traceability matrix · V3.1

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Architecture](Phase19AConsolidatedTechnicalArchitectureV3.1.md) · [Decisions](Phase19AConsolidatedDecisionRegisterV3.1.md) · [Acceptance](Phase19AArchitectureAcceptanceCriteriaV3.1.md) · [Readiness](Phase19AImplementationReadinessV3.1.md) · [Conflict report](Phase19AConflictResolutionReportV3.1.md)

Follow each policy through the controlling boundary and technical rule to the [acceptance catalog](Phase19AArchitectureAcceptanceCriteriaV3.1.md). E1–E7 refer to the [readiness evidence ledger](Phase19AImplementationReadinessV3.1.md). These references identify current code or missing proof. Every target remains NOT VERIFIED. Legacy policy Dn maps to BP-n in numeric order.

## Policy chains

| Policy | Architecture | Technical questions | Acceptance | Evidence and required proof |
|---|---|---|---|---|
| BP-01 · Exact cumulative entitlement and final remainder | AD-02, AD-05 | TQ6, TQ2 | CASE-A1–A4, CASE-F1–F4 | E3 + E2 · budget and credit reconciliation |
| BP-02 · Independent original GST components | AD-02, AD-05 | TQ6, TQ2 | CASE-G1–G2, Q6-07 | E3 + E2 · snapshot component reversals |
| BP-03 · Whole independent manual payout legs | AD-05, AD-05 | TQ5, TQ2 | CASE-P1–P2, Q1-10 | E3 + E2 · leg and full consumption |
| BP-04 · Hold unknown, retry only definitive failure | AD-05, AD-05 | TQ9, TQ2 | CASE-P3–P5, Q9-05 | E3 + E2 · evidence and frozen reservation |
| BP-05 · Reviewed entry compensation only | AD-02, AD-05 | TQ6, TQ2 | CASE-C1–C3, Q6-06 | E3 + E2 · original and linked compensation |
| BP-06 · Separate recovery claim and receipt | AD-05, AD-05 | TQ9, TQ2 | CASE-R1–R2, Q1-11 | E3 + E2 · claim, receipt and bounded release |
| BP-07 · Wallet restricted to same ID | AD-04, AD-05 | TQ6, TQ2 | CASE-W1–W2, CASE-X3 | E3 + E2 · matching lot owner |
| BP-08 · Allow deactivation with balances | AD-04, AD-05 | TQ9, TQ2 | CASE-I1–I3, Q9-03 | E3 + E2 · status and servicing permissions |
| BP-09 · Individual supervisor-approved activation | AD-02, AD-05 | TQ6, TQ2 | CASE-L1–L3, Q6-08 | E3 + E2 · activation key and supervisor evidence |
| BP-10 · Linked return and separate sale | AD-05, AD-05 | TQ5, TQ2 | CASE-E1–E2, TQ5-06 | E3 + E2 · linked independent outcomes |

## Cross-cutting coverage

| Applicability | Decisions | Questions | Acceptance | Evidence to collect |
|---|---|---|---|---|
| Debt and funding | AD-02, AD-05 | TQ5, TQ6 | CASE-F1–F5, CASE-X4, Q1-11 | E3 · before and after debt and source journals |
| Replay and contention | AD-05 | TQ5, TQ8 | CASE-X1–X3, Q1-08–10, V10–11 | E1, E2 · competing writer and restart traces |
| EF and native isolation | AD-04, AD-05, AG-03 | TQ2, TQ3 | FACT-A1–A10, Q1-06–07, V01–04, V07 | E1, E6 · static ownership and handle logs |
| Atomic posting and denials | AD-02, AD-05 | TQ2, TQ5, TQ9 | Q1-01–05, V05, V13–14 | E2, E3 · sequence and seal counts |
| Stock and attribution | AD-01, AG-01, AG-02 | TQ1, TQ4, TQ6 | AR-01–14, V06 | E4 · movement totals and preserved actors |
| Operations and release | AD-03, AG-03 | TQ7, TQ10 | AR-15–18, Q1-12, V08–09, V12, V15 | E5, E7 · recovery and compatibility records |

## Technical coverage by boundary

| Decision | Technical rule | Exact case IDs | Evidence |
|---|---|---|---|
| AG-01 | TQ1 · Owner coordinates distinct guards | TQ1-01, TQ1-02, TQ1-03 | E4 · Shared engine stages only |
| AD-02 | TQ2 · One owner, context, connection and transaction | TQ2-01, TQ2-02, TQ2-03 | E2 · Staged owner saves, fresh retries |
| AD-04, AG-03 | TQ3 · Nonpooled default-deny scoped guards | TQ3-01, TQ3-02, TQ3-03, TQ3-04 | E6 · Revoke twice and retire on failure |
| AG-02 | TQ4 · Immutable actor and dual timestamps | ACT-01, ACT-02, ACT-03, ACT-04, ACT-05, ACT-06, ACT-07, ACT-08 | E4 · Require complete manual evidence |
| AD-05 | TQ5 · Atomic failure and keyed recovery | TQ5-01, TQ5-02, TQ5-03, TQ5-04, TQ5-05, TQ5-06, TQ5-07, TQ5-08 | E2 · Reconcile before retry |
| AD-01, AD-05 | TQ6 · Database and domain integrity | Q6-01, Q6-02, Q6-03, Q6-04, Q6-05, Q6-06, Q6-07, Q6-08, Q6-09, Q6-10 | E3 · Constrain rows and reconcile totals |
| AD-03 | TQ7 · Verified recovery and scheduled backups | Q7-01, Q7-02, Q7-03, Q7-04, Q7-05, Q7-06, Q7-07, Q7-08, Q7-09, Q7-10 | E5 · Block both writers during restore |
| AD-05 | TQ8 · Serialize competing writes | Q8-01, Q8-02, Q8-03, Q8-04, Q8-05, Q8-06, Q8-07, Q8-08, Q8-09, Q8-10 | E1 · Bound waits and show conflicts |
| AD-02 | TQ9 · Append-only audit and durable rejection outcome | Q9-01, Q9-02, Q9-03, Q9-04, Q9-05, Q9-06, Q9-07, Q9-08, Q9-09, Q9-10 | E2 · Accept precommit gap, reconcile logging failures |
| AD-03, AG-03 | TQ10 · Controlled compatible upgrades | Q10-01, Q10-02, Q10-03, Q10-04, Q10-05, Q10-06, Q10-07, Q10-08, Q10-09, Q10-10 | E7 · Verify Debug and distributed Release |

## V3.1 policy to evidence paths

Each CR identifier names the same contract in architecture and the conflict report. E codes resolve in readiness. Each policy also inherits all six cross-cutting controls where the operation touches their boundary. Ranges include both ends.

| Policy | Architecture | Conflict | Contract | Criteria | Source evidence | Verification |
|---|---|---|---|---|---|---|
| BP-01 | AD-02 TQ6 | CR-01 | The Financial Command Executor owns either one rejection or one success in the same unique key space. | CASE-A1–A4, CR-01-01–08 | E2 | NOT VERIFIED |
| BP-02 | AD-02 TQ6 | CR-03 | Only the appropriate executor persists protected effects. Shared planners never save. | CASE-G1–G2, CR-03-01–08 | E1–E4 | NOT VERIFIED |
| BP-03 | AD-05 TQ5 | CR-05 | Separate inactive physical-handle guards and retire on failure. | CASE-P1–P2, CR-05-01–08 | E1, E6, E7 | NOT VERIFIED |
| BP-04 | AD-05 TQ9 | CR-01 | The Financial Command Executor owns either one rejection or one success in the same unique key space. | CASE-P3–P5, CR-01-01–08 | E2 | NOT VERIFIED |
| BP-05 | AD-02 TQ6 | CR-04 | Restrict both parent deletes and preserve movement, actor and reversal provenance. | CASE-C1–C3, CR-04-01–07 | E4 | NOT VERIFIED |
| BP-06 | AD-05 TQ9 | CR-03 | Only the appropriate executor persists protected effects. Shared planners never save. | CASE-R1–R2, CR-03-01–08 | E1–E4 | NOT VERIFIED |
| BP-07 | AD-04 TQ6 | CR-02 | Walk-in refers only to the customer. Authenticate every manual operator. | CASE-W1–W2, CR-02-01–06 | E3, E4 | NOT VERIFIED |
| BP-08 | AD-04 TQ9 | CR-02 | Walk-in refers only to the customer. Authenticate every manual operator. | CASE-I1–I3, CR-02-01–06 | E3, E4 | NOT VERIFIED |
| BP-09 | AD-02 TQ6 | CR-06 | Operations never arm guards. Reopen only on verified recovery. | CASE-L1–L3, CR-06-01–09 | E5, E7 | NOT VERIFIED |
| BP-10 | AD-05 TQ5 | CR-04 | Restrict both parent deletes and preserve movement, actor and reversal provenance. | CASE-E1–E2, CR-04-01–07 | E4 | NOT VERIFIED |

| Shared control | Architecture | Contract | Additional criteria | Evidence | Verification |
|---|---|---|---|---|---|
| CR-01 | AD-02, AD-05, TQ2, TQ5, TQ9 | Terminal outcome ownership | CR-01-01–08 | E2 | NOT VERIFIED |
| CR-02 | TQ4, AG-02, AD-05 | Attribution | CR-02-01–06 | E3, E4 | NOT VERIFIED |
| CR-03 | AD-01–05, AG-01, TQ1–3 | Writer routing | CR-03-01–08 | E1–E4 | NOT VERIFIED |
| CR-04 | AD-01, AG-01, AG-02, TQ4, TQ6 | Movement history | CR-04-01–07 | E4 | NOT VERIFIED |
| CR-05 | AD-04, AD-05, AG-03, TQ3, TQ10 | Guard lifecycle | CR-05-01–08 | E1, E6, E7 | NOT VERIFIED |
| CR-06 | AD-03, AG-03, TQ7, TQ10 | Operational recovery | CR-06-01–09 | E5, E7 | NOT VERIFIED |
