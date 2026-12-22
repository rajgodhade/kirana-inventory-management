# VyaparOS Phase 19A · Documentation audit report · V3.2

**APPROVED — DESIGN ONLY** applies to the 28 inherited decisions. Implementation authorization **NOT AUTHORIZED**. Implementation status **NOT VERIFIED**.

[Decisions](Phase19AConsolidatedDecisionRegisterV3.2.md) · [Acceptance](Phase19AArchitectureAcceptanceCriteriaV3.2.md) · [Readiness](Phase19AImplementationReadinessV3.2.md) · [Traceability](Phase19AArchitectureTraceabilityMatrixV3.2.md) · [Architecture](Phase19AConsolidatedTechnicalArchitectureV3.2.md)

Evidence refers to the dev working tree at 8e0ea68934b640d1b0298a4a42127361bffd2096. CONFIRMED CURRENT covers source or artifact facts only. RESOLVED concerns contract clarity only. OUTSTANDING identifies missing evidence. Earlier experiments were NOT RECHECKED at runtime. No live schema was opened. Proposed mechanisms and ownership assignments beyond the approved rules require review.

## Audit scope and integrity

Root `D:/New folder/app/kirana-inventory-management`. Entry and exit branch dev at the HEAD above, no tracked differences or staged files. Initial untracked inventory consists of all 21 source documents listed in readiness, including the five V3 and six V3.1 files. Final inventory adds exactly the following six untracked files.

- docs/Phase19AConsolidatedTechnicalArchitectureV3.2.md
- docs/Phase19AConsolidatedDecisionRegisterV3.2.md
- docs/Phase19AArchitectureAcceptanceCriteriaV3.2.md
- docs/Phase19AImplementationReadinessV3.2.md
- docs/Phase19AArchitectureTraceabilityMatrixV3.2.md
- docs/Phase19AV3.2DocumentationAuditReport.md

All six V3.1 documents were read in full together with V3 and earlier sources. The input file set was enumerated with git ls-files -co --exclude-standard -z. Sorted relative path, NUL and file bytes were hashed together excluding only new V3.2 outputs. Before and after, 872 originals give SHA-256 `0e47caf4cb204bbb2d990841e9ee26a9bfcdf38fdc2bfd366e69c2069785c87f`. V3 and V3.1 bytes are unchanged. This check excludes ignored outputs. No database or application was opened.

## Reference and coverage review

| Classification | Result |
|---|---|
| Current controlling document | V3.2 companion links now control navigation. The architecture and decision register preserve the 28 approvals. |
| Historical evidence | Original business decisions, Q1 review, factory and provider audits, V1 gap matrix and old acceptance tables remain explicitly identified provenance. Old factory counts were rechecked. |
| Superseded document | V3 and V3.1 remain comparison baselines. Early technical design T8 and V2 §14 rejection ownership and V2 §16 cashier ambiguity cannot override TQ2 or TQ4. Earlier readiness and V2 status labels are not gates. |
| Invalid link | Zero missing files among 107 V3.1 link occurrences. No wrong-file targets identified. No obsolete criterion removed. Original A1 labels require CASE or FACT context. V14 refers to CASE. |
| Requires manual verification | Historical provider runtime observations, shipped package identity, deployed schema, production permissions and migration outcomes. Static paths cannot establish these. |

The DI registration begins at 25 but the connection string is at 28. The readiness locator now covers 25–30. Current save locations were checked against all 93 expressions. The V3.1 helper metadata references describe the previously inspected Debug binary. This review rechecked the file hashes only. The V3.1 matrix repeated AD-05 and assigned one CR per policy without distinguishing secondary dependencies. The V3.2 matrix explains all ten dispositions. BP-02 depends on original components, BP-05 on financial dependencies, BP-07 on customer equality, BP-08 on lifecycle permissions, BP-09 on individual evidence and BP-10 on separate commitments. None can be established solely by the former CR link.

All 212 inherited rows are retained verbatim. Fourteen additional criteria cover previously unspecified admission, session, mixed-owner, historical, callback and restore transitions. The 226 unique IDs each have one evidence-index row assignment, with zero duplicates, orphans, missing traces or missing evidence requirements. All remain NOT VERIFIED. Eight Mermaid blocks in V3.1 and eight in V3.2 received static syntax checks only. The retry diagram now requires verified noncommit and lineage. The operational overview defers reopening to the detailed phase contract. Rendering and runtime tests were not performed.

### Test evidence

The 111 *Tests.cs files are a lexical inventory, not a count of tests. Relevant sources under tests/Kirana.Tests include Billing/SaleServiceTests.cs, Customers/CustomerCreditServiceTests.cs, Returns/SalesReturnServiceTests.cs (115–163), Purchasing/PurchaseServiceTests.cs, Inventories/InventoryAdjustmentAtomicityTests.cs, StockCounts/StockCountAtomicityTests.cs, Persistence/EfSequenceGeneratorTests.cs, Persistence/MigrationSchemaTests.cs, Persistence/Phase18A2MigrationRehearsalTests.cs and Backup/RestoreServiceTests.cs (61–317). The latter covers safety backup, restore audit, assets and WAL cases. Test names do not prove post-swap failure handling.

Four local reports in tests/Kirana.Tests/TestResults dated 26 August 2026 show failed runs of Reports/GstReportSummaryTests.cs (20, 173, 300, 349). summary.trx and rt9.trx each report one failure. repro.trx reports two failures and repro2.trx one pass and one failure. The customer filter outcome differs between reruns. No association to this HEAD was established. Preserve these as historical evidence only. Current test results and statutory eligibility remain unverified.

## CR-01 · Terminal outcome ownership

**Ambiguity.** A second context could race success or commit unrelated changes.

**RESOLVED — DOCUMENTATION ONLY.** The Financial Command Executor owns either one rejection or one success in the same unique key space. AD-02, AD-05, TQ2, TQ5, TQ9 remain unchanged. See E2 in readiness and CR-01-01 through CR-01-12 in acceptance.

**OUTSTANDING.** Prove unique terminal storage, payload canonicalization and restart holds.

**CONFIRMED CURRENT.** The writer table below shows separate helper saves in EfSequenceGenerator.NextNumericAsync and EfAuditLogger.RecordAsync. SaleService saves at 374 and calls audit at 376–377. These sites establish a risk of separate persistence, not observed partial commits. V3 proposed early rejection. V2 §14's second context is excluded even on the same connection. No independent audit writer participates.

| Failure or outcome under the architecture sequence | Required result and recovery |
|---|---|
| Busy before lock or registration failure | No terminal claim. Retire. Retry contention only within the approved budget with fresh resources. |
| Deterministic over-entitlement before mutation | Append only the keyed error with attempted and allowed values. Report recorded denial only after commit. |
| Same key replay or payload conflict | Reauthorize. Return prior verified seal or conflict. No new audit terminal or counter. |
| Save, sequence, trigger, stock, audit or precommit revoke failure | Roll back everything. No business denial inferred. Distinguish audit-storage failure in UI and hold for reconciliation. |
| Lost acknowledgement on either branch | Resolve using a new read after writer termination. Matching denial has zero posting effects. Matching success must reconcile fully. Any discrepancy or older restore lineage stays blocked. |
| Termination before rejection commit | Accepted missing-audit window. No protected effects. Require investigation before resubmitting uncertain work. |
| Cleanup fault after established commit | Quarantine connection and preserve verified outcome. Do not retry the posting. |

**OPEN.** No source evidence establishes durable intent discovery after a precommit crash, prevention of replacement IDs or detection of missing acknowledgements on a restored lineage. The architecture answers A–E with explicit limits. Independent admission and recovery evidence is a proposal, not a second posting owner.

## CR-02 · Attribution

**Ambiguity.** FACT-A8 and V2 anonymous billing could be read as authorizing an unidentified operator.

**RESOLVED — DOCUMENTATION ONLY.** Walk-in refers only to the customer. Authenticate every manual operator. TQ4, AG-02, AD-05 remain unchanged. See E3, E4 in readiness and CR-02-01 through CR-02-07 in acceptance.

**OUTSTANDING.** Bind trusted sessions to both executors and define the genuine automation allowlist.

**CONFIRMED CURRENT · Violation.** [ManagementSession](../src/Kirana.Application/Authentication/ManagementSession.cs) lines 20, 71 and 85 expose, assign and clear the current user. This does not establish trusted posting validation. [PosShellViewModel.CashierUserId](../src/Kirana.App/ViewModels/PosShellViewModel.cs) line 152 returns session.CurrentUser?.Id. [PaymentViewModel.CompleteSaleAsync](../src/Kirana.App/ViewModels/PaymentViewModel.cs) 355–374 forwards it. [CompleteSaleRequest](../src/Kirana.Application/Billing/CompleteSaleRequest.cs) line 11 permits null. SaleService lines 234, 322 and 377 propagate it to sale, movement and audit without mandatory cashier validation. Separate discount and override checks at 137 and 145 do not authenticate the cashier. This workflow violates the required service contract. No claim is made about actual historical transactions.

| Operation | Customer | Required actor and outcome |
|---|---|---|
| Eligible walk-in cash sale | Absent | Authenticated Employee or Owner with permission. Preserve full snapshot. |
| Manual named sale, collection or return | Per financial rules | Same requirement. Reject missing, expired or spoofed identity. |
| Manual count, adjustment or opening | Not applicable | Authenticated permitted human. Never infer System from null. |
| Approved automation | As required | Explicit System actor with job provenance. No interactive impersonation. |
| Startup and maintenance | Not applicable | Operational identity only. No protected posting. |

Persist ActorUserId, ActorNameSnapshot, ActorRoleSnapshot, ActorRoleCode, ActorType, OccurredAtUtc and RecordedAtUtc. Freeze them at posting. Never include authentication secrets.

## CR-03 · Writer routing

**Ambiguity.** Shared EF access can mix protected work with routine saves.

**RESOLVED — DOCUMENTATION ONLY.** Only the appropriate executor persists protected effects. Shared planners never save. AD-01–05, AG-01, TQ1–3 remain unchanged. See E1–E4 in readiness and CR-03-01 through CR-03-11 in acceptance.

**OUTSTANDING.** Approve per-field manifest and mixed procurement routing, then migrate every producer and isolate helpers.

**CONFIRMED CURRENT.** [Infrastructure DI](../src/Kirana.Infrastructure/DependencyInjection.cs) 25–34 maps scoped IKiranaDbContext to KiranaDbContext with shared audit and sequence services. [KiranaDbContext](../src/Kirana.Infrastructure/Persistence/KiranaDbContext.cs) 16–67 exposes the relevant sets. No exclusive executor found. The 49 source hashes in the [factory audit](Phase19AQ1Condition1FactoryEnforcementAudit.md) match. A fresh lexical scan of production C# found 93 direct save expressions in 35 files. Each listed line was checked. This counts sites, not executed transactions.

### Writer inventory and protected records

**Reading every row.** Method@line identifies the exact operation and save. Persistence is EF through scoped IKiranaDbContext → KiranaDbContext except EfAuditLogger, which takes concrete KiranaDbContext directly. Each save relies on EF's own save boundary unless a service transaction is listed. Those methods own commit and rollback or disposal. Called helpers participate in an existing transaction on the same context if present, otherwise flush independently. No outer transaction is inferred. Current access is general DI. F and I identify required financial and inventory owners, F+I means one financial owner with distinct inventory authority. O is ordinary and Ops operational. Violation applies to the protected portion of a row under the proposed boundary. Verified site means source identified only. Each F or I path must move to typed executor staging including applicable counters and audit. O and Ops must be denied protected saves. Adjacent procurement, expense and register classifications are proposed.

| Source | Operation and save lines | Target authority and entities | Source status, owner exceptions and routing notes |
|---|---|---|---|
| [src/Kirana.App/Theming/ThemeService.cs](../src/Kirana.App/Theming/ThemeService.cs) | SetModeAsync@78 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.App/ViewModels/SettingsViewModel.cs](../src/Kirana.App/ViewModels/SettingsViewModel.cs) | SaveBackupSettingAsync@308, SavePinToggleAsync@423, SaveAsync@449 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Authentication/AuthenticationService.cs](../src/Kirana.Application/Authentication/AuthenticationService.cs) | AuthenticateAsync@203, AuthenticateAsync@216 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Barcodes/BarcodeService.cs](../src/Kirana.Application/Barcodes/BarcodeService.cs) | AddBarcodeAsync@175, UpdateBarcodeValueAsync@203, SetPrimaryAsync@242, SetPrimaryAsync@245, SetBarcodeActiveAsync@304, SetBarcodeActiveAsync@313, RemoveBarcodeAsync@359 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Billing/HeldBillService.cs](../src/Kirana.Application/Billing/HeldBillService.cs) | HoldAsync@44, ResumeAsync@65 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Billing/SaleService.cs](../src/Kirana.Application/Billing/SaleService.cs) | CompleteSaleAsync@374 | F+I · Sale, SaleItem, SaleItemPromotion, Payment, CustomerCredit, Customer.CreditBalance, Inventory, StockMovement | Violation · 228 counter, 263–358 graph, 377 audit. Joint sale with tender and credit |
| [src/Kirana.Application/CashRegisters/CashRegisterService.cs](../src/Kirana.Application/CashRegisters/CashRegisterService.cs) | OpenAsync@49, RecordMovementAsync@108, CloseAsync@174 | F · CashRegisterSession, CashMovement, close snapshots | Violation · Service transactions at 30, 76, 147. Protect register and closed totals |
| [src/Kirana.Application/CloudBackup/CloudBackupService.cs](../src/Kirana.Application/CloudBackup/CloudBackupService.cs) | ConnectAsync@41, DisconnectAsync@51, UploadValidatedBackupAsync@87 | Ops · Cloud backup settings and upload state | Verified site · Operational transfer only |
| [src/Kirana.Application/Customers/CustomerCreditService.cs](../src/Kirana.Application/Customers/CustomerCreditService.cs) | RecordRepaymentAsync@102 | F · CreditPayment, CreditPaymentAllocation, CustomerCredit.RemainingAmount, Customer.CreditBalance | Violation · 51 receipt counter, 73–102 allocation and cache, 104 audit. Reconcile under lock |
| [src/Kirana.Application/Customers/CustomerService.cs](../src/Kirana.Application/Customers/CustomerService.cs) | CreateAsync@40, UpdateAsync@74, SetActiveAsync@115 | O/F · Customer master, lifecycle and balance projection | Violation · 22 customer counter. Keep CRUD off balance fields and gate lifecycle separately |
| [src/Kirana.Application/Expenses/ExpenseCategoryService.cs](../src/Kirana.Application/Expenses/ExpenseCategoryService.cs) | CreateAsync@61, UpdateAsync@85, SetActiveAsync@109, DeleteAsync@142, SeedDefaultsAsync@180 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Expenses/ExpenseService.cs](../src/Kirana.Application/Expenses/ExpenseService.cs) | CreateAsync@58, UpdateAsync@100, DeleteAsync@122 | F · Expense, expense counter | Violation · 40 counter. Review cash effects and replace destructive posted edits with compensation |
| [src/Kirana.Application/Hardware/HardwareSettingsService.cs](../src/Kirana.Application/Hardware/HardwareSettingsService.cs) | SaveAsync@46, RecordTestAsync@76 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Inventories/InventoryAdjustmentService.cs](../src/Kirana.Application/Inventories/InventoryAdjustmentService.cs) | CreateAsync@228 | I · InventoryAdjustment, Inventory, StockMovement | Violation · Service transaction 140, sequence 191, delta 209–212, commit 245 |
| [src/Kirana.Application/Inventories/InventoryService.cs](../src/Kirana.Application/Inventories/InventoryService.cs) | AdjustStockAsync@76, AddBatchAsync@149, UpdateBatchExpiryAsync@179 | I · Inventory, StockMovement, ProductBatch | Violation · 59–76 direct adjustment, 144–149 batch quantity. Distinguish batch attribution from new stock. Expiry metadata alone is ordinary |
| [src/Kirana.Application/Products/BrandService.cs](../src/Kirana.Application/Products/BrandService.cs) | CreateAsync@34, RenameAsync@58, SetActiveAsync@73 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Products/CategoryService.cs](../src/Kirana.Application/Products/CategoryService.cs) | CreateAsync@34, RenameAsync@58, SetActiveAsync@73 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Products/ProductImportService.cs](../src/Kirana.Application/Products/ProductImportService.cs) | CommitAsync@486, ResolveLookupAsync@546 | I · Product, Inventory, StockMovement, lookup rows | Violation · 431 code reservation, 466–470 opening. Separate lookup staging from protected saves |
| [src/Kirana.Application/Products/ProductPricingService.cs](../src/Kirana.Application/Products/ProductPricingService.cs) | SetPriceAsync@77, RemovePriceAsync@196 | O · Product pricing | Verified site · Service transactions 74 and 193. No posting access |
| [src/Kirana.Application/Products/ProductService.cs](../src/Kirana.Application/Products/ProductService.cs) | CreateAsync@112, UpdateAsync@198, SetActiveAsync@236 | O/I · Product, Inventory, StockMovement | Violation · 33 product code, 95–100 opening. Route opening through inventory owner, isolate later catalog edits |
| [src/Kirana.Application/Promotions/PromotionService.cs](../src/Kirana.Application/Promotions/PromotionService.cs) | CreateAsync@35, UpdateAsync@52, SetActiveAsync@71, DeleteAsync@85 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Purchasing/GoodsReceiptService.cs](../src/Kirana.Application/Purchasing/GoodsReceiptService.cs) | CreateDraftAsync@100, CompleteAsync@163, CancelAsync@192 | O · GoodsReceipt and lines, source PO linkage | Verified site · Service transactions at 63 and 117 for create and complete only. Restrict source consumption at purchase |
| [src/Kirana.Application/Purchasing/PurchaseOrderService.cs](../src/Kirana.Application/Purchasing/PurchaseOrderService.cs) | CreateDraftAsync@30, UpdateDraftAsync@46, SubmitAsync@74, CancelAsync@92 | O · PurchaseOrder and lines | Verified site · 19 order sequence. Keep drafts outside stock posting |
| [src/Kirana.Application/Purchasing/PurchaseService.cs](../src/Kirana.Application/Purchasing/PurchaseService.cs) | FinalizePurchaseAsync@302, RecordPaymentAsync@365 | F+I/F · Purchase, PurchaseItem, Supplier, SupplierPayment, GoodsReceipt link, Inventory, StockMovement, ProductBatch | Violation · 177 counter, 240–302 receipt and initial payment. Later 342–365 supplier payment is finance only |
| [src/Kirana.Application/Purchasing/SupplierService.cs](../src/Kirana.Application/Purchasing/SupplierService.cs) | CreateAsync@40, UpdateAsync@67, SetActiveAsync@96 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Returns/PurchaseReturnService.cs](../src/Kirana.Application/Returns/PurchaseReturnService.cs) | ProcessReturnAsync@279 | F+I · PurchaseReturn, PurchaseReturnItem, Supplier.OutstandingBalance, Inventory, StockMovement | Violation · 187 number, 240–243 quantity, 274 supplier offset. Commit both together |
| [src/Kirana.Application/Returns/SalesReturnService.cs](../src/Kirana.Application/Returns/SalesReturnService.cs) | ProcessReturnAsync@268 | F+I · SalesReturn, SalesReturnItem, Customer.CreditBalance, Inventory, StockMovement | Violation · 200 counter, 208 refund method, 249 stock, 255–260 store-credit cache only, 321 and 339 movements. Replace with debt-first settlement and separately backed residual |
| [src/Kirana.Application/Setup/FirstTimeSetupService.cs](../src/Kirana.Application/Setup/FirstTimeSetupService.cs) | CompleteSetupAsync@80 | Ops · Setup data | Verified site · Setup only |
| [src/Kirana.Application/Setup/PermissionSeedingService.cs](../src/Kirana.Application/Setup/PermissionSeedingService.cs) | SyncPermissionsAsync@32, SyncPermissionsAsync@47 | Ops · Permission mappings | Verified site · Setup only |
| [src/Kirana.Application/StockCounts/StockCountService.cs](../src/Kirana.Application/StockCounts/StockCountService.cs) | StartAsync@83, AddItemAsync@134, SetCountedQuantityAsync@189, RemoveItemAsync@213, SetNotesAsync@224, CancelAsync@239, FinalizeAsync@439 | I · StockCount, StockCountItem, Inventory, StockMovement | Violation · 75 count number. Only finalize has service transaction 311–449. Keep drafts from touching stock |
| [src/Kirana.Application/Taxation/StoreTaxIdentityService.cs](../src/Kirana.Application/Taxation/StoreTaxIdentityService.cs) | UpdateAsync@47 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Application/Users/UserManagementService.cs](../src/Kirana.Application/Users/UserManagementService.cs) | CreateAsync@47, UpdateAsync@74, SetActiveAsync@101, ResetPasswordAsync@119, SetPinAsync@134, UnlockAccountAsync@150 | O · Ordinary application state | Verified site · Isolate tracker and deny protected DML |
| [src/Kirana.Infrastructure/Backup/SqliteBackupService.cs](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs) | CreateBackupAsync@107, DeleteBackupAsync@231, CleanupExpiredBackupsAsync@263 | Ops · Backup metadata | Verified site · Operational owner for snapshots and retention |
| [src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs](../src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs) | RecordAsync@29 | F/I/O · AuditLog | Violation · 18–29 tracker flush. Separate ordinary logging from protected financial and inventory audit staging |
| [src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs](../src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs) | NextNumericAsync@33 | F/I/O · SequenceCounter | Violation · 23–33 tracker flush. Partition counter keys by owner and stage increments only |

**Unverified future paths.** No dedicated posting implementation located for CustomerReturnSettlement, CustomerCreditAdjustment, CustomerStoreCreditMovement, ReturnExternalPayout and events, ReturnFundingAllocation and events, PayoutRecoveryReceivable and events, RetailFinancialOperation or valuation basis and budgets. Current refund selection and balance subtraction are not payout or wallet ledgers. Existing financial and inventory events use the general logger. Future records require F, with I only for actual joint stock effects. No current persistence or transaction owner for those dedicated paths was established.

**Helper scope.** NextAsync and NextNumericAsync callers include SaleService 228, CustomerCreditService 51, SalesReturnService 200, PurchaseReturnService 187, PurchaseService 177, ExpenseService 40, StockCountService 75 and InventoryAdjustmentService 191. Separate the nonfinancial namespaces used by BarcodeService 91, CustomerService 22, SupplierService 24, ProductService 33, ProductImportService 431, PurchaseOrderService 19 and GoodsReceiptService 68. Classify by command, never by access to the shared counter table. Inventory audit calls include InventoryService 78–79, InventoryAdjustmentService 232–233 and StockCountService 441–442. Financial audit calls include CustomerCreditService 104 and SalesReturnService 270–271. These all require stage-only handling for protected actions.

**Bypass review.** Search of production C# found no runtime IDbContextFactory, ExecuteUpdate/Delete, bulk DML API, UPSERT, INSERT OR REPLACE, native guard registration or exclusive posting executor. This cannot exclude generated SQL, external processes or indirect tracker flushes. Deny these routes with persistent guards and independent call-graph checks, including old binaries, alternate keys, cascades and raw SQL. Check background and scheduled jobs as separate acquisition sites. Operational raw commands and the design-time constructor are listed under CR-06. [Customer ledger migration](../src/Kirana.Infrastructure/Persistence/Migrations/20260804054321_AddCustomerLedgerAndUdhaar.cs) Up 33–48 shows direct customer code and SequenceCounters DML. Allow only reviewed migration transformations offline. No general maintenance exemption to post financial rows.

### Operation-level ownership manifest

Join each row to the source file, operation and save lines above. This more specific routing takes precedence over service-level shorthand. A proposed F owns financial-only effects, I owns inventory-only effects and J means the financial executor owns the entire combined transaction with separate inventory authority. Each owner exclusively controls protected counter allocation and terminal audit for its command. I owns its own inventory evidence. No counter is implied where none is listed. CRUD operates with ordinary audit and isolated counters. Ops owns the maintenance transaction or recovery phase with operational evidence only. No planner, helper or ordinary writer acquires protected authority. OPEN rows require field and sequence review before routing. Every row requires a field allowlist, isolation from generic saves and before/after reconciliation.

| Source operation | Class and sequence | Protected fields, movement and projection | Cutover prerequisite and verification |
|---|---|---|---|
| SaleService.CompleteSaleAsync | J · invoice | Original pricing, tax, tender, credit principal and remaining, customer cache, stock decrease and movement | Freeze sale basis and guard graph. CR-03-03, AR-03 |
| CustomerCreditService.RecordRepaymentAsync | F · credit receipt | Amount, allocations, remaining and cache. No stock | Reconcile openings and receipts. CASE-F3, Q8-07 |
| CustomerService.CreateAsync, UpdateAsync, SetActiveAsync | CRUD customer code. Lifecycle protection OPEN | Master edits exclude credit cache. Gate status changes against servicing rules. No stock | Column isolation and lifecycle checks. CR-03-11, CASE-I1–I3 |
| SalesReturnService.ProcessReturnAsync | J · return | Return lines, refund method and amount, debt, funding and wallet. Restock plus separate damage delta where applicable | Reconcile historical credit and guard entitlement. CR-03-08, CR-04-07 |
| PurchaseService.FinalizePurchaseAsync | J proposed · purchase · OPEN | 235–299 stock increase, movement, batch quantity, receipt source, supplier outstanding and initial payment | Unique receipt use and atomic balances. CR-03-04, CR-03-09 |
| PurchaseService.RecordPaymentAsync | F proposed · OPEN | 362–365 and 430–438 payment and supplier balance, linked purchase outstanding only when applicable. No stock | Reconcile payables and cash source. CR-03-10 |
| GoodsReceiptService.CreateDraftAsync, CompleteAsync, CancelAsync and PurchaseOrderService drafts | CRUD proposed · GRN and PO · completion OPEN | Received quantities and receipt or PO status at 92–99 and 153–160. No on-hand movement at completion. Protect conversion link separately | Separate receipt state from purchase posting. CR-03-09 |
| PurchaseReturnService.ProcessReturnAsync | J proposed · purchase return · OPEN | 240–274 quantity decrease and movement. Batch quantity and supplier outstanding are floored at zero at 263 and 274. Offset treatment OPEN | Reconcile payable correction without unverified balance reset. V06, CR-03-01 |
| ProductService.CreateAsync and ProductImportService.CommitAsync | I for opening stock, CRUD for metadata. Product-code coordination OPEN | Opening quantity and movement for nonzero stock. ResolveLookupAsync cannot flush staged stock | Map code reservation and batch boundaries. CR-03-11, V06 |
| InventoryService.AdjustStockAsync, AddBatchAsync, UpdateBatchExpiryAsync | I for quantity, CRUD for expiry. Batch ownership OPEN | Movement and quantity at 59–76. AddBatchAsync records batch quantity at 144–149. Do not infer additional stock | Establish whether lot allocation changes on-hand. AR-14, V06 |
| InventoryAdjustmentService.CreateAsync | I · adjustment | Previous and new quantity, reason and movement | Versioned quantity and immutable actor. AR-12–14 |
| StockCountService.StartAsync through FinalizeAsync | Draft metadata isolated, count number scope OPEN. I on finalize | Counted quantities and variance, current quantity and movement only for actual change | Preserve current stock and recount lineage. Q8-08, V06 |
| ExpenseService.CreateAsync, UpdateAsync, DeleteAsync | F proposed · expense · OPEN | Amount and cash impact. No stock. Existing update at 92 and save at 100 require posted-state review | Decide posted boundary and compensation treatment. CR-03-01, Q6-05 |
| CashRegisterService.OpenAsync, RecordMovementAsync, CloseAsync | F proposed · OPEN | Session, drawer amount and closed totals. Cash movement is not stock | Map cash sources and freeze closed reports. CASE-P1, CR-03-01 |
| EfSequenceGenerator.NextNumericAsync and EfAuditLogger.RecordAsync | Caller owner only. Shared keys OPEN | SequenceCounter.NextValue and audit evidence, no independent business projection | Partition counters and terminal types. CR-03-07, V05 |
| Startup, migrations, setup, scheduler, backup, maintenance and restore | Ops · no financial counters | Operational metadata and approved transformations only. No business movement | Fence and verify journal. CR-06-01–12 |
| Other ordinary sites in inventory | CRUD only · isolated master identifiers | No balance, immutable fact, inventory delta or financial counter | Reject protected graph contamination. FACT-A2 |
| Future settlement, wallet, funding, payout, recovery, activation and compensation commands | Unverified future path · F proposed, J only for actual joint stock. Keys OPEN | Twelve proposed records in architecture, protected reservations, receipts and projections. Follow-up never duplicates stock | Approve exact fields, keys and historical evidence, then Q1-02 and CASE series |

An OPEN designation concerns implementation boundaries, not the approved accounting policies. Service-level Violation labels above indicate a mismatch with required or proposed isolation, not proof of corrupted data. Existing methods with service transactions still lack the proposed exclusive authority boundary.

## CR-04 · Movement history

**Ambiguity.** Cascade or nulling can erase history even when edits are forbidden.

**RESOLVED — DOCUMENTATION ONLY.** Restrict both parent deletes and preserve movement, actor and reversal provenance. AD-01, AG-01, AG-02, TQ4, TQ6 remain unchanged. See E4 in readiness and CR-04-01 through CR-04-09 in acceptance.

**OUTSTANDING.** Rehearse restrictive rebuild, legacy evidence preservation and quantity validation.

**CONFIRMED CURRENT.** The three sources agree on the following relationship actions.

| Source | StockMovements.ProductId → Products.Id | StockMovements.UserId → Users.Id |
|---|---|---|
| [StockMovementConfiguration.Configure](../src/Kirana.Infrastructure/Persistence/Configurations/StockMovementConfiguration.cs) | 20–23 Cascade | 25–28 SetNull |
| [AddProductAndInventory.Up](../src/Kirana.Infrastructure/Persistence/Migrations/20260729094436_AddProductAndInventory.cs) | 177–182 Cascade | 183–188 SetNull |
| [KiranaDbContextModelSnapshot](../src/Kirana.Infrastructure/Persistence/Migrations/KiranaDbContextModelSnapshot.cs) | 4092–4098 required Cascade | 4099–4103 SetNull |

[StockMovement](../src/Kirana.Domain/Entities/StockMovement.cs) 20–22 exposes TimestampUtc and nullable UserId. This is insufficient immutable attribution. Parent deletion could remove history or clear the actor where other constraints permit. No movement immutability trigger definition was found in the inspected migrations. **OUTSTANDING** deployed sqlite_schema, foreign_key_list, enforcement pragmas, actual trigger definitions and data quality. The model snapshot is not the installed database.

**Proposed migration and correction.** Preserve original keys, timestamps and actor evidence, isolate legacy gaps, restrict both references, reject UPDATE and DELETE with permanent triggers and prevent replacement collisions. Validate movement to projection totals before reopening. A count of +5 corrected to +3 appends −5 linked to the original and +3 linked to the correction. A sale of −2 corrected to −1 appends +2 then −1 under a reviewed joint correction with financial compensation. No automatic dependency cascades. The inventory engine stages only on its owner's context, connection and transaction.

## CR-05 · Guard lifecycle

**Ambiguity.** A provider experiment cannot establish production isolation.

**RESOLVED — DOCUMENTATION ONLY.** Separate inactive physical-handle guards and retire on failure. AD-04, AD-05, AG-03, TQ3, TQ10 remain unchanged. See E1, E6, E7 in readiness and CR-05-01 through CR-05-09 in acceptance.

**OUTSTANDING.** Obtain real distribution and review callback safety and local process threat disposition.

### Configuration and provenance

| Control | Current evidence | Required qualification |
|---|---|---|
| General DI and design tooling | CONFIRMED CURRENT. Infrastructure DI 28 and KiranaDbContextFactory 29 omit pooling and cache. Debug SqliteConnectionStringBuilder constructor IL_001f–0020 assigns true to _pooling. Zero-initialized cache maps to SqliteCacheMode.Default (0). | Reject implicit settings on posting connections. Explicit Pooling=False and Cache=Private with no ambiguous overrides. |
| Backup and restore raw opens | CONFIRMED CURRENT. SqliteBackupService.ExclusiveConnectionString 285–290 disables pooling. Restore lines 202–203 and 237–238 use the helper. | No arming route. Nonpooling alone is insufficient. |
| Schema trust, recursive triggers and FKs | OUTSTANDING for active production handles. No verified startup guard protocol. | Read back trusted_schema OFF, recursive_triggers ON, foreign_keys ON before protected use. Deny missing or altered objects. |
| Native predicate | NOT RECHECKED. [Earlier evidence](Phase19AQ1Condition1ProviderEvidence.md) §§1–3 and lines 157–182 record the pooled leak, Debug registration and nonpooled controls. | Independent financial and inventory callbacks, inactive initially. Approve SQLITE_INNOCUOUS (0x200000) only after review for side effects, data exposure and malformed arguments. Neither DETERMINISTIC nor DIRECTONLY. |
| Production lifecycle | OUTSTANDING. No current source proof of registration or revocation. | Bind command, transaction, phase, table, action and row. Deny missing, NULL, stale or wrong scopes. Revoke before commit and again in finally. Close physically even after cancellation. |

[App project](../src/Kirana.App/Kirana.App.csproj) 26–29 targets unpackaged x64 win-x64. Debug directory is `src/Kirana.App/bin/x64/Debug/net10.0-windows10.0.19041.0/`. Native file below is relative to that directory at `runtimes/win-x64/native/e_sqlite3.dll`. Kirana.App.deps.json lines 54, 111, 752 and 906–931 identify Microsoft.Data.Sqlite.Core and EF SQLite Core 10.0.10, SQLite 3.53.4 and SQLitePCLRaw.bundle_e_sqlite3, config.e_sqlite3, core and provider.e_sqlite3 each 3.0.5. File versions differ from package versions.

| Local Debug artifact | Windows file version if present | SHA-256 |
|---|---|---|
| Microsoft.Data.Sqlite.dll | 10.0.1026.32716 | 1078D41C6C0F2CEE48A8B706E3A54CE145705993F19F703D2B3BDF2ABCC59088 |
| SQLitePCLRaw.batteries_v2.dll | 3.0.5.3129 | 1EE3C6FF4D39171690D6FF6F84B4D876ED038CA28E39BB6E74995F52D2AACF8B |
| SQLitePCLRaw.core.dll | 3.0.5.3129 | B72C9DFE1479A568D6B84E249EAF949E76C757888F8056FB6DDB9C0480E0DD25 |
| SQLitePCLRaw.provider.e_sqlite3.dll | 3.0.5.3129 | 6D6CB90DE643C6B4B15F973D1E304F7DD91E8BF053C35013E4EA095D85B53655 |
| e_sqlite3.dll |  | 6AD8E149F8CE3ED3716402B4B3A2268EBBDC7B64391B5FAFED747E03BB1B9418 |
| Kirana.App.deps.json |  | 8C6A14B8177228A56F7A1973F05980B290A75CB2E9EE3C1CB53FEC9E04D2C0AF |
| Kirana.App.exe | 1.0.0.0 | 7D96CC4CF0659DD2513F8E7B59F437AA24D04BA46BCB2EFF3411FE7D6967668F |

**Runtime and release.** Earlier isolated process reported SQLite 3.53.4 and matching native hash. The current application loaded path, hash, runtime version and source ID are OUTSTANDING. No app distribution found in repository output including ignored files. Dependencies, test hosts and SDK support packages do not establish Release identity. Distribution name, version, architecture, provenance, dependency manifest and all loaded Release identities remain OUTSTANDING.

### Independent evidence classes

| Class | Finding and outstanding proof |
|---|---|
| Static source | DI uses Data Source only. Prior metadata interpretation applies to the matching binary. Actual production pragmas remain unobserved. |
| Debug files | All seven listed hashes rechecked. They identify disk files only. |
| Loaded modules | Capture absolute loaded managed and native paths and hashes in the supported process. |
| Distribution | Obtain real artifact version, digest, signing or provenance record, RID and manifest. |
| Native runtime | Record sqlite_version and sqlite_source_id from the exact loaded provider per release. |
| Callback behavior | Historical isolated evidence only. Review argument validation, flag safety and root lifetime. |
| Concurrent isolation | Require simultaneous independent, reopened and stale handle probes. |
| Failure behavior | Inject registration, precommit revocation and cleanup faults with commit and rollback traces. |
| Retirement | Capture native close completion and outstanding callback counts independently of logical disposal. |

### Release qualification checklist

1. Obtain the actual distribution, capture version, architecture, manifest and hashes, then compare installed and loaded paths, native source ID, runtime version and module hashes against that inventory.
2. **Q1-06 · OUTSTANDING.** Capture EF-generated SQL, alternate unique keys, raw DML, bulk, UPSERT, REPLACE, cascades, alternate contexts, old binary and startup/seed/restore probes. Prove ordinary CRUD and operational restore audit still work.
3. **Q1-07 · OUTSTANDING.** Instrument native and logical lifetimes on concurrent handles, pooled negative control, nonpooled retries, cancellation, stale callbacks, close and reopen, failed registration, failed revocation and physical retirement. Require explicit proof of no reused authority even if a pointer value recurs.
4. Repeat on Debug and the supported distribution. Review Windows ACLs for database and backups. Same-user processes may access files or redefine callbacks. Require an explicit residual-risk decision or stronger process isolation. No trigger-only hostile-process guarantee.

## CR-06 · Operational recovery

**Ambiguity.** A snapshot or file swap does not prove recoverability or exclude other writers.

**RESOLVED — DOCUMENTATION ONLY.** Operations never arm guards. Reopen only on verified recovery. AD-03, AG-03, TQ7, TQ10 remain unchanged. See E5, E7 in readiness and CR-06-01 through CR-06-12 in acceptance.

**OUTSTANDING.** Rehearse interruption, prior clients, restoration, scheduled retention and external evidence.

### Operational access matrix

All rows require task-specific operational access without either posting capability. Source facts are CONFIRMED CURRENT. Enforcement and rehearsal are OUTSTANDING.

| Task and source | Observed path | Missing control |
|---|---|---|
| [App.OnLaunched](../src/Kirana.App/App.xaml.cs) 104–133, 189, 271–276 | Scoped MigrateAsync, permission and expense seed, scheduled backup | Pre-open compatibility fence, verified pre-upgrade backup and separate seed scope |
| [KiranaDbContextFactory.CreateDbContext](../src/Kirana.Infrastructure/Persistence/KiranaDbContextFactory.cs) 19–32 | KIRANA_MIGRATION_DB or AppPaths default, direct construction | Require explicit isolated tool target and deny posting |
| [SqliteBackupService](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs) 31, 107, 135, 243–290, 318–321 | CreateBackupAsync, metadata saves, retention, SnapshotDatabase uses BackupDatabase and integrity_check helper | Verify candidate identity, migration history, security manifest, retention and protected storage |
| [AutomaticBackupScheduler](../src/Kirana.Application/Backup/AutomaticBackupScheduler.cs) 10–54 | Configurable daily or weekly, can be disabled, optional cloud upload | Daily automatic plus weekly separate protected copy, monthly archive and monthly restore test require independent evidence |
| [SqliteRestoreService.RestoreAsync](../src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs) 55–114, 133–147, 200–222 | Safety backup, asset restore, pool clearing, staged File.Copy, replace or move, separate raw INSERT into AuditLogs | Cross-process drain and phase-aware evidence. Clearing pools cannot establish writer exclusion. |
| [SqliteDatabaseMaintenanceService](../src/Kirana.Infrastructure/Maintenance/SqliteDatabaseMaintenanceService.cs) 68–103 | integrity_check, VACUUM and ANALYZE via raw command or ExecuteSqlRawAsync | Restrict command allowlist and exclude concurrent incompatible tasks |

**Recovery hazard.** Restore swaps the database at line 96 before the audit call at 101. The catch at 110–114 can report that prior data stayed in place even after a successful swap if the audit fails. Assets may already have changed at 94. This is a source-level failure path, not a reproduced incident.

### Proposed rehearsal and interruption handling

| Phase or fault | Required action and evidence |
|---|---|
| Before upgrade or restore | Verify build compatibility against schema and supported migration history. Reject incompatible writers before migration or seed. Drain both executors across processes. Capture a consistent safety snapshot and assets with digest, schema, lineage and high-water marks. Abort on failure. |
| Transactional migration interrupted | Roll back, confirm migration history and original object definitions. Keep offline on any mismatch. |
| Rebuild or nontransactional DDL interrupted | Preserve failed copy and external journal. Do not blindly rerun. Recover verified baseline offline or use reviewed forward repair. Recreate exact indexes and triggers after final renames. |
| Unknown swap or post-swap audit failure | Determine actual file and asset identities from external evidence. Report unknown or replaced state. Preserve both copies, reconcile intervening commands, resume only after verified audit. |
| Candidate verification | Compare integrity_check, foreign_key_check, schema, migration IDs, indexes, guards, FKs, balances, sequence counters, seals and stock. Probe an actual old executable against an isolated upgraded copy. A new-client version check alone cannot stop old processes. |
| Reopen or downgrade | Require all checks, release lock and preserve actor, UTC phase history, evidence hashes and results externally. Rehearse reversible preactivation downgrade only on copies. Refuse destructive downgrade after posting. |

**OPEN.** The current code does not establish a durable cross-process fence, independently witnessed active generation, atomic asset transition or safe recovery after a failed post-swap audit. The proposed phase model is in the architecture. Hold reopening until these can be demonstrated.

## Gate conclusion

Implementation readiness is blocked by the six unresolved prerequisite groups in readiness. The approved 28 decisions remain intact. No database access, migration, restore rehearsal, posting or test execution occurred. **Implementation remains BLOCKED and NOT AUTHORIZED.**
