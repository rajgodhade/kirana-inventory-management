# GST Tax Identity and State Foundation

Phase 18A-1 adds normalized GST identity metadata. It does not change the existing sales or
purchase GST engines.

## State model

`IndianGstStateCatalog` is the single catalog of supported Indian states and union territories.
Each entry has a stable two-character GST code and a display name. Persisted `StateCode` is the
authoritative jurisdiction identity. Display names must be obtained from the catalog; application
logic must not infer a code from free-text address or state text.

`Store.State` remains for backward compatibility. When a user explicitly saves store tax identity,
its display value is synchronized from the selected catalog entry. It is not authoritative and the
migration does not convert it.

## Registration model

`GstRegistrationType` has exactly the foundation categories currently needed:

- `Regular`
- `Composition`
- `Unregistered`

The persisted value is nullable for legacy records. A missing value means “not reviewed or
specified”; it is not silently treated as Unregistered. Walk-in/consumer behavior remains a billing
concept and is not duplicated as a registration category.

## GSTIN validation

`GstinValidator` is shared by setup, store settings, customers, and suppliers. It distinguishes:

- missing GSTIN (allowed);
- structurally invalid GSTIN;
- valid GSTIN.

Structural validation checks the 15-character uppercase format, a supported GST state-code prefix,
and the base-36 checksum. If both GSTIN and `StateCode` are supplied, their state codes must match.
The validator never derives or overwrites the selected state.

Validation applies when creating or editing a record. Reads remain side-effect free, so incomplete
legacy data stays readable and is not silently repaired.

## Entity identity

- Store: existing `Name` is the trade name; `LegalName`, `StateCode`, and
  `GstRegistrationType` are added; existing `Gstin` is reused.
- Customer: `StateCode` and `GstRegistrationType` are added; existing address and GSTIN fields are
  reused.
- Supplier: `StateCode` and `GstRegistrationType` are added; existing address and GSTIN fields are
  reused.

Store changes use the existing Settings permission. Customer and supplier changes use their
existing permissions. Identity changes produce distinguishable audit actions with previous and new
values; no new audit subsystem or permission was introduced.

## Migration and historical-data policy

The Phase 18A-1 migration is additive. All seven new columns are nullable and have no data backfill
or default. Existing free-text state and GSTIN values are preserved byte-for-byte. Ambiguous legacy
records remain unresolved until a user explicitly reviews and saves them.

The migration does not update sales, sale items, purchases, purchase items, returns, payments,
inventory, or stock movements. Historical GST snapshots are never recalculated. Real-database
application requires a SHA-256-verified backup, a copy rehearsal, integrity and foreign-key checks,
and fingerprints of every pre-existing table.

## Explicitly outside Phase 18A-1

This phase does not implement CGST/SGST/IGST resolution, place of supply, GST/ITC/return reports,
reverse charge, CESS, B2B/B2C classification, invoice redesign, or tax-component migration. A
future jurisdiction phase may consume normalized `StateCode`; it must continue to use stored
historical transaction snapshots and the existing GST calculation services.

## Historical GST Identity Snapshots

Phase 18A-2 freezes the legal/GST identity that was known when a sale is completed or a purchase
is finalized. This is an identity-only change: stored taxable values, GST amounts, totals, payment
amounts, stock, and all calculation services are unchanged.

### Captured identity

Every new completed sale stores a capture timestamp plus the store trade/legal name, GSTIN,
normalized state code and display name, registration type, invoice address components, and contact
number. When the sale has a customer, it also stores the customer's name, phone, GSTIN, state,
registration type, and address. A walk-in sale stores no invented customer identity.

Every new finalized purchase stores the same buying-store identity and the supplier's name, stable
supplier code, GSTIN, state, registration type, and address. `HistoricalGstIdentitySnapshotFactory`
is the single copy policy used by both transaction services. Capture occurs before the transaction's
existing `SaveChanges` call, so the financial record and its identity snapshot commit atomically.

### Immutable reads

There is no snapshot edit service or update path. Invoice detail, invoice print/reprint, invoice
search/export/recent views, purchase detail/print/list/export, and return views prefer the snapshot
whenever `GstIdentitySnapshotCapturedAtUtc` is present. Editing or deleting mutable master details
therefore cannot rewrite a completed document's identity. Current logo and invoice footer remain
presentation settings rather than GST/legal identity.

Sales and purchase returns keep their existing relationship to the originating `Sale` or
`Purchase`; they do not duplicate or recompute identity. Return views and sales-return receipts use
the origin's frozen identity.

### Legacy policy

All new migration columns are nullable and the migration performs no data update. Existing sales
and purchases retain NULL snapshot fields because the application cannot know their historical
identity. A NULL capture timestamp identifies such a legacy document. Legacy documents remain
readable through the pre-existing current-master fallback, but that fallback is explicitly not
historical evidence and cannot guarantee identity immutability. No GSTIN-to-state inference,
current-master backfill, or other historical guessing is performed.

### Outside Phase 18A-2

This phase does not add CGST, SGST, IGST, CESS, place-of-supply logic, B2B/B2C classification,
reverse charge, GST return filing, new GST arithmetic, or any monetary recalculation. Those remain
future phases and must consume the stored transaction identity rather than mutable masters.

## Phase 18A-3 — GST Tax Jurisdiction Resolution

Phase 18A-3 introduces one deterministic Application-layer jurisdiction resolver. It is a pure,
read-only service: it has no database dependency, performs no writes, and does not alter GST
rates, taxable values, stored tax, totals, posting, payments, stock, or return behavior.

### Authoritative evidence and decision matrix

`StateCode` values already frozen by Phase 18A-2 are the only jurisdiction authority. The resolver
never derives a state from GSTIN prefixes, state display names, free-text addresses, registration
types, or current store/customer/supplier masters.

- Sale seller: `Sale.StoreStateCodeSnapshot`
- Sale buyer: `Sale.CustomerStateCodeSnapshot`
- Purchase seller: `Purchase.SupplierStateCodeSnapshot`
- Purchase buyer: `Purchase.StoreStateCodeSnapshot`

If both codes are supported by `IndianGstStateCatalog`, equal codes resolve to `IntraState` and
different codes resolve to `InterState`. Missing or invalid evidence resolves to `Unresolved` with
a specific reason. A null `GstIdentitySnapshotCapturedAtUtc` always means `LegacyTransaction` and
prevents any fallback. A walk-in sale has no customer state evidence and therefore remains
unresolved. GST registration classification remains separate from jurisdiction.

### Historical safety and returns

Resolution happens from the transaction snapshot each time it is read. Later master edits or
deletions cannot change the answer, and no read path backfills or repairs historical records.
Sales and purchase returns continue to reference their originating `Sale` or `Purchase`; callers
resolve that origin and no return-specific identity snapshot is created. Multiple returns against
one origin therefore share the same immutable jurisdiction evidence.

### Existing GST report integration

The existing GST report now uses `IGstJurisdictionResolver` for each stored sale and purchase.
Intra-state tax is shown as CGST plus SGST, inter-state tax as IGST, and transactions without
sufficient historical evidence in an explicit Unresolved GST column. The report continues to
aggregate the already-stored GST amounts through `IGstCalculationService`; it never recalculates
historical GST or reads current master state. This replaces the former blanket intra-state
assumption without creating a new reporting module.

### Persistence and scope

No migration or new column is required because Phase 18A-2 already persists all authoritative
inputs. Phase 18A-3 adds no tax-component persistence and no snapshot update path. Place-of-supply
exceptions, reverse charge, CESS, GST return filing, B2B/B2C classification, and new GST arithmetic
remain outside this phase.

## Phase 18A-4 — B2B/B2C GST Classification

Phase 18A-4 adds a centralized, deterministic classification foundation without changing GST
arithmetic, stored monetary values, posting, stock, payment, invoice, report-total, or export
behavior. `IGstTransactionClassifier` classifies historical party identity and
`IGstTaxContextResolver` composes that independent result with the Phase 18A-3 jurisdiction
resolver. Neither service depends on the database, UI, or mutable master data.

### Classification policy

- **B2B** means the completed sale snapshot records an authoritative `Regular` or `Composition`
  registration type and a GSTIN that passes the shared `GstinValidator`, including its match to
  the historical customer state when that state is present.
- **B2C** means the completed sale snapshot records `Unregistered`, or the new-format sale is
  structurally an explicit walk-in sale (`CustomerId` is null and the historical capture marker is
  present).
- **Unresolved** means historical evidence is insufficient or invalid. This includes a missing
  registration type, a missing/invalid registered-party GSTIN, or a legacy transaction without a
  Phase 18A-2 capture marker.

`RegistrationType` is the classification authority. A GSTIN is supporting identity evidence for
registered parties; it never creates B2B status by itself. A name, phone, address, state, or words
that look like a business name are not classification evidence. `StateCode` remains solely the
Phase 18A-3 jurisdiction authority and the classifier does not compare states or derive a state
from a GSTIN.

### Historical, walk-in, purchase, and return policy

Classification reads only immutable Phase 18A-2 transaction snapshots. Later edits to customer,
supplier, or store registration, GSTIN, state, legal name, or other master data cannot change a
completed transaction. Legacy transactions with no capture marker remain `Unresolved`; there is no
current-master fallback, backfill, or guessing.

A captured sale with no `CustomerId` is the existing explicit walk-in representation and resolves
to B2C. A legacy row with the same null customer reference remains unresolved because it lacks the
capture marker that distinguishes reviewed historical evidence.

Purchase terminology remains supplier-specific rather than calling suppliers B2C. Purchases
resolve to `RegisteredSupplier`, `UnregisteredSupplier`, or `Unresolved`, using the same historical
registration and GSTIN evidence policy. Sales returns and purchase returns delegate to their
originating transaction; no duplicate classification fields or return snapshots are introduced.

### Reporting, persistence, and scope

The existing GST report continues to aggregate stored GST values and expose the Phase 18A-3
jurisdiction split. Phase 18A-4 does not add B2B/B2C report columns or exports because no current
calculation, UI, or export consumer requires them. Unresolved classification is therefore not
silently presented as B2B or B2C. The resolver is available for a later explicitly scoped reporting
phase.

No migration is required: all authoritative classification inputs are already stored in the
Phase 18A-2 snapshots. This phase does not implement ITC, reverse charge, CESS, GST filing,
e-invoicing, e-way bills, HSN classification, new GST rates, place-of-supply exceptions,
composition-specific tax rules, or any new GST arithmetic.

## Phase 18A-5 � GST Tax Calculation Foundation

Phase 18A-5 adds the centralized GST component calculator. It does not change any stored GST
total, the POS or purchase pricing engines, invoice behaviour, or report totals.

### Calculation context and calculator

`IGstTaxCalculator` / `GstTaxCalculator` (Kirana.Application.Taxation) is the single authority for
allocating a GST amount into CGST, SGST, and IGST. It accepts an explicit, already-resolved tax
context composed by `IGstTaxContextResolver` (classification from Phase 18A-4 plus jurisdiction
from Phase 18A-3) and never reads the database, current master data, or UI state. It owns no
jurisdiction or classification policy of its own.

The typed result `GstTaxCalculation` carries `IsResolved`, `TaxableValue`, `GstRate`, `Cgst`,
`Sgst`, `Igst`, `TotalGst`, `Jurisdiction`, and `UnresolvedReason`. `IsResolved` is the only way to
tell a genuine 0%/exempt line (resolved, all components zero) apart from a calculation that could
not be resolved (unresolved, no component amounts at all). A nullable decimal is never used for
this distinction. Every result satisfies `Cgst + Sgst + Igst == TotalGst`.

Two operations exist:

- `Calculate(context, taxableValue, gstRatePercent)` derives the GST amount from the taxable value
  and rate. Rates are validated by the existing `GstRatePolicy` slabs (0/5/12/18/28).
- `SplitStored(context, taxableValue, totalGst)` distributes an authoritative, already-stored GST
  amount without recomputing it. Its result reports `GstRate` as 0 because it applies no rate; the
  authoritative rate lives in the stored snapshots.

### Taxable value, rate application, and rounding

Taxable value remains whatever the existing engines produce: quantity x taxable unit value after
the existing item-percent discount, promotion discounts (capped), and bill-percent discount rules,
or the extracted net value for inclusive-priced lines (`taxable = gross / (1 + rate/100)`). The
calculator never re-derives discounts. GST then equals `taxable x rate / 100` under exclusive
semantics; for inclusive lines the same formula applied to the extracted taxable value yields the
same tax component.

Rounding reuses the application's single financial policy � 2 decimals, midpoint away from zero
(`GstCalculationService.RoundCurrency`). For intra-state splits, CGST is rounded once and SGST is
the exact remainder, so components always sum back to the stored total with no paise drift.
Inter-state puts the whole amount into IGST unchanged.

### Jurisdiction outcomes

- IntraState: seller snapshot state equals buyer snapshot state ? CGST + SGST halves.
- InterState: different valid snapshot states ? IGST carries everything.
- Unresolved: legacy rows without the Phase 18A-2 capture marker, missing store/customer/supplier
  state, or invalid state codes produce the typed unresolved result with the specific
  `GstJurisdictionUnresolvedReason`. The calculator never assumes intra-state, inter-state, zero,
  current Store state, current Customer state, or current Supplier state, and never mutates the
  transaction.

B2B/B2C classification is context only. Phase 18A-4 classification never changes GST arithmetic:
the same jurisdiction, taxable value, and rate always produce identical components regardless of
whether the historical party classifies as B2B, B2C, registered supplier, unregistered supplier,
or unresolved.

### Sales, purchases, returns, discounts

Sales keep using `IGstCalculationService` at POS time and purchases keep using
`IPurchaseGstCalculationService`; their persisted line snapshots (`GstRatePercentSnapshot`,
`TaxableAmount`, `GstAmount`) remain the authoritative stored results and are never rewritten. The
centralized calculator consumes those stored values for splitting and reporting. Returns continue
to prorate the originating transaction's stored line values; sales returns reuse the originating
sale's context and purchase returns the originating purchase's context through the existing
resolver overloads � no duplicate return snapshots were introduced.

Discount semantics are unchanged: the taxable value handed to the calculator already reflects the
existing supported discount rules, and no new discount behaviour was added.

### Reporting and UI

`SalesReportService.GetGstReportAsync` now resolves one explicit tax context per transaction and
delegates all component allocation to `IGstTaxCalculator`; its previous private inline split logic
was removed and produced byte-identical numbers. Stored GST amounts stay authoritative � the
report aggregates them and splits them, never recalculates them. The GST report additionally
exposes stored-GST totals by historical party classification (`SalesB2bGst`, `SalesB2cGst`,
`SalesUnresolvedIdentityGst`, and the purchase-side registered/unregistered/unresolved trio); each
trio sums exactly to that side's stored GST total. The reports page shows these totals as captions
on the existing GST cards; no other UI changed.

### Historical safety and migration

No migration is required: Phase 18A-5 adds no columns, tables, or data writes. Tests prove that
editing today's Store, Customer, Supplier, and Product master records cannot change a completed
transaction's jurisdiction, classification, stored rate, or component split; that calculation and
reporting leave monetary values, row counts, and audit counts untouched; and that legacy rows land
in explicit unresolved report columns instead of being guessed.

Still outside scope: ITC, reverse charge, CESS, e-invoicing, e-way bills, GST filing, HSN
classification, customer-specific tax rules, new GST rates, place-of-supply exceptions,
composition-specific arithmetic, and any filing/export format.

## Phase 18A-6 — GST Reporting Foundation

Phase 18A-6 extends the Phase 18A-5 GST report into a centralized historical-safe summary without
adding columns, migrations, or new GST arithmetic. It reuses the existing resolvers, classifier,
tax calculator, and stored transaction snapshots; nothing is recalculated and current master
records are never read for historical values.

### What the summary answers

`ISalesReportService.GetGstReportAsync` now additionally exposes, all derived strictly from stored
`SaleItem`/`PurchaseItem` snapshots and the Phase 18A-3/4 contexts:

- Taxable-value totals by jurisdiction (intra-state / inter-state / unresolved) for sales and
  purchases.
- Taxable-value totals by historical classification: B2B / B2C / unresolved identity for sales,
  and registered / unregistered / unresolved supplier for purchases.
- Distinct bill counts — overall sales bill count plus per-classification counts (a multi-rate
  bill counts once via distinct transaction id).
- Rate-wise taxable splits on each `GstRateBreakdown`: `B2bTaxableAmount`, `B2cTaxableAmount`,
  `UnresolvedIdentityTaxableAmount`, summing to the bucket taxable.
- Return reversal and net figures: `SalesReturnedTaxableValue`, `SalesReturnedGst`,
  `NetSalesTaxableValue`, `NetSalesGst`. Reversal scales each originating line''s stored
  taxable/GST by returned/original quantity, filtered to returns dated in the window.
- An optional `ReportFilter?` on the sales side reusing existing filter machinery; purchase
  reporting stays date-range only.

### Behaviour preserved

- Existing gross totals, rate slabs, and exported columns are unchanged and authoritative.
- Jurisdiction, classification, component split, and legacy policy stay delegated to the existing
  foundation; no duplicated logic.
- Export columns appended only; existing columns not reordered.
- Report remains strictly read-only (row-and-value fingerprints).

No migration is required - this phase adds no columns, tables, or writes. Coverage gaps found
during fault injection (historical registration-type stability plus a monetary-valued read-only
fingerprint) were closed in the affected tests.

## Phase 18A-6-Fix — filtered return reconciliation

Audit fix: GST return reversal previously filtered returns only by return date, so a filtered
report could subtract reversals belonging to sales excluded by the filter, and the GST sale-item
path ignored PriceLevel. Both are fixed. The invariant now enforced (and tested): a
SalesReturnItem affects a filtered GST report only when its originating SaleItem belongs to the
same FilterSaleItems population aggregated for taxable/GST/classification/jurisdiction/rate
buckets, combined with the existing return-date window. PriceLevel narrows GST sale items through
the bill exactly as it does the normal sales report.

## Phase 18A-7 — final integration audit

The final integration audit found no additional production calculation, classification,
jurisdiction, return, filtering, or persistence defect. A consolidated isolated-SQLite regression
now reconciles B2B/B2C, intra/inter/unresolved, multiple rates, distinct bills, partial and multiple
returns, price levels, filter round-trips, and purchase totals in one population. A second
fingerprint covers the GST report's complete read surface, including return items, payments,
credit payments, party masters, and audit rows, and verifies an unchanged EF change tracker.

### Current cost versus historical evidence

`Product.PurchasePrice` remains legitimate only for current/prospective operations, such as valuing
stock currently on hand and capturing `SaleItem.UnitCostSnapshot` when a new sale completes.
Historical profit, GST, invoice, and return paths use the stored sale/purchase item snapshots and
must not substitute today's product cost or GST rate. Repricing a product therefore cannot alter a
completed transaction or its GST report bucket.

### Known limitations

- The GST screen is an internal historical summary, not a statutory filing return. ITC, reverse
  charge, CESS, filing schemas, e-invoicing, e-way bills, HSN classification, place-of-supply
  exceptions, and composition-specific arithmetic remain outside the foundation.
- Purchase-side reporting remains date-range-only. The optional `ReportFilter` narrows the sales
  population only, as documented in Phase 18A-6.
- The reports UI currently applies its price-level selector to the sales summary, while the GST
  cards/export remain the full-period GST population. Programmatic filtered GST summaries are
  supported by `GetGstReportAsync`; changing the UI policy would be a separate product decision.
- Legacy invoice/detail screens may use current-master values as an explicitly non-historical
  presentation fallback. GST jurisdiction, classification, calculation, and reports never treat
  that fallback as historical evidence and keep legacy transactions unresolved.

## Phase 18B — HSN validation and product tax identity

Phase 18B was scoped down after inspection: the HSN *architecture* already existed and was already
historically safe, so this phase adds only the two things that were genuinely missing — a structural
validation rule and the regression coverage that pins the existing guarantees.

### What already existed

| Layer | Field |
| --- | --- |
| Product master | `Product.HsnCode` (nullable, max 20) |
| Sale line | `SaleItem.HsnCodeSnapshot` |
| Purchase line | `PurchaseItem.HsnCodeSnapshot` |
| Purchase order line | `PurchaseOrderItem.HsnCodeSnapshot` |

Capture already happened at completion/posting time inside the same `SaveChangesAsync` that persists
the transaction — `SaleService`, `PurchaseService` and `PurchaseOrderService` each copy
`product.HsnCode` onto the line they are building, so the snapshot cannot be written without its
transaction. `InvoiceDocumentBuilder` already read `item.HsnCodeSnapshot` rather than the product.

**Current `Product.HsnCode` is prospective master data. The HSN on a completed transaction line is
historical transaction evidence.** Editing a product changes what future transactions will capture
and nothing else.

### Validation policy

HSN is optional. When supplied it must be **4, 6 or 8 digits** — the GST tariff granularities.
5 and 7 digits, letters, punctuation and embedded spaces are refused. Surrounding whitespace is
tolerated and a blank value is treated as "not supplied".

`HsnCodeValidator` (in `Kirana.Domain/Taxation`, mirroring `GstinValidator`) returns a typed
`Missing` / `StructurallyInvalid` / `Valid` result and is pure: no database, no services, no UI, no
side effects.

> **HSN validation in Phase 18B is structural only. The application does not currently validate
> whether an HSN exists in an authoritative GST HSN master.**

HSN is never inferred or generated. It is not derived from the product name, GST rate, category,
brand or GSTIN, and a GST-rate-shaped value such as `18` is rejected as a malformed code rather than
quietly accepted.

### Where the rule is enforced

- `ProductService.CreateAsync` and `UpdateAsync`, before any mutation — a rejected edit leaves the
  stored HSN and the audit trail untouched.
- `ProductImportService` row validation. Import writes `Product.HsnCode` directly instead of going
  through `ProductService`, so without its own rule a CSV/XLSX file would have been a way around
  validation. A malformed row is flagged in the preview and skipped, exactly like other row errors.
- `ProductEditViewModel.SaveAsync`, using the existing inline `ErrorMessage` pattern, so the dialog
  reports the problem rather than surfacing a thrown exception. The service remains the authority.

### Missing and legacy values

A missing HSN stays legal. Products created before this rule remain editable, and a transaction line
whose product had no HSN keeps `HsnCodeSnapshot = NULL`. Nothing backfills: giving a product an HSN
today does not retro-fill any completed sale or purchase, and a NULL snapshot is never displayed as
though the current product value were historical truth.

### Returns inherit, they do not re-snapshot

`SalesReturnItem.SaleItemId` and `PurchaseReturnItem.PurchaseItemId` are non-nullable foreign keys
configured with `DeleteBehavior.Restrict`. The originating line can never be missing or deleted, so
a return resolves HSN by navigating to its origin. Return entities deliberately carry **no** HSN
column — a second copy would be free to drift from the line it describes.

### No migration

No schema change was required; `Product.HsnCode` and all three snapshot columns already existed.
`dotnet ef migrations has-pending-model-changes` reports no drift.

### Deferred deliberately

- **SAC and goods/service classification.** The current Kirana product domain represents physical
  inventory — `UnitOfMeasure` holds twelve physical units and there is no service-product model — so
  a `TaxClassificationType` discriminator and `SacCode` would model a capability the application
  cannot express. Deferred until a service-product concept genuinely exists.
- **HSN summary reporting.** GST reports carry no HSN dimension today; adding one is Phase 18C+.
- **Authoritative HSN master validation**, e-invoicing, e-way bills, ITC, reverse charge and CESS all
  remain out of scope.

## Phase 18C — Walk-in place of supply

### The gap

A walk-in counter sale records no customer (`Sale.CustomerId` is null), so Phase 18A-2 deliberately
captures no buyer identity — there is nothing truthful to capture. The Phase 18A-3 resolver compared
store state against *customer* state, so every walk-in produced `MissingCustomerState` and fell into
the unresolved bucket. For a kirana counter that is the majority of the sales book: the GST report
showed almost no CGST/SGST at all.

### The rule

For a sale that **has** a Phase 18A-2 capture marker and **no customer on record**, the historical
store state is the place-of-supply evidence, and the supply is intra-state:

| Sale | Customer | Historical store state | Jurisdiction |
| --- | --- | --- | --- |
| Legacy (no capture marker) | any | any | Unresolved — `LegacyTransaction` |
| Captured | identified | valid | compare store vs customer state (unchanged) |
| Captured | identified | missing/invalid | Unresolved (unchanged) |
| Captured | walk-in | valid | **IntraState** |
| Captured | walk-in | missing | Unresolved — `MissingStoreState` |
| Captured | walk-in | non-catalog | Unresolved — `InvalidStoreState` |

Both `SellerStateCode` and `BuyerStateCode` on the resolution report the store state: for a counter
sale the supplier location *is* the place of supply.

> This phase treats the store's historical state as the place-of-supply state for captured walk-in
> sales. This is a foundation rule for the current kirana counter-sale model; statutory
> place-of-supply exceptions remain out of scope.

### What did not change

The rule lives entirely inside `GstJurisdictionResolver.ResolveSale` and reuses the same comparison
helper with the store on both sides, so there is no second copy of the state-comparison logic. In
particular:

- **The calculator is untouched.** It receives `IntraState` and splits CGST/SGST exactly as before —
  ₹100 at 18% gives ₹9 CGST + ₹9 SGST + ₹0 IGST.
- **Classification is untouched.** A captured walk-in was already B2C (`ExplicitWalkInCustomer`)
  under Phase 18A-4; it now simply also carries a jurisdiction.
- **Purchases are untouched.** They still compare supplier state against store state; a purchase has
  no walk-in concept, and a missing supplier state stays `MissingSupplierState`.
- **Returns are untouched.** A sales return still resolves through its originating sale, so a
  walk-in return inherits IntraState from that sale. No jurisdiction field was added to
  `SalesReturn` or `SalesReturnItem`.
- **No schema change.** `dotnet ef migrations has-pending-model-changes` stays clean.

### Evidence, not assumption

The rule fires only on historical evidence. It reads `StoreStateCodeSnapshot`, never current
`Store.StateCode`, so editing the store's state, GSTIN, registration type, legal name or address
later leaves completed sales and their returns exactly where they were. A captured walk-in whose
store state is missing or outside the Phase 18A-1 catalogue stays unresolved rather than being
guessed, and a legacy walk-in stays `LegacyTransaction` even when the store state would satisfy the
rule. Resolution writes nothing and no customer identity is invented.

### Legacy

Legacy transactions are unchanged and are not backfilled. In a database where every sale predates
Phase 18A-2, the GST report continues to report those sales as unresolved; only newly captured
walk-ins resolve.

### Out of scope

Statutory place-of-supply exceptions (services, transport, immovable property, online supplies,
bill-to/ship-to), SAC and service products, HSN reporting, GSTR-1, e-invoicing, e-way bills, ITC,
reverse charge and CESS all remain deferred. This phase does not claim statutory place-of-supply
compliance.
