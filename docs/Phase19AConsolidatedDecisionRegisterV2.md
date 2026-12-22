# VyaparOS — Phase 19A Consolidated Decision Register v2

Companion to [Technical Architecture v2](Phase19AConsolidatedTechnicalArchitectureV2.md). Sections and V IDs refer to that document. The owner consolidation directive and [policy register](Phase19ADecisionRegister.md) establish approved requirements. Approval of a boundary confers no implementation permission.

## Approved business policy

| ID | Binding decision | Architecture | Planned checks in [readiness](Phase19AImplementationReadiness.md) |
|---|---|---|---|
| D1 | R1 budgets, cumulative exact rational paise, half away from zero, exact final remainder and logged excess rejection | §§4,14,18 | A1–A4 |
| D2 | Original CGST, SGST and IGST independently cumulative and rounded half away, no guessing or automatic statutory eligibility | §§4,18 | G1–G2 |
| D3 | Multiple independent whole manual payout legs only | §§4,18 | P1–P2 |
| D4 | Retry definitive failure with authority. Unknown retains reservation until supervisor evidence | §§16,18 | P3–P5 |
| D5 | Preserve originals and review entry-level compensation without automatic cascades | §§8,19 | C1–C3 |
| D6 | Immutable paid fact, distinct claim and receipt. No funding release before actual recovery | §18 | R1–R2 |
| D7 | Wallet only for identical Customer ID, no transfers | §§4,18 | W1–W2 |
| D8 | Deactivate despite balances, block new sales and credit, preserve controlled existing servicing | §§4,16 | I1–I3 |
| D9 | Individual evidence, supervisor approval, unknown stays unresolved, unique opening activation | §17 | L1–L3 |
| D10 | Two linked exchange operations, independent sale outcome | §§18–19 | E1–E2 |

Gross debt governs collection. Origin debt takes priority across the full benefit. Other invoices require explicit authorization. Preserve funding and entitlement once, separate wallet and debt, frozen history and benefit-only follow-ups. See F1–F5 and X1–X4.

## Approved technical architecture

| ID | Requirement | Evidence gate |
|---|---|---|
| A | Separate inventory authority, immutable movements for every change, inverse and replacement corrections, joint transaction for combined effects | §§7–8, V04, V06, V10 |
| B | Executor owns financial counters and terminal audit, no unrelated tracker saves | §9, V04–V05 |
| C | Task-limited operational access, no posting rights, verified backup and restore including FK validation | §§11,15, V08, V15 |
| D | Ordinary DI never arms and cannot bypass typed commands | §12, V01–V02, V09 |
| E | Exclusive executor owns private connection, guard, transaction, posting, cleanup and uncertainty handling | §§7,10,13, V03–V04, V07, V11 |
| RA | Rejection durable after commit, precommit crash gap accepted. Audit failure blocks posting and requires reconciliation before resubmission | §14, V13 |

## Conditional technical findings and conflicts

| Evidence | Status and disposition |
|---|---|
| [Q1 review](Phase19AQ1SQLiteFinancialIntegrityReview.md) | Conditional. Prefer dependent terminal result over mutable parent and savepoint isolation over separate rejection transaction. Both remain proposals. RA closes the durability-policy question. |
| [Provider experiments](Phase19AQ1Condition1ProviderEvidence.md) | Conditional. Debug pooling leaked authority. Nine isolated cleanup paths passed. Production integration and release remain unverified. |
| [Factory audit](Phase19AQ1Condition1FactoryEnforcementAudit.md) | Blocked for production closure. 93 direct saves across 35 files reconfirmed. General financial writes and independent helper saves remain. |
| Stock history | Current cascade and actor-null behavior conflict with immutable provenance. A mandates preservation. Restrictive FKs and snapshots are proposed mechanisms. |

## Outstanding decisions and authorization

Q1 requires evidence for V01–V13 and V15 including Q1-06, Q1-07, stock guards and actual release identity. Q2 covers payout exceptions and recovery matching. Q3 covers role and workflow details. Q4 requires separate statutory verification. See §21 and V14. These questions do not reopen D1–D10 or A–E.

**READY WITH CONDITIONS** for technical review. **Implementation authorization withheld.** Separate explicit authorization is required before starting Phase 19A-1. No source, schema or release change is approved by this register.
