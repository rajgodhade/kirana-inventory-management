# Phase 19A Q1 Condition 1 — Production factory enforcement audit

**BLOCKED for production closure.** The current three main posting commands use a pool-eligible general context. There is no exclusive posting path to enforce. The [isolated provider proof](Phase19AQ1Condition1ProviderEvidence.md) establishes a viable future design and the stale-handle risk. No production authorization leak was observed or induced in this audit.

## 1. Repository identity and verification

Static review of dev at `8e0ea68934b640d1b0298a4a42127361bffd2096`. The initial tree contained six untracked files under docs, all with prefix Phase19A and suffixes BusinessPolicy.md, DecisionRegister.md, ImplementationReadiness.md, Q1Condition1ProviderEvidence.md, Q1SQLiteFinancialIntegrityReview.md and TechnicalDesign.md. No tracked changes. The evidence report SHA-256 was `7298C6693120243F311C1B7897DE59C6E467E6CE773A848CA53C8E21B1010996`. The new audit is the only intended addition.

Scope covers production src, both DI modules, App startup, all direct save sites, raw commands, migrations, backup/restore and provider metadata. No application, EF tooling or database was opened. Section 3 gives exact call sites. The manifest below covers those writers and connection-related sources. Paths in tables are relative to src unless otherwise stated.

<details>
<summary>SHA-256 source manifest at inspection</summary>

```text
4fddb068ed80d709be1536ea3ff781797886b82c1b02e166904ff72eebe2bce0  src/Kirana.App/App.xaml.cs
4b7fb82474f260227205594804a8e72a58d025166dd36dc963943fd3d8a1428c  src/Kirana.App/Theming/ThemeService.cs
80ecd7e5f447feb5cda01d339cdd3f12852f0c8c15fb8ef04f8127358a64101c  src/Kirana.App/ViewModels/DatabaseMaintenanceViewModel.cs
26c853f8829d0ba6df237c3afc0b1d66c25c6d16a8ec99de9c11f283758540e8  src/Kirana.App/ViewModels/HardwareViewModels.cs
a1469bce16fe6bae6b7ff9c7c9027cb5ccad8c8953186e4081b056362e1d760d  src/Kirana.App/ViewModels/SettingsViewModel.cs
34ffc68bd27c5083c49f8801442d9a927a92b192ce6283148de28595f5f951f7  src/Kirana.Application/Abstractions/IAppPaths.cs
e1ca497bea6975fbe7d7214b23d2821725e8ca3b37c16335b602d519be1b41ce  src/Kirana.Application/Abstractions/IKiranaDbContext.cs
d1a65d71b5e18d97e5104d21a150e96c95003f35ff7a19fe28f4fdf5f798c943  src/Kirana.Application/Authentication/AuthenticationService.cs
e79124a111e3215b9aa98ef019077e7baf7d57495db8c6f90e2537e06e415c01  src/Kirana.Application/Barcodes/BarcodeService.cs
bd14bf3bbf4a327984858e1ef70cec2e3d20b9c22fc38a1d8ca5ab9e4399e51f  src/Kirana.Application/Billing/HeldBillService.cs
7a02b18430eda741db2a36d9aed0eb3ba7c292a4c2bf75a15ecf2afeb34d9eeb  src/Kirana.Application/Billing/SaleService.cs
93614331454204fb918adfae57dc882fcd0dddd2c4fe3dda3fe67af0a8b40d5e  src/Kirana.Application/CashRegisters/CashRegisterService.cs
b224e00e4741100dd6fe19ab3ba89913c58424e216e3fab6a7f60b459171350a  src/Kirana.Application/CloudBackup/CloudBackupService.cs
921c445dd9d92623d3f95d12aef22fb7419f1220454420eb20699ffa351b0d2f  src/Kirana.Application/Customers/CustomerCreditService.cs
abe0afd79afa20544d849e2d78c1793f365e805deef617b995dcd3a89e178583  src/Kirana.Application/Customers/CustomerService.cs
9c018b8c8fd473750f7286dca72768f99eda8a2dca73ea794502ba010bac41c1  src/Kirana.Application/DependencyInjection.cs
68720a269cc987534e456cdcff1d2cdb20b50e48e7d833ae5eb29d1b524614fe  src/Kirana.Application/Expenses/ExpenseCategoryService.cs
573df64c6cc3981955a4fcae7a852f7ffdfc0d94d73a5d9fdea65101e175120c  src/Kirana.Application/Expenses/ExpenseService.cs
ac3c86db1301d56935f62fe0a6366feb9e2e790b7c4e5a30f4738beac077af97  src/Kirana.Application/Hardware/HardwareSettingsService.cs
8efdeb811bca18be8b0699187f9baa4b2a721bcdebef282316eb576a5446bea1  src/Kirana.Application/Inventories/InventoryAdjustmentService.cs
57c978532ecf477f232b58de085c17145e6d810b60f761b17da0e984e5d9526e  src/Kirana.Application/Inventories/InventoryService.cs
ab973fcfea5f8991283b12f8e2231f53b6efbf980ba9036bb5d47694cb37884c  src/Kirana.Application/Maintenance/MaintenanceModels.cs
c1f6261d4d55496ecb8dd8087ec901ab7b297f14da2b6c7d27e378087a72db19  src/Kirana.Application/Products/BrandService.cs
a9a665423e011e0af340d33498eef74da5965e891830a0d5bccc4baa2ba71cfc  src/Kirana.Application/Products/CategoryService.cs
317887fddd438739e70702a01a3f68e2c9c2c59801b41d85aa5adcbf03edd1f3  src/Kirana.Application/Products/ProductImportService.cs
5ea6df1e26bfc2ee3841d918629b8d6f06028dfe60cd5ad8e05fe2806d7f0de5  src/Kirana.Application/Products/ProductPricingService.cs
9216f01ab855ed15bd15b3f901c20c006de1d273dc2d7dd92b8243bf7b15b7e7  src/Kirana.Application/Products/ProductService.cs
2aca5877a982e78b12245f7072b004e8b13e117e366ea81291a8fa6c4370a9ac  src/Kirana.Application/Promotions/PromotionService.cs
b9ddd9bd0e9b9e4693a3c1ed1bf30ac4888154fb13c038e3407576aaa0e8816c  src/Kirana.Application/Purchasing/GoodsReceiptService.cs
b67599d0ed62158831892a59ad927aa950b00f714ac2f829223f08f6cb52d1ff  src/Kirana.Application/Purchasing/PurchaseOrderService.cs
6e384ebad2948aad2bf149ddd0a594562e5cdbd8dc905ce040ee98d77d0c7435  src/Kirana.Application/Purchasing/PurchaseService.cs
cfaf597765c1d3420bbf0bd9d75477da42677ddcd18d3c3e4150022a817f0b3d  src/Kirana.Application/Purchasing/SupplierService.cs
98e47f2bff0b37e88e26120438477ea192f1b59d2ac692c4ef0cee8ee8e69425  src/Kirana.Application/Returns/PurchaseReturnService.cs
bdd6afd033b011c274bd31963a041edabd57abd47dde87cd9d81ee1d209047cf  src/Kirana.Application/Returns/SalesReturnService.cs
670d6dead85b673ec3440338d40e60e89ae990e2c47079f1c51d509a87b1d309  src/Kirana.Application/Setup/FirstTimeSetupService.cs
d319f9e66cdc3eb9c1613a36883497080e92cc8b4c861dde3c0595f71fddcb5e  src/Kirana.Application/Setup/PermissionSeedingService.cs
f7e43e458dd6adf798709d83335442ca2e00b220c27bfcf799cc18ad8d9884e9  src/Kirana.Application/StockCounts/StockCountService.cs
fcf8a57b145e08126b3c6d2af5ac445381590d81ffec675291910488aca7eef5  src/Kirana.Application/Taxation/StoreTaxIdentityService.cs
3ab6455bbbe92c13c95707b3982b1736978e4bfe925287282327aedae582cb38  src/Kirana.Application/Users/UserManagementService.cs
c7d67a113c4f984185d87efb5e7c2f93cef826338ac4eb58ad15f811c366d9b3  src/Kirana.Infrastructure/Backup/SqliteBackupService.cs
6381ed2ae6dc52471b1f80509f5d910b8f812fb0feba71d95e78d709a30df0a5  src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs
15b3646b61a1e41d264e5696145ff307a0179db3f58078a76b24d3e653ed4712  src/Kirana.Infrastructure/DependencyInjection.cs
626d531df20bb2441f60ee67daef8d48abb639fb833e77cdba2938c3dd5129e6  src/Kirana.Infrastructure/Maintenance/SqliteDatabaseMaintenanceService.cs
8bea64541f49744aac7b986b09710ba93c44f9e2f4e42fbc05fe48586bd34c1b  src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs
706e7062692d0feb5ac6e1b0689b7772f3f9ed14fb653e862015f9f89dc9893a  src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs
0db1390295741bdee95c1fe4efdadfdaef07a1f4591f082bfdebf23ccc489bdc  src/Kirana.Infrastructure/Persistence/KiranaDbContext.cs
e98478ff80e5620418c1475bd00990514a863ebf967df817fb338ad20fa172a6  src/Kirana.Infrastructure/Persistence/KiranaDbContextFactory.cs
931ad1daeb985da673b37e58b0cf3b6e9fbdc63da1f974ad244253904bf49da3  src/Kirana.Infrastructure/Persistence/Migrations/KiranaDbContextModelSnapshot.cs
51557b2bca28659637a4b74f8224702e710229415d498d8d82c9c599f16bb37b  src/Kirana.Infrastructure/Storage/AppPaths.cs
```

</details>

## 2. Connection-path inventory

### Resolution evidence

[App.xaml.cs](../src/Kirana.App/App.xaml.cs#L85) registers AddApplication and AddInfrastructure and exposes host.Services. [Infrastructure DI](../src/Kirana.Infrastructure/DependencyInjection.cs#L25) configures UseSqlite with Data Source from singleton IAppPaths. [AppPaths](../src/Kirana.Infrastructure/Storage/AppPaths.cs) resolves LocalApplicationData/Kirana/Data/kirana.db and creates directories when constructed. This audit read the source without constructing it. No configuration override was found in the runtime registration. [Application DI](../src/Kirana.Application/DependencyInjection.cs) registers scoped services. The concrete context and IKiranaDbContext alias share a tracker within a scope. App.Services root resolutions can extend scoped state or fail when scope validation is enabled. EF context lifetime and SQLite physical pooling are independent.

Verified without opening a connection. Parsed representative Data Source strings with Microsoft.Data.Sqlite.Core 10.0.10 netstandard2.0 SqliteConnectionStringBuilder under Windows PowerShell. Direct reflection on the app's net8.0 asset could not resolve System.Data.Common 8 in that host. Cross-checked the **actual x64 Debug DLL** with Mono.Cecil IL inspection. Both constructors set _pooling to 1, _cache starts at zero (Default=0, Private=1, Shared=2), getters read those fields and the string constructor then applies supplied options. DLL SHA-256 `1078D41C6C0F2CEE48A8B706E3A54CE145705993F19F703D2B3BDF2ABCC59088` matched the local net8.0 package asset. EF SQLite's SqliteRelationalConnection.CreateDbConnection passes the validated string to SqliteConnection. Its separate CreateReadOnlyConnection sets ReadOnly and Pooling=false. No release identity is inferred.

| Profile | Parsed options for ordinary file paths | Meaning |
|---|---|---|
| G | Data Source alone → True, Default, ReadWriteCreate | Provider pooling enabled for ordinary file-backed connections. Actual reuse depends on lifetime and pool. |
| B | Data Source plus Pooling=False → False, Default, ReadWriteCreate | Nonpooled, write capable |
| R | B plus Mode=ReadOnly → False, Default, ReadOnly | Nonpooled read-only |
| P | Data Source plus Pooling=False and Cache=Private → False, Private, ReadWriteCreate | Parser control only. Future writer should additionally require Mode=ReadWrite for an existing store. |

Default is the resolved provider cache mode. It is not evidence that private cache was explicitly selected. Native process-wide cache state was not measured. Current strings interpolate paths. A semicolon or URI option can change parsing, especially for tooling overrides. Settings assume plain paths without added keywords. No actual operator-supplied override was executed.

### Acquisition and authority

No production registration of an armed callback or financial executor was found. Consequently **none** of these paths currently obtains or retains a real posting token. G could retain a raw callback if someone armed a pooled handle in future. B and R have no pool handoff. No path should be allowed to arm by virtue of having a connection. The last column identifies present reach outside the proposed executor, not a claim that deployed triggers were defeated.

| Caller → acquisition | String/profile | Write reach and bypass |
|---|---|---|
| POS, customer, return, management and other scoped services → KiranaDbContext / IKiranaDbContext | DI store G | Direct protected writes today. General DatabaseFacade also exposes raw SQL and connection access. |
| App.OnLaunched:110 → scoped MigrateAsync | DI store G | Privileged DDL, migration history and data transformations. No posting boundary. EF internal existence probes may use R. |
| App startup → setup check, FirstTimeSetupService, PermissionSeedingService, ExpenseCategoryService, theme/settings | DI store G | Setup and settings writes. Same unrestricted context type, no reason for financial rights. |
| App:276 scheduler, BackupManagerViewModel, cloud and pre-restore safety backup → backup metadata and audit | DI store G | BackupRecords, AppSettings and audit saves. Can flush pending tracked writes. |
| dotnet ef → [KiranaDbContextFactory](../src/Kirana.Infrastructure/Persistence/KiranaDbContextFactory.cs#L22) | KIRANA_MIGRATION_DB when nonblank, else AppPaths store G | Independent tooling context. Can target store and mutate schema/data. CLI overrides require separate validation. |
| DatabaseMaintenanceViewModel → SqliteDatabaseMaintenanceService:63,103,125,172 | DI G via GetDbConnection / ExecuteSqlRawAsync | Diagnostics, integrity, VACUUM, ANALYZE and service audit. No identified direct retail DML. Raw handle is write capable. |
| [SqliteBackupService](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs#L277) → BackupDatabase | ExclusiveConnectionString store source B and temporary destination B | Reads store through a writable connection, writes whole destination outside EF. No posting need. |
| Backup validation and restore staging → RunIntegrityCheck:318, ReadRowCounts:237 | Extracted or staged file R | Read only. No protected write bypass. |
| RestoreViewModel:118 → [SqliteRestoreService](../src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs#L127) | File swap, no pool/cache setting | Whole-file replacement bypasses row guards. ClearAllPools alone cannot exclude open users. |
| Restore → RecordRestoreInRestoredDatabase:202–222 | Restored path B | Direct INSERT into AuditLogs outside EF. Preserve RestorePerformed without allowing posting seals. |
| EF internal read-only clone where invoked | Derived string R for ordinary G | Read-only probe, no authority. HardwareViewModels:312 reads assembly version only. |

## 3. Financial write bypass inventory

All 93 direct saves below use the general context family G, including injected helpers and explicit application scopes. Search found 94 textual matches including the IKiranaDbContext declaration. No separate synchronous production save invocation was found. The index lists containing methods and line numbers. It does not imply that every writer posts financial data.

| File | Save sites |
|---|---|
| [Kirana.App/Theming/ThemeService.cs](../src/Kirana.App/Theming/ThemeService.cs) | SetModeAsync@78 |
| [Kirana.App/ViewModels/SettingsViewModel.cs](../src/Kirana.App/ViewModels/SettingsViewModel.cs) | SaveBackupSettingAsync@308, SavePinToggleAsync@423, SaveAsync@449 |
| [Kirana.Application/Authentication/AuthenticationService.cs](../src/Kirana.Application/Authentication/AuthenticationService.cs) | AuthenticateAsync@203, AuthenticateAsync@216 |
| [Kirana.Application/Barcodes/BarcodeService.cs](../src/Kirana.Application/Barcodes/BarcodeService.cs) | AddBarcodeAsync@175, UpdateBarcodeValueAsync@203, SetPrimaryAsync@242, SetPrimaryAsync@245, SetBarcodeActiveAsync@304, SetBarcodeActiveAsync@313, RemoveBarcodeAsync@359 |
| [Kirana.Application/Billing/HeldBillService.cs](../src/Kirana.Application/Billing/HeldBillService.cs) | HoldAsync@44, ResumeAsync@65 |
| [Kirana.Application/Billing/SaleService.cs](../src/Kirana.Application/Billing/SaleService.cs) | CompleteSaleAsync@374 |
| [Kirana.Application/CashRegisters/CashRegisterService.cs](../src/Kirana.Application/CashRegisters/CashRegisterService.cs) | OpenAsync@49, RecordMovementAsync@108, CloseAsync@174 |
| [Kirana.Application/CloudBackup/CloudBackupService.cs](../src/Kirana.Application/CloudBackup/CloudBackupService.cs) | ConnectAsync@41, DisconnectAsync@51, UploadValidatedBackupAsync@87 |
| [Kirana.Application/Customers/CustomerCreditService.cs](../src/Kirana.Application/Customers/CustomerCreditService.cs) | RecordRepaymentAsync@102 |
| [Kirana.Application/Customers/CustomerService.cs](../src/Kirana.Application/Customers/CustomerService.cs) | CreateAsync@40, UpdateAsync@74, SetActiveAsync@115 |
| [Kirana.Application/Expenses/ExpenseCategoryService.cs](../src/Kirana.Application/Expenses/ExpenseCategoryService.cs) | CreateAsync@61, UpdateAsync@85, SetActiveAsync@109, DeleteAsync@142, SeedDefaultsAsync@180 |
| [Kirana.Application/Expenses/ExpenseService.cs](../src/Kirana.Application/Expenses/ExpenseService.cs) | CreateAsync@58, UpdateAsync@100, DeleteAsync@122 |
| [Kirana.Application/Hardware/HardwareSettingsService.cs](../src/Kirana.Application/Hardware/HardwareSettingsService.cs) | SaveAsync@46, RecordTestAsync@76 |
| [Kirana.Application/Inventories/InventoryAdjustmentService.cs](../src/Kirana.Application/Inventories/InventoryAdjustmentService.cs) | CreateAsync@228 |
| [Kirana.Application/Inventories/InventoryService.cs](../src/Kirana.Application/Inventories/InventoryService.cs) | AdjustStockAsync@76, AddBatchAsync@149, UpdateBatchExpiryAsync@179 |
| [Kirana.Application/Products/BrandService.cs](../src/Kirana.Application/Products/BrandService.cs) | CreateAsync@34, RenameAsync@58, SetActiveAsync@73 |
| [Kirana.Application/Products/CategoryService.cs](../src/Kirana.Application/Products/CategoryService.cs) | CreateAsync@34, RenameAsync@58, SetActiveAsync@73 |
| [Kirana.Application/Products/ProductImportService.cs](../src/Kirana.Application/Products/ProductImportService.cs) | CommitAsync@486, ResolveLookupAsync@546 |
| [Kirana.Application/Products/ProductPricingService.cs](../src/Kirana.Application/Products/ProductPricingService.cs) | SetPriceAsync@77, RemovePriceAsync@196 |
| [Kirana.Application/Products/ProductService.cs](../src/Kirana.Application/Products/ProductService.cs) | CreateAsync@112, UpdateAsync@198, SetActiveAsync@236 |
| [Kirana.Application/Promotions/PromotionService.cs](../src/Kirana.Application/Promotions/PromotionService.cs) | CreateAsync@35, UpdateAsync@52, SetActiveAsync@71, DeleteAsync@85 |
| [Kirana.Application/Purchasing/GoodsReceiptService.cs](../src/Kirana.Application/Purchasing/GoodsReceiptService.cs) | CreateDraftAsync@100, CompleteAsync@163, CancelAsync@192 |
| [Kirana.Application/Purchasing/PurchaseOrderService.cs](../src/Kirana.Application/Purchasing/PurchaseOrderService.cs) | CreateDraftAsync@30, UpdateDraftAsync@46, SubmitAsync@74, CancelAsync@92 |
| [Kirana.Application/Purchasing/PurchaseService.cs](../src/Kirana.Application/Purchasing/PurchaseService.cs) | FinalizePurchaseAsync@302, RecordPaymentAsync@365 |
| [Kirana.Application/Purchasing/SupplierService.cs](../src/Kirana.Application/Purchasing/SupplierService.cs) | CreateAsync@40, UpdateAsync@67, SetActiveAsync@96 |
| [Kirana.Application/Returns/PurchaseReturnService.cs](../src/Kirana.Application/Returns/PurchaseReturnService.cs) | ProcessReturnAsync@279 |
| [Kirana.Application/Returns/SalesReturnService.cs](../src/Kirana.Application/Returns/SalesReturnService.cs) | ProcessReturnAsync@268 |
| [Kirana.Application/Setup/FirstTimeSetupService.cs](../src/Kirana.Application/Setup/FirstTimeSetupService.cs) | CompleteSetupAsync@80 |
| [Kirana.Application/Setup/PermissionSeedingService.cs](../src/Kirana.Application/Setup/PermissionSeedingService.cs) | SyncPermissionsAsync@32, SyncPermissionsAsync@47 |
| [Kirana.Application/StockCounts/StockCountService.cs](../src/Kirana.Application/StockCounts/StockCountService.cs) | StartAsync@83, AddItemAsync@134, SetCountedQuantityAsync@189, RemoveItemAsync@213, SetNotesAsync@224, CancelAsync@239, FinalizeAsync@439 |
| [Kirana.Application/Taxation/StoreTaxIdentityService.cs](../src/Kirana.Application/Taxation/StoreTaxIdentityService.cs) | UpdateAsync@47 |
| [Kirana.Application/Users/UserManagementService.cs](../src/Kirana.Application/Users/UserManagementService.cs) | CreateAsync@47, UpdateAsync@74, SetActiveAsync@101, ResetPasswordAsync@119, SetPinAsync@134, UnlockAccountAsync@150 |
| [Kirana.Infrastructure/Backup/SqliteBackupService.cs](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs) | CreateBackupAsync@107, DeleteBackupAsync@231, CleanupExpiredBackupsAsync@263 |
| [Kirana.Infrastructure/Persistence/EfAuditLogger.cs](../src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs) | RecordAsync@29 |
| [Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs](../src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs) | NextNumericAsync@33 |

### Protected and shared paths

- PosShellPage:580 → PaymentViewModel:374 → SaleService.CompleteSaleAsync. Invoice-{year} sequence at 228, inventory and movements at 312–315, tender rows, customer cache and credit principal/remaining at 343–354, sale save at 374 and audit from 376. Include sale items, promotion evidence and any associated batch effects in the same attempt. Anonymous ordinary POS must use the same executor.
- CustomersPage and CustomerLedgerPage → CreditPaymentDialog:54 → CustomerLedgerViewModel:177 → CustomerCreditService.RecordRepaymentAsync. CreditReceipt sequence at 51, FIFO remaining and allocations at 73–77, cache at 97, receipt at 100–102, audit at 104. CustomerService.SetActiveAsync is a separate lifecycle writer. Customer creation and edits must never supply arbitrary opening or projection values.
- NewSalesReturnPage:24 → SalesReturnViewModels:276 → SalesReturnService.ProcessReturnAsync. SalesReturn sequence at 200, lines at 231, stock, damaged movements and batches through ApplyStockForReturnedLine, late refund resolution at 253 and StoreCredit cache subtraction at 260, save at 268, audit from 270. No standalone wallet, funding allocation, payout-event or recovery writer exists. CashRegisterService reads legacy cash refunds. Future postings require exclusive routes from introduction.
- EfSequenceGenerator.NextNumericAsync reads/increments SequenceCounters and saves the tracker. EfAuditLogger.RecordAsync adds AuditLogs and saves the tracker. Neither owns an exclusive financial context. Sequence, main save and audit may persist separately. Existing CashRegisterService transactions do not establish posting authority. Receipt-print logs, authentication, backup and maintenance audits are ordinary events. AuthenticationService:112 even starts an unawaited audit. Never share their tracker with posting.
- Shared stock writers include opening stock in ProductService and ProductImportService, InventoryService adjustments and batch work, InventoryAdjustmentService.CreateAsync, StockCountService.FinalizeAsync, PurchaseService.FinalizePurchaseAsync and PurchaseReturnService.ProcessReturnAsync. Goods receipts and orders maintain procurement state. Protect sale/return-linked movements and corresponding quantities while preserving independently authorized inventory workflows. An unrestricted generic quantity change can undermine stock reconciliation even without mutating debt.
- Cash register sessions and movements, supplier payments, purchases, purchase returns and expenses have independent financial authority requirements. They are not customer postings. Keep their legitimate sequences and audits separate. Catalog, pricing, settings, setup, user, cloud and held-bill saves are indirect risks only through shared state or broad write access. A later unrelated save can flush staged changes after a failed command.
- No raw SQL retail posting, ExecuteUpdate or ExecuteDelete was located outside migrations. Maintenance and restore are the raw paths above. Migration 20260804054321_AddCustomerLedgerAndUdhaar.cs:34–47 directly updates Customers and writes SequenceCounters. Other migrations backfill settings, barcodes and prices. Schema privileges cannot be controlled solely by EF save interception.

## 4. Confirmed gaps versus proposed safeguards

| Confirmed exposure | Required control before cutover |
|---|---|
| G defaults to pooling, and scoped services can be root-resolved | Isolate each attempt physically and logically. Never arm G, even if its pooling is later disabled. |
| General EF has public DbSets and DatabaseFacade | Restrict protected mutations at application, EF and persistent trigger boundaries. A read-only interface alone is insufficient. |
| Raw restore audit and privileged migration paths | Deny posting contexts, allow only separately scoped operational work. Treat database replacement as an offline trust boundary. |
| Shared save helpers | Stage financial counters and terminal audit exclusively on the attempt. Preserve nonfinancial helpers outside it. |
| Prior pool experiment retained the callback | Prohibit pooling, revoke on every exit and verify disposal. No production predicate exists yet to revoke. |

## 5. Proposed architecture

1. Expose typed financial commands through Application only. Infrastructure owns an internal sealed executor and private attempt factory. Register the command interface only. Do not register an armable token, factory, writable posting context or arbitrary delegate accepting a context. No ambient static, AsyncLocal or service-locator authority. Only the executor holds the arming capability. Ordinary callers receive immutable results.
2. Build from a validated canonical store file path using SqliteConnectionStringBuilder, rejecting URI and free-form connection-string overrides. Require explicitly serialized Pooling=False, Cache=Private and Mode=ReadWrite. Verify explicit keywords and effective values before opening. Reject missing, duplicate or contrary options. Use one new unpooled physical connection and one fresh nonpooled EF context per attempt. Never silently reopen a broken connection.
3. Register a default-deny connection-local predicate before guarded SQL. Verify flags, trusted_schema OFF, recursive_triggers ON, foreign_keys ON and guard manifest. Nonposting connections either lack the function and fail protected DML or receive an always-deny implementation for shared-table compatibility. No mutable arming object on these paths. Review innocuous-function safety per the provider evidence.
4. Acquire the non-deferred writer transaction and enlist EF via UseTransaction on that exact connection. Assert reference equality and transaction identity for every command including helper saves. Check actor, replay key, versions, quantities and funding under lock. Arm only the approved key, mutation phase, allowed rows and values. Use permanent guards for protected inserts, immutable columns, deletes, alternate-key replacement, UPSERT, protected audit types and financial sequence keys. Reject NULL and missing authority. Validate stock linkage and cross-row invariants transactionally. No broad bypass for migration or backup.
5. Flush dependencies per Q1 review, then stage the terminal audit and replay result. Revoke before commit. On any failure revoke before rollback, and revoke unconditionally in finally. Use nested noncancelable cleanup so rollback failure cannot skip transaction, context and physical connection disposal. Never pool, cache or reuse the callback or tracker. Deterministic rejection may use the reviewed savepoint path with only rejection-specific audit rights.
6. Retry only classified transient failures after known rollback, with bounded whole-attempt retries and fresh resources even when the operation key stays constant. On ambiguous commit retire the original attempt and use a fresh inactive authoritative lookup after writer serialization. Return sealed matching result, conflict on mismatch, hold inconsistent or unavailable evidence for reconciliation. Only proven absence permits safe resubmission. Never repeat human payment.
7. Require exclusive maintenance before file swap or schema change, drain every active handle, validate backup and guard manifest before service resumes. Keep general contexts restricted after cutover, including older clients. File replacement, hostile DDL or a locally forged function requires OS and deployment controls. SQLite triggers alone cannot authenticate a file owner.

## 6. Architecture-test matrix

Proposed only. Use isolated file-backed databases and instrument connection opens, native handle lifetime, context IDs, transaction IDs, key, attempt number and callback state without logging secrets. A reused pointer address alone does not establish a reused live handle.

| ID | Deliberate fault or exercise | Required evidence |
|---|---|---|
| A1 | Omit pooling or cache, force True/Shared, inject URI or extra options | Static factory allowlist and effective-options assertions reject before arming. Positive control accepts only explicit private nonpooled writer. |
| A2 | Add direct EF save, raw command, bulk update/delete or tracked graph mutation from generic DI | Roslyn symbol and call-graph checks flag nonapproved owners. Persistent guards independently reject writes, including a later settings save flushing staged financial state. |
| A3 | Register or call raw function, native interop or arm method outside executor | CI fails on unapproved references and DI exposure. Other connections cannot authorize same key, even while executor is active. |
| A4 | Substitute a second context/connection for audit, stock or sequence | Runtime identity assertion aborts. No surviving counters, success audit, stock or balances. |
| A5 | Force busy retry, stale context, cancellation, rollback or dispose exception | Unique attempt resources, prior capability revoked, no stale write, physical handle closed or quarantined. No duplicate terminal result. |
| A6 | Startup, migration, seed, design tooling, backup, maintenance and restore | Capture every open including raw and internal read clones. None can arm. Verify real setup and ordinary RestorePerformed audit work while financial seals fail. |
| A7 | Run old executable and direct SQL against disposable upgraded copy | Reject protected parent/child edits, cascades, REPLACE and UPSERT. Allow legitimate unrelated writes. |
| A8 | Concurrent anonymous POS, repayment and return, independent inventory adjustment | No authority crossover. One serialized effect per key, correct stock linkage and refreshed account versions. |
| A9 | Lose commit acknowledgement or restore older lineage | Fresh lookup recovers one result or holds unresolved. No blind retry or external payout repetition. |
| A10 | New package, factory, connection string or context registration | CI diff of approved acquisition sites and assembly references requires review. Verify loaded release hashes and repeat lifecycle and pool controls. |

## 7. Phased implementation plan

All filenames below are future proposals. Paths relative to src except tests relative to repository root. Existing service paths are exact in section 3.

| Phase and dependencies | Files and components | Acceptance |
|---|---|---|
| 1. Boundary inventory, after separate authorization | Add tests/Kirana.Tests/Architecture/FinancialWriterBoundaryTests.cs and tests/Kirana.Tests/Architecture/SqliteConnectionPathTests.cs. Inspect both DependencyInjection.cs files and Kirana.Application/Abstractions/IKiranaDbContext.cs. | Baseline all known sites. A1–A3 and A10 catch deliberate bypasses, no blanket exemption for Infrastructure. |
| 2. Factory and predicate, after 1 and provider review | Add Kirana.Infrastructure/Persistence/Financial/FinancialConnectionFactory.cs and PostingCapability.cs in that folder. Update Kirana.Infrastructure/DependencyInjection.cs. Add tests/Kirana.Tests/Persistence/PostingConnectionLifecycleTests.cs. | A1, A3, A5. Only executor can activate. No pool handoff or inherited capability. |
| 3. Executor and EF, after 2 and approved schema | Add Kirana.Application/Abstractions/IFinancialCommandExecutor.cs and Kirana.Infrastructure/Persistence/Financial/FinancialCommandExecutor.cs. Review Kirana.Infrastructure/Persistence/KiranaDbContext.cs and Kirana.Application/Abstractions/IKiranaDbContext.cs. Separate financial staging from EfAuditLogger.cs and EfSequenceGenerator.cs in Persistence. | A4, A5, A9. One connection and transaction, keyed replay, durable rejection handling and failure rollback. |
| 4. Service migration, after 3 | Move protected portions of SaleService.cs, CustomerCreditService.cs, CustomerService.cs and SalesReturnService.cs into typed handlers. Introduce Kirana.Application/Returns/ReturnSettlementPlanner.cs and Kirana.Application/Returns/PayoutCommandHandler.cs for future settlement, funding and payout work. Update CashRegisterService.cs and the section 3 stock writers at shared boundaries. Review Kirana.Application/DependencyInjection.cs and Kirana.App/ViewModels/PaymentViewModel.cs, CustomerLedgerViewModel.cs and SalesReturnViewModels.cs. | A2, A4, A8. No dual writer. All related effects share the attempt. Preserve independent procurement and inventory workflows. |
| 5. Guard and operational cutover, after 4 | Review Kirana.App/App.xaml.cs, Kirana.Infrastructure/Persistence/KiranaDbContextFactory.cs, Backup/SqliteBackupService.cs, Backup/SqliteRestoreService.cs and Maintenance/SqliteDatabaseMaintenanceService.cs under Kirana.Infrastructure. Plan guard definitions in Kirana.Infrastructure/Persistence/Financial/PostingGuardSchema.cs and a separately reviewed future migration. | A6–A7. Verify manifest, restore, seeding, cross-version rejection and explicit safe tooling target before activation. |
| 6. Release proof, after 5 | Add tests/Kirana.Tests/Persistence/FinancialFactoryIntegrationTests.cs, FinancialPostingFailureTests.cs and FinancialPostingConcurrencyTests.cs in that folder, plus tests/Kirana.App.Tests/FinancialPostingRouteTests.cs. Run the separate App test project explicitly. | A1–A10 on isolated copies, release binary evidence, migration and restore rehearsal, no pooled posting attempts. |

## 8. Remaining risks and unresolved questions

- Decide the enforceable shared-stock mutation protocol, especially generic quantity updates without a movement ID and legitimate non-retail writers. Do not grant the general tracker a posting token.
- Verify callback security, trigger compatibility, maintenance privileges, audit retention, replay after restore and the rejection-audit durability decision from the [Q1 review](Phase19AQ1SQLiteFinancialIntegrityReview.md).
- Static inspection cannot observe third-party runtime opens, deployment overrides or native process defaults. Debug metadata does not prove a distributed binary. Runtime tracing and the actual release remain outstanding.
- The existing nonpooled backup helper has neither explicit private cache nor posting restrictions. It must remain distinct from the approved writer. Explicit tooling targets and an offline upgrade procedure need review.

## 9. Verdict

**BLOCKED** for production enforcement. The inventory and implementation plan are complete. Current production DI permits pooled financial saves, and no exclusive executor, private application boundary or tested database enforcement exists. Closure requires a separately authorized implementation and passing integration evidence. No code change or production test is part of this audit.
