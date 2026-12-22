# VyaparOS Phase 19A · Consolidated decision register · V3.2

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Architecture](Phase19AConsolidatedTechnicalArchitectureV3.2.md) · [Acceptance](Phase19AArchitectureAcceptanceCriteriaV3.2.md) · [Readiness](Phase19AImplementationReadinessV3.2.md) · [Traceability](Phase19AArchitectureTraceabilityMatrixV3.2.md) · [Audit report](Phase19AV3.2DocumentationAuditReport.md)

The [architecture](Phase19AConsolidatedTechnicalArchitectureV3.2.md) gives the binding detail for each statement. Dependencies identify interacting rules, not a build order. The evidence codes point to current observations in readiness. Implementation authorization is NOT AUTHORIZED for every row. No approval certifies a deployed control.

## Business policies

| ID | Decision | Approval | Rationale | Consequence | Dependencies | Acceptance | Implementation | Verification |
|---|---|---|---|---|---|---|---|---|
| BP-01 | Exact cumulative entitlement and final remainder | APPROVED — DESIGN ONLY | Avoid paise drift | Reject and reconcile excess | AD-02 TQ6 | CASE-A1–A4 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-02 | Independent original GST components | APPROVED — DESIGN ONLY | Preserve original tax | Unknown evidence stays unknown | AD-02 TQ6 | CASE-G1–G2 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-03 | Whole independent manual payout legs | APPROVED — DESIGN ONLY | Avoid ambiguous payment | Reject short confirmation | AD-05 TQ5 | CASE-P1–P2 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-04 | Hold unknown, retry only definitive failure | APPROVED — DESIGN ONLY | Prevent duplicate cash | Supervisor evidence controls resolution | AD-05 TQ9 | CASE-P3–P5 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-05 | Reviewed entry compensation only | APPROVED — DESIGN ONLY | Protect dependent postings | No automatic cascade | AD-02 TQ6 | CASE-C1–C3 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-06 | Separate recovery claim and receipt | APPROVED — DESIGN ONLY | Avoid fictitious funds | Only matched actual recovery can release backing | AD-05 TQ9 | CASE-R1–R2 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-07 | Wallet restricted to same ID | APPROVED — DESIGN ONLY | Preserve ownership | No transfer | AD-04 TQ6 | CASE-W1–W2 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-08 | Allow deactivation with balances | APPROVED — DESIGN ONLY | Preserve obligations | Block new business and control servicing | AD-04 TQ9 | CASE-I1–I3 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-09 | Individual supervisor-approved activation | APPROVED — DESIGN ONLY | Avoid invented history | Retain evidence and unique openings | AD-02 TQ6 | CASE-L1–L3 | NOT VERIFIED (E3) | OUTSTANDING |
| BP-10 | Linked return and separate sale | APPROVED — DESIGN ONLY | Independent outcomes | Preserve return on sale failure | AD-05 TQ5 | CASE-E1–E2 | NOT VERIFIED (E3) | OUTSTANDING |

## Core decisions

| ID | Decision | Approval | Rationale | Consequence | Dependencies | Acceptance | Implementation | Verification |
|---|---|---|---|---|---|---|---|---|
| AD-01 | Movement-backed stock with independent authority | APPROVED — DESIGN ONLY | Explain every delta | Joint atomicity and permanent history | AG-01 AG-02 | AR-01–14 | NOT VERIFIED (E4) | OUTSTANDING |
| AD-02 | Executor owns financial sequences and success audit | APPROVED — DESIGN ONLY | Prevent partial saves | No shared tracker flush | TQ2 TQ9 | V05 | NOT VERIFIED (E2) | OUTSTANDING |
| AD-03 | Task-specific operational boundary | APPROVED — DESIGN ONLY | Limit elevated access | No posting capability | AG-03 TQ7 | V08 | NOT VERIFIED (E5) | OUTSTANDING |
| AD-04 | General DI limited to ordinary CRUD | APPROVED — DESIGN ONLY | Stop alternate writers | Guard EF, raw and bulk DML | TQ3 | V02 | NOT VERIFIED (E1) | OUTSTANDING |
| AD-05 | Exclusive typed financial executor | APPROVED — DESIGN ONLY | Contain authority | No ambient or exported capability | TQ1 TQ2 | V01 | NOT VERIFIED (E1) | OUTSTANDING |

## Gap resolutions

| ID | Decision | Approval | Rationale | Consequence | Dependencies | Acceptance | Implementation | Verification |
|---|---|---|---|---|---|---|---|---|
| AG-01 | Independent inventory executor and shared staging engine | APPROVED — DESIGN ONLY | Avoid financial dependency | Owner alone saves and commits | TQ1 TQ2 | AR-07–08 | NOT VERIFIED (E4) | OUTSTANDING |
| AG-02 | Immutable movement and attribution | APPROVED — DESIGN ONLY | Preserve history | Restrict FKs, reverse and replace | TQ4 TQ6 | AR-09–14 | NOT VERIFIED (E4) | OUTSTANDING |
| AG-03 | ACL, manifest, compatibility and process controls | APPROVED — DESIGN ONLY | Protect files and schema | Assess same-user threats separately | TQ3 TQ10 | AR-15–18 | NOT VERIFIED (E5) | OUTSTANDING |

## Technical questions

| ID | Decision | Approval | Rationale | Consequence | Dependencies | Acceptance | Implementation | Verification |
|---|---|---|---|---|---|---|---|---|
| TQ1 | Owner coordinates distinct guards | APPROVED — DESIGN ONLY | Prevent cross-authority writes | Shared engine stages only | AG-01 | TQ1-01–03 | NOT VERIFIED (E4) | OUTSTANDING |
| TQ2 | One owner, context, connection and transaction | APPROVED — DESIGN ONLY | Avoid independent commits | Staged owner saves, fresh retries | AD-02 | TQ2-01–03 | NOT VERIFIED (E2) | OUTSTANDING |
| TQ3 | Nonpooled default-deny scoped guards | APPROVED — DESIGN ONLY | Prevent stale capability | Revoke twice and retire on failure | AG-03 | TQ3-01–04 | NOT VERIFIED (E6) | OUTSTANDING |
| TQ4 | Immutable actor and dual timestamps | APPROVED — DESIGN ONLY | Keep attribution stable | Require complete manual evidence | AG-02 | ACT-01–08 | NOT VERIFIED (E4) | OUTSTANDING |
| TQ5 | Atomic failure and keyed recovery | APPROVED — DESIGN ONLY | Avoid duplicated posting | Reconcile before retry | AD-05 | TQ5-01–08 | NOT VERIFIED (E2) | OUTSTANDING |
| TQ6 | Database and domain integrity | APPROVED — DESIGN ONLY | Block invalid facts | Constrain rows and reconcile totals | AD-01 | Q6-01–10 | NOT VERIFIED (E3) | OUTSTANDING |
| TQ7 | Verified recovery and scheduled backups | APPROVED — DESIGN ONLY | Recover consistent history | Block both writers during restore | AD-03 | Q7-01–10 | NOT VERIFIED (E5) | OUTSTANDING |
| TQ8 | Serialize competing writes | APPROVED — DESIGN ONLY | Prevent stale decisions | Bound waits and show conflicts | TQ2 | Q8-01–10 | NOT VERIFIED (E1) | OUTSTANDING |
| TQ9 | Append-only audit and durable rejection outcome | APPROVED — DESIGN ONLY | Distinguish rejected and committed commands | Accept precommit gap, reconcile logging failures | TQ4 | Q9-01–10 | NOT VERIFIED (E2) | OUTSTANDING |
| TQ10 | Controlled compatible upgrades | APPROVED — DESIGN ONLY | Prevent obsolete writers | Verify Debug and distributed Release | TQ7 | Q10-01–10 | NOT VERIFIED (E7) | OUTSTANDING |

## V3.2 clarification register

The following are documentation dispositions and outstanding proposals. None adds to the 28 approvals. Inclusive ranges use the row's CR prefix.

| Contract | Documentation resolution | Prerequisite | Evidence required | Criteria | Implementation authorization | Verification |
|---|---|---|---|---|---|---|
| CR-01 | Outcome exclusivity specified. Crash discovery and replacement-key prevention remain OPEN | Approve durable admission, lineage witness and hold protocol | E2, E5 · canonical vectors, competing commits and restart records | CR-01-01–12 | NOT AUTHORIZED | NOT VERIFIED |
| CR-02 | Manual identity and walk-in distinction specified | Approve trusted session source, revocation ordering and automation allowlist | E3, E4 · authentication and immutable attribution traces | CR-02-01–07 | NOT AUTHORIZED | NOT VERIFIED |
| CR-03 | Executor boundaries specified. Mixed fields OPEN | Approve ownership by operation, sequence key and column | E1–E4 · source manifest, SQL and transaction traces | CR-03-01–11 | NOT AUTHORIZED | NOT VERIFIED |
| CR-04 | Restrictive history specified. Legacy treatment requires evidence | Review rebuild, conflict quarantine and activation cutover | E4 · original row map, FK and trigger parity, quantity ledger | CR-04-01–09 | NOT AUTHORIZED | NOT VERIFIED |
| CR-05 | Guard lifecycle specified. Hostile same-user isolation OPEN | Review callback, isolation and actual distribution | E1, E6, E7 · handle lifecycle, loaded hashes and adversarial probes | CR-05-01–09 | NOT AUTHORIZED | NOT VERIFIED |
| CR-06 | Recovery states specified. Durable coordination OPEN | Approve external journal, fencing, asset promotion and recovery authority | E5, E7 · crash drills, prior-client denial and active generation proof | CR-06-01–12 | NOT AUTHORIZED | NOT VERIFIED |
