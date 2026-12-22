# VyaparOS Phase 19A · Architecture traceability matrix · V3.2

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Architecture](Phase19AConsolidatedTechnicalArchitectureV3.2.md) · [Decisions](Phase19AConsolidatedDecisionRegisterV3.2.md) · [Acceptance](Phase19AArchitectureAcceptanceCriteriaV3.2.md) · [Readiness](Phase19AImplementationReadinessV3.2.md) · [Audit report](Phase19AV3.2DocumentationAuditReport.md)

Follow each policy through the controlling boundary and technical rule to the [acceptance catalog](Phase19AArchitectureAcceptanceCriteriaV3.2.md). E1–E7 refer to the [readiness evidence ledger](Phase19AImplementationReadinessV3.2.md). These references identify current code or missing proof. Every target remains NOT VERIFIED. Legacy policy Dn maps to BP-n in numeric order.

## Primary rules and secondary controls

Each BP itself controls the business result. AD-05 enforces typed posting, AD-02 controls audit and sequence and AD-04 excludes ordinary writers. No CR replaces the domain rule. The assessment refers to the V3.1 policy-to-CR column. All evidence is required, not yet obtained.

| Policy | Primary technical dependency | Direct criteria | Secondary CR | Assessment of earlier link |
|---|---|---|---|---|
| BP-01 | AD-05 · TQ6 · exact cumulative budget | CASE-A1, CASE-A2, CASE-A3, CASE-A4 | CR-01 | Partial. Rejection records excess, but does not calculate entitlement. |
| BP-02 | AD-05 · TQ6 · original components | CASE-G1, CASE-G2 | CR-03 | Partial. Writer ownership protects snapshots, not the component calculation or statutory eligibility. |
| BP-03 | AD-05 · TQ6 · indivisible legs | CASE-P1, CASE-P2 | CR-05 | Secondary only. A connection guard cannot prove whole-leg consumption. |
| BP-04 | AD-05 · TQ9 · evidenced resolution | CASE-P3, CASE-P4, CASE-P5 | CR-01, CR-02 | Partial. Local commit uncertainty differs from nonpayment. Supervisor evidence controls the external outcome. |
| BP-05 | AD-05 · TQ6 · dependency review | CASE-C1, CASE-C2, CASE-C3 | CR-04 | Invalid as general dependency. Stock correction applies only if stock changes. Consumed wallet requires financial compensation. |
| BP-06 | AD-05 · TQ6, TQ9 · receipt-backed release | CASE-R1, CASE-R2 | CR-03 | Partial. Routing cannot demonstrate actual money received. |
| BP-07 | AD-05 · TQ6 · owner equality | CASE-W1, CASE-W2 | CR-02 | Invalid as owner test. The operator and wallet customer are distinct. |
| BP-08 | AD-05 · TQ6, TQ9 · lifecycle and permission | CASE-I1, CASE-I2, CASE-I3 | CR-02 | Partial. Authentication does not establish lifecycle eligibility. |
| BP-09 | AD-05 · TQ6, TQ9 · evidenced activation | CASE-L1, CASE-L2, CASE-L3 | CR-06 | Invalid as activation rule. Restore lineage matters during recovery only. |
| BP-10 | AD-05 · TQ2, TQ5 · separate commits | CASE-E1, CASE-E2 | CR-04, CR-01 | Partial. Movement integrity supports each leg without defining exchange independence. |

CR-03 governs any persisted policy result. CR-01 protects local terminal exclusivity. CR-02 applies to all manual actors. CR-04 applies to quantity changes. CR-05 covers connection isolation. CR-06 governs recovery and schema transitions. These are secondary to domain calculations. V3.1 repeated AD-05 on BP-03, BP-04, BP-06 and BP-10. Those repetitions add no dependency. Case families remain primary even where a technical case contributes a secondary check.

## Exact coverage and evidence index

Each listed ID inherits its row's required evidence plus the acceptance stimulus and expected outcome. For each retain the fixture baseline, actor and command where applicable, actual observations and reviewed comparison. E1–E7 point to source or evidence gaps, not test results. All rows are NOT VERIFIED. Legacy SQLite Q1 cases are distinct from TQ1. CR workstream cases supplement the underlying decisions.

| Criteria | Controlling decisions | Inspection evidence | Required capture |
|---|---|---|---|
| CASE-A1, CASE-A2, CASE-A3, CASE-A4 | BP-01 · AD-05 · TQ6 · exact cumulative budget | E3, E2 | Budget, ranked remainders and consumed paise |
| CASE-G1, CASE-G2 | BP-02 · AD-05 · TQ6 · original components | E3, E2 | Original per-line tax and cumulative deltas |
| CASE-P1, CASE-P2 | BP-03 · AD-05 · TQ6 · indivisible legs | E3, E2 | Leg totals and reserved versus consumed funding |
| CASE-P3, CASE-P4, CASE-P5 | BP-04 · AD-05 · TQ9 · evidenced resolution | E3, E2 | Attempt chain, reservation and supervisor evidence |
| CASE-C1, CASE-C2, CASE-C3 | BP-05 · AD-05 · TQ6 · dependency review | E3, E2 | Original, dependency graph and compensation IDs |
| CASE-R1, CASE-R2 | BP-06 · AD-05 · TQ6, TQ9 · receipt-backed release | E3, E2 | Confirmed payout, claim, matched receipt and capacity |
| CASE-W1, CASE-W2 | BP-07 · AD-05 · TQ6 · owner equality | E3, E2 | Wallet lot owner and target invoice customer IDs |
| CASE-I1, CASE-I2, CASE-I3 | BP-08 · AD-05 · TQ6, TQ9 · lifecycle and permission | E3, E2 | Status, allowed servicing, denied new business and balances |
| CASE-L1, CASE-L2, CASE-L3 | BP-09 · AD-05 · TQ6, TQ9 · evidenced activation | E3, E2 | Balance provenance, supervisor and unique opening |
| CASE-E1, CASE-E2 | BP-10 · AD-05 · TQ2, TQ5 · separate commits | E3, E2 | Two keys, common reference and separate terminal records |
| CASE-F1, CASE-F2, CASE-F3, CASE-F4, CASE-F5, CASE-X4 | AD-05 TQ6 | E3 | Origin credit, allocation, projection, receipt and source totals |
| CASE-X1, CASE-X2, CASE-X3 | AD-02 TQ5 TQ8 | E1 E2 | Replay, rollback and contender traces |
| FACT-A1, FACT-A2, FACT-A3 | AD-04 AD-05 TQ3 | E1 E6 | Factory allowlist, negative SQL and capability logs |
| FACT-A4, FACT-A5, FACT-A8, FACT-A9 | AD-05 TQ2 TQ5 TQ8 | E1 E2 E4 | Owner resources, recovery lineage and winning versions |
| FACT-A6, FACT-A7, FACT-A10 | AD-03 AG-03 TQ10 | E5 E7 | Operational handles, old client denial and module inventory |
| Q1-01, Q1-02, Q1-03 | AD-02 TQ2 TQ5 | E1 E2 | Ordered EF graph and injected rollback traces |
| Q1-04, Q1-05 | AD-02 TQ9 | E2 | Rejection key and crash evidence |
| Q1-06, Q1-07 | AD-04 AG-03 TQ3 | E6 E7 | SQL probes, callbacks and physical close events |
| Q1-08, Q1-09, Q1-10 | AD-05 TQ5 TQ8 | E1 E2 | Wait bounds and concurrent result seals |
| Q1-11 | BP-06 TQ6 | E3 | Receipt match and single release |
| Q1-12 | AD-03 TQ10 | E5 E7 | Migration manifest and recovery journal |
| V01, V02, V03, V07 | AD-04 TQ3 | E1 E6 | Settings, SQL, callback and cleanup trace |
| V04, V05 | AD-02 TQ2 | E2 | Owner identity and atomic counters |
| V06 | AD-01 AG-02 | E4 | Movement and failure ledger |
| V08, V09, V12, V15 | AD-03 TQ7 TQ10 | E5 E7 | Distribution and operational recovery records |
| V10, V11 | AD-05 TQ5 TQ8 | E1 E2 | Contender and reconciliation logs |
| V13 | AD-02 TQ9 | E2 | Committed rejection or hold |
| V14 | BP-01 through BP-10 TQ6 | E3 | Full CASE evidence below each policy |
| AR-01, AR-02, AR-03, AR-04, AR-05, AR-06, AR-07, AR-08 | AD-01 AG-01 TQ1 | E4 | Dual-scope denials and joint atomicity |
| AR-09, AR-10, AR-11, AR-12, AR-13, AR-14 | AG-02 TQ6 | E4 | FK, movement and projection comparisons |
| AR-15, AR-16, AR-17, AR-18 | AG-03 TQ7 TQ10 | E5 E7 | Manifest, backup, compatibility and threat review |
| TQ1-01, TQ1-02, TQ1-03 | AG-01 TQ1 | E4 | Joint resource and capability trace |
| TQ2-01, TQ2-02, TQ2-03 | AD-02 TQ2 | E2 | Tracker, handle, transaction and save log |
| TQ3-01, TQ3-02, TQ3-03, TQ3-04 | AD-04, AG-03 TQ3 | E6 | Guard failure and retirement trace |
| ACT-01, ACT-02, ACT-03, ACT-04, ACT-05, ACT-06, ACT-07, ACT-08 | AG-02 TQ4 | E4 | Frozen identity and permission records |
| TQ5-01, TQ5-02, TQ5-03, TQ5-04, TQ5-05, TQ5-06, TQ5-07, TQ5-08 | AD-05 TQ5 | E2 | Crash, rollback and seal comparison |
| Q6-01, Q6-02, Q6-03, Q6-04, Q6-05, Q6-06, Q6-07, Q6-08, Q6-09, Q6-10 | AD-01, AD-05 TQ6 | E3 | Constraint denials and reconciliation totals |
| Q7-01, Q7-02, Q7-03, Q7-04, Q7-05, Q7-06, Q7-07, Q7-08, Q7-09, Q7-10 | AD-03 TQ7 | E5 | Snapshot schedule, restore and release records |
| Q8-01, Q8-02, Q8-03, Q8-04, Q8-05, Q8-06, Q8-07, Q8-08, Q8-09, Q8-10 | AD-05 TQ8 | E1 | Racing versions, waits and contention outcome |
| Q9-01, Q9-02, Q9-03, Q9-04, Q9-05, Q9-06, Q9-07, Q9-08, Q9-09, Q9-10 | AD-02 TQ9 | E2 | Append-only terminal audit and fault records |
| Q10-01, Q10-02, Q10-03, Q10-04, Q10-05, Q10-06, Q10-07, Q10-08, Q10-09, Q10-10 | AD-03, AG-03 TQ10 | E7 | Migration parity, client denials and module hashes |
| CR-01-01, CR-01-02, CR-01-03, CR-01-04, CR-01-05, CR-01-06, CR-01-07, CR-01-08, CR-01-09, CR-01-10, CR-01-11, CR-01-12 | CR-01 AD-02, AD-05, TQ2, TQ5, TQ9 | E2, E5 | canonical vectors, competing commits and restart records |
| CR-02-01, CR-02-02, CR-02-03, CR-02-04, CR-02-05, CR-02-06, CR-02-07 | CR-02 TQ4, AG-02, AD-05 | E3, E4 | authentication and immutable attribution traces |
| CR-03-01, CR-03-02, CR-03-03, CR-03-04, CR-03-05, CR-03-06, CR-03-07, CR-03-08, CR-03-09, CR-03-10, CR-03-11 | CR-03 AD-01–05, AG-01, TQ1–3 | E1–E4 | source manifest, SQL and transaction traces |
| CR-04-01, CR-04-02, CR-04-03, CR-04-04, CR-04-05, CR-04-06, CR-04-07, CR-04-08, CR-04-09 | CR-04 AD-01, AG-01, AG-02, TQ4, TQ6 | E4 | original row map, FK and trigger parity, quantity ledger |
| CR-05-01, CR-05-02, CR-05-03, CR-05-04, CR-05-05, CR-05-06, CR-05-07, CR-05-08, CR-05-09 | CR-05 AD-04, AD-05, AG-03, TQ3, TQ10 | E1, E6, E7 | handle lifecycle, loaded hashes and adversarial probes |
| CR-06-01, CR-06-02, CR-06-03, CR-06-04, CR-06-05, CR-06-06, CR-06-07, CR-06-08, CR-06-09, CR-06-10, CR-06-11, CR-06-12 | CR-06 AD-03, AG-03, TQ7, TQ10 | E5, E7 | crash drills, prior-client denial and active generation proof |
