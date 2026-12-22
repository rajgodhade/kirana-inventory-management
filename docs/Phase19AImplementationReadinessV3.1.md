# VyaparOS Phase 19A · Implementation readiness · V3.1

**APPROVED — DESIGN ONLY** · Implementation authorization **NOT AUTHORIZED** · Verification of target behavior **OUTSTANDING**

[Architecture](Phase19AConsolidatedTechnicalArchitectureV3.1.md) · [Decisions](Phase19AConsolidatedDecisionRegisterV3.1.md) · [Acceptance](Phase19AArchitectureAcceptanceCriteriaV3.1.md) · [Traceability](Phase19AArchitectureTraceabilityMatrixV3.1.md) · [Conflict report](Phase19AConflictResolutionReportV3.1.md)

## Decision boundary

**BLOCKED for implementation and production.** The current brief approves 10 business policies, 5 core decisions, 3 gap resolutions and 10 technical answers. Approval is complete at design level. There is no authorization to build, test, deploy or change data.

## Inspection baseline · 22 December 2026

Root `D:/New folder/app/kirana-inventory-management`, branch `dev`, HEAD `8e0ea68934b640d1b0298a4a42127361bffd2096`. No tracked changes or staged files at entry. Fifteen untracked Markdown files were present. The ten supporting documents below were previously reviewed and the five V3 originals were reread and reviewed from the working tree. The V3 baseline comprises [Phase19AConsolidatedTechnicalArchitectureV3.md](Phase19AConsolidatedTechnicalArchitectureV3.md), [Phase19AConsolidatedDecisionRegisterV3.md](Phase19AConsolidatedDecisionRegisterV3.md), [Phase19AArchitectureAcceptanceCriteriaV3.md](Phase19AArchitectureAcceptanceCriteriaV3.md), [Phase19AImplementationReadinessV3.md](Phase19AImplementationReadinessV3.md), [Phase19AArchitectureTraceabilityMatrixV3.md](Phase19AArchitectureTraceabilityMatrixV3.md). None missing. Preserve their content separately when preparing any future handoff because HEAD alone cannot reproduce this review.

- [Phase19ATechnicalDesign.md](Phase19ATechnicalDesign.md) — T1–T12 design lineage
- [Phase19AQ1SQLiteFinancialIntegrityReview.md](Phase19AQ1SQLiteFinancialIntegrityReview.md) — SQLite protocol and Q1 cases
- [Phase19AQ1Condition1ProviderEvidence.md](Phase19AQ1Condition1ProviderEvidence.md) — Debug and disposable experiments
- [Phase19AQ1Condition1FactoryEnforcementAudit.md](Phase19AQ1Condition1FactoryEnforcementAudit.md) — factory and writer inventory
- [Phase19AImplementationReadiness.md](Phase19AImplementationReadiness.md) — policy scenarios
- [Phase19ADecisionRegister.md](Phase19ADecisionRegister.md) — original decision lineage
- [Phase19AConsolidatedTechnicalArchitectureV2.md](Phase19AConsolidatedTechnicalArchitectureV2.md) — V2 workflows and verification matrix
- [Phase19AConsolidatedDecisionRegisterV2.md](Phase19AConsolidatedDecisionRegisterV2.md) — V2 approval boundaries
- [Phase19ABusinessPolicy.md](Phase19ABusinessPolicy.md) — business D1–D10
- [Phase19AArchitectureGapResolutionV1.md](Phase19AArchitectureGapResolutionV1.md) — gap decisions and AR checks

All 49 source hashes in the factory audit matched. The initial SHA-256 over 866 sorted tracked and nonignored untracked paths excluding new V3.1 Markdown was `cfbf9b3c659d88dd9f1f6a14343d6b7f510cbfdbda8fd33d2168b03dddb02f0c` (path, NUL, file bytes). This is a workspace comparison, not a live database check.

## Evidence ledger

CONFIRMED CURRENT means source or local artifact inspection. NOT RECHECKED preserves earlier experiment results without rerunning them. OUTSTANDING means the required proof or component is missing. No resolved or regressed finding was established.

| Evidence | Status | Finding and boundary |
|---|---|---|
| E1 · DI | CONFIRMED CURRENT | Kirana.Infrastructure/DependencyInjection.cs:25 specifies Data Source only. With the matched provider defaults rechecked in Debug metadata as detailed in the conflict report this enables pooling and Cache Default. Neither private cache nor a nonpooled writer is enforced. |
| E1 · persistence | CONFIRMED CURRENT | Static count of 93 direct SaveChanges or SaveChangesAsync calls in 35 production C# files. This is a review population, not 93 confirmed financial bypasses. |
| E1 · executor | OUTSTANDING | No exclusive executor verified. General scoped IKiranaDbContext remains reachable. Factory enforcement is BLOCKED. |
| E2 · helper saves | CONFIRMED CURRENT | Infrastructure/Persistence/EfSequenceGenerator.cs and EfAuditLogger.cs call context-wide saves. Unrelated tracked entities can flush. A terminal seal and rejection protocol remain unproven. |
| E3 · service ownership | CONFIRMED CURRENT | Under src/Kirana.Application, Billing/SaleService.CompleteSaleAsync (374), Customers/CustomerCreditService.RecordRepaymentAsync (102) and Returns/SalesReturnService.ProcessReturnAsync (268) save through general EF. These sites do not demonstrate the proposed ledger or command protocol. |
| E4 · stock producers | CONFIRMED CURRENT | ProductService, ProductImportService, InventoryService, InventoryAdjustmentService, StockCountService, PurchaseService and PurchaseReturnService share the stock surface alongside sales and returns. |
| E4 · relationships | CONFIRMED CURRENT | StockMovement mapping permits product Cascade and user SetNull. Both conflict with durable attribution and history. Restrict destructive references before enforcing immutable movements. |
| E5 · operational isolation | OUTSTANDING | App.xaml.cs startup, KiranaDbContextFactory tooling, SqliteBackupService, restore audit, seed and maintenance require independent access and restore rehearsal. Existing helpers do not prove isolation. |
| E6 · managed | CONFIRMED CURRENT | Kirana.App Debug x64 dependency manifest resolves Microsoft.Data.Sqlite.Core 10.0.10 and SQLitePCLRaw 3.0.5. Managed provider hash matches prior evidence. |
| E6 · native | CONFIRMED CURRENT | Debug win-x64 e_sqlite3 hash matches the prior SQLite 3.53.4 artifact. Loaded runtime version was not reprobed. |
| E6 · trust | NOT RECHECKED | Earlier trusted_schema=OFF disposable run accepted the raw INNOCUOUS callback. High-level registration alone failed. Production settings and callback safety remain unverified. |
| E6 · pooling | NOT RECHECKED | Prior pooled borrower inherited authority. Explicit revoke before Close prevented leakage on one path. This does not qualify pooled posting. |
| E6 · lifecycle | NOT RECHECKED | Nine isolated disposable scenarios previously reported successful. No production lifecycle inference. |
| E6 · Q1-06 | OUTSTANDING | Real EF SQL, collisions, old binary, alternate contexts, startup, restore and ordinary CRUD probes required. |
| E6 · Q1-07 | OUTSTANDING | Production registration, concurrent handles, cancellation, stale callbacks, failed revocation and physical retirement require instrumentation. |
| E7 · distribution | OUTSTANDING | No identified distributable Release artifact found. Capture package identity, architecture, dependency manifest, managed and native hashes and actual loaded module identities before repeating security checks. |

## Documentation disposition

| Contract | Resolution | Scope and impact | Verification |
|---|---|---|---|
| CR-01 · Terminal outcome ownership | RESOLVED · The Financial Command Executor owns either one rejection or one success in the same unique key space. | AD-02, AD-05, TQ2, TQ5, TQ9 unchanged | NOT VERIFIED · Prove unique terminal storage, payload canonicalization and restart holds. |
| CR-02 · Attribution | RESOLVED · Walk-in refers only to the customer. Authenticate every manual operator. | TQ4, AG-02, AD-05 unchanged | NOT VERIFIED · Bind trusted sessions to both executors and define the genuine automation allowlist. |
| CR-03 · Writer routing | RESOLVED · Only the appropriate executor persists protected effects. Shared planners never save. | AD-01–05, AG-01, TQ1–3 unchanged | NOT VERIFIED · Approve per-field manifest and mixed procurement routing, then migrate every producer and isolate helpers. |
| CR-04 · Movement history | RESOLVED · Restrict both parent deletes and preserve movement, actor and reversal provenance. | AD-01, AG-01, AG-02, TQ4, TQ6 unchanged | NOT VERIFIED · Rehearse restrictive rebuild, legacy evidence preservation and quantity validation. |
| CR-05 · Guard lifecycle | RESOLVED · Separate inactive physical-handle guards and retire on failure. | AD-04, AD-05, AG-03, TQ3, TQ10 unchanged | NOT VERIFIED · Obtain real distribution and review callback safety and local process threat disposition. |
| CR-06 · Operational recovery | RESOLVED · Operations never arm guards. Reopen only on verified recovery. | AD-03, AG-03, TQ7, TQ10 unchanged | NOT VERIFIED · Rehearse interruption, prior clients, restoration, scheduled retention and external evidence. |

## Implementation gate · BLOCKED

Before authorizing work, review the six contracts and obtain separate owner authorization for a bounded phase. Require a reviewed plan for each open item below. Runtime closure belongs to later authorized verification.

- Define key format, canonical payload and policy version, terminal uniqueness across outcomes, durable retry holds, store lineage and safe reconciliation procedure. Resolve how to detect abandoned requests across the accepted precommit gap.
- Define trusted operator binding, permission and automation matrix, retention and treatment of incomplete legacy evidence. No manual anonymous exception.
- Approve field-by-field ownership, sequence namespaces, protected audit types, batch semantics, procurement and register scope, service conversion order and safe cutover without dual writers.
- Review historical FK migration, corrective links, legacy attribution, guard manifest and generated-ID ordering. Set timeout and retry budgets and the measured contention criteria.
- Resolve same-user exposure, callback safety review ownership, distribution inventory and supported prior versions. Define offline recovery ownership, evidence location, retention, ACLs and isolated fixtures.
- Carry forward V2 §21 operational details for channel exceptions, short-payment evidence, closed registers, multi-source recovery, wallet tender mapping, exceptional classifications and separate statutory review. These are not new approvals.

## Release gate · NOT VERIFIED

Require production routing and compiled guard evidence, Q1-06 and Q1-07 on Debug and actual distribution, complete identity and trigger manifests, concurrent writer and crash traces, legacy reconciliation, verified migration and recovery drills, controlled old-binary attempts, cadence and ACL evidence and reviewed results for all applicable cases. A failed gate keeps affected posting offline. See the conflict report for exact source locations and missing evidence. No deployable control was certified in this review.
