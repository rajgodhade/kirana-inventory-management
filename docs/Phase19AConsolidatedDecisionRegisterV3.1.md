# VyaparOS Phase 19A · Consolidated decision register · V3.1

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Architecture](Phase19AConsolidatedTechnicalArchitectureV3.1.md) · [Acceptance](Phase19AArchitectureAcceptanceCriteriaV3.1.md) · [Readiness](Phase19AImplementationReadinessV3.1.md) · [Traceability](Phase19AArchitectureTraceabilityMatrixV3.1.md) · [Conflict report](Phase19AConflictResolutionReportV3.1.md)

The [architecture](Phase19AConsolidatedTechnicalArchitectureV3.1.md) gives the binding detail for each statement. Dependencies identify interacting rules, not a build order. The evidence codes point to current observations in readiness. Implementation authorization is NOT AUTHORIZED for every row. No approval certifies a deployed control.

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

## Clarifications outside the 28 approvals

RESOLVED applies only to the documentation contract. All implementation and runtime evidence gates remain OUTSTANDING. Proposed mechanisms have no separate approval.

| Contract | Resolution | Scope and impact | Verification |
|---|---|---|---|
| CR-01 · Terminal outcome ownership | RESOLVED · The Financial Command Executor owns either one rejection or one success in the same unique key space. | AD-02, AD-05, TQ2, TQ5, TQ9 unchanged | NOT VERIFIED · Prove unique terminal storage, payload canonicalization and restart holds. |
| CR-02 · Attribution | RESOLVED · Walk-in refers only to the customer. Authenticate every manual operator. | TQ4, AG-02, AD-05 unchanged | NOT VERIFIED · Bind trusted sessions to both executors and define the genuine automation allowlist. |
| CR-03 · Writer routing | RESOLVED · Only the appropriate executor persists protected effects. Shared planners never save. | AD-01–05, AG-01, TQ1–3 unchanged | NOT VERIFIED · Approve per-field manifest and mixed procurement routing, then migrate every producer and isolate helpers. |
| CR-04 · Movement history | RESOLVED · Restrict both parent deletes and preserve movement, actor and reversal provenance. | AD-01, AG-01, AG-02, TQ4, TQ6 unchanged | NOT VERIFIED · Rehearse restrictive rebuild, legacy evidence preservation and quantity validation. |
| CR-05 · Guard lifecycle | RESOLVED · Separate inactive physical-handle guards and retire on failure. | AD-04, AD-05, AG-03, TQ3, TQ10 unchanged | NOT VERIFIED · Obtain real distribution and review callback safety and local process threat disposition. |
| CR-06 · Operational recovery | RESOLVED · Operations never arm guards. Reopen only on verified recovery. | AD-03, AG-03, TQ7, TQ10 unchanged | NOT VERIFIED · Rehearse interruption, prior clients, restoration, scheduled retention and external evidence. |
