# VyaparOS — Phase 19A
# Architecture Gap Resolution v1

**Document Type:** Technical Architecture Consolidation  
**Status:** Approved Design Decisions — Pending Technical Verification  
**Implementation Authorization:** NOT GRANTED  
**Related Document:** Phase19AConsolidatedTechnicalArchitectureV2.md

---

## 1. Purpose

This document resolves the major architecture gaps identified during the Phase 19A Technical Architecture v2 review.

The objectives are:

- Separate financial and inventory posting authority.
- Preserve atomic financial and stock operations.
- Enforce immutable stock movement history.
- Protect SQLite database integrity.
- Define operational database access boundaries.
- Establish verifiable acceptance criteria.

This document does not authorize implementation.

## 2. Approved Architecture Decisions

### Decision A — Dual Authority with Single Transaction

Financial and Inventory authorities must remain independent.

For operations involving both financial and inventory effects, the Financial Command Executor owns the transaction lifecycle and coordinates the two scoped authorities.

Rules:

- Financial authority controls financial ledger, settlement, payout, financial sequence and financial audit.
- Inventory authority controls stock movements, quantities, batches and stock projections.
- Neither authority may independently exercise the other's permissions.
- Joint operations use one SQLite connection and one transaction.
- No nested transaction or independent commit is permitted.
- Both financial and inventory effects commit or roll back together.

### Decision B — Independent Inventory Executor

Inventory-only operations must use a separate Inventory Executor.

Examples:

- Opening Stock
- Stock Adjustment
- Stock Count
- Inventory correction
- Purchase stock operations without a combined financial posting

The Inventory Executor owns:

- Private inventory connection.
- Inventory posting guard.
- Inventory transaction.
- Stock movement creation.
- Stock projection updates.
- Capability revocation and cleanup.

It must not possess Financial Posting Authority.

Stock-only operations must not depend on the Financial Command Executor.

### Decision C — Immutable Stock Movement

Every stock quantity change must be represented by an authorized Stock Movement Ledger entry.

Required movement categories:

- Opening Stock
- Purchase
- Sale
- Customer Return
- Damaged Return
- Inventory Adjustment
- Stock Count Variance
- Purchase Return

Mandatory rules:

1. Restrictive foreign keys must protect historical movements.
2. Product deletion must not destroy stock movement history.
3. User deletion must not erase historical actor identity.
4. Actor ID and actor identity snapshot must be retained.
5. Database triggers must reject unauthorized UPDATE and DELETE.
6. Corrections must use a reversal movement and a new correction movement.
7. Direct quantity overwrites must be prevented.
8. Stock projections must reconcile with movement history.

Deactivation is preferred over destructive deletion where historical relationships exist.

### Decision D — SQLite Security Threat Model

Approved controls:

1. Windows ACL protection for database and backup files.
2. Schema version and integrity verification during startup.
3. Financial operations disabled if unauthorized schema or trigger modifications are detected.
4. Backup and restore exclusively through the Operational Database Access Boundary.
5. Version compatibility and upgrade controls to prevent old executables from writing.
6. Database file access must be restricted and unauthorized write attempts prevented.

Important limitation:

Windows ACLs generally authorize users and groups, not a particular executable. ACLs alone cannot guarantee that another process running under the same Windows identity cannot access the database.

The implementation must therefore assess additional process isolation, application deployment and database integrity controls.

### Decision E — Operational Database Boundary

The following operations must use a separate operational access boundary:

- Startup initialization
- Database migrations
- Backup
- Restore
- Maintenance
- Diagnostics
- Controlled recovery

Operational connections must never receive Financial Posting Authority or Inventory Posting Authority.

Each operation must have task-specific permissions.

---

## 3. Target Architecture

```mermaid
flowchart TD
    UI[WinUI Application]
    UI --> FC[Typed Financial Commands]
    UI --> IC[Typed Inventory Commands]
    UI --> GC[General CRUD and Reads]

    FC --> FE[Financial Command Executor]
    IC --> IE[Inventory Executor]

    FE --> FA[Financial Authority]
    FE --> IA[Scoped Inventory Authority]

    IE --> IA2[Inventory Authority]

    FA --> FT[Financial Transaction]
    IA --> FT
    IA2 --> IT[Inventory Transaction]

    GC --> RD[Restricted General Database Access]
    O[Operational Access Boundary] --> OD[Maintenance and Recovery]

    FT --> DB[(SQLite)]
    IT --> DB
    RD --> DB
    OD --> DB
```

The diagram represents logical authority boundaries. For joint operations, financial and inventory effects must use the same physical SQLite connection and transaction.

## 4. Financial + Inventory Execution Flow

Example: Customer purchases a product.

1. Authorized caller submits a typed Sale Command.
2. Financial Command Executor creates a private connection.
3. A non-deferred SQLite transaction acquires the writer slot.
4. Authoritative inventory and financial data are read.
5. Inventory authority validates available stock.
6. Financial authority validates sale and payment.
7. Sale and stock movement records are prepared.
8. Financial sequence and success audit are generated.
9. Inventory projection and stock movement are reconciled.
10. Both authorities validate their respective invariants.
11. Posting capabilities are revoked.
12. One SQLite commit completes the operation.

If any mandatory operation fails, the transaction must roll back.

No partial sale or stock posting is allowed.

## 5. Inventory-Only Execution Flow

Example: Stock Adjustment.

1. Authorized inventory command is submitted.
2. Inventory Executor opens a private connection.
3. A non-deferred transaction acquires the writer slot.
4. Current product and batch stock are read.
5. Inventory permissions and adjustment reason are validated.
6. Immutable Stock Movement is created.
7. Stock projection is updated.
8. Movement and projection are reconciled.
9. Inventory capability is revoked.
10. Transaction commits.

No financial posting authority is created or required.

## 6. Stock Movement Integrity

Required logical fields include:

- Movement ID
- Product ID
- Batch ID, where applicable
- Movement Type
- Signed Quantity Delta
- Before Quantity
- After Quantity
- Origin Reference
- Actor ID
- Actor Identity Snapshot
- Reason
- Timestamp
- Command Key
- Reversal Reference
- Corrected Movement Reference

Required invariant:

Previous Quantity + Signed Movement Delta = New Quantity

The aggregate stock projection must reconcile with the authoritative movement history.

Batch-level movements must not be double-counted against product-level quantities.

## 7. SQLite Protection Requirements

### Connection Controls

- Financial connections must explicitly disable pooling.
- Inventory connections must use independently scoped capabilities.
- Every physical connection must register an inactive default-deny guard.
- Capability registration must fail closed.
- Capabilities must be revoked before commit and again during cleanup.
- Connection cleanup must be exception-safe.

### Database Triggers

Triggers must protect:

- Immutable financial facts.
- Immutable stock movements.
- Protected sequence records.
- Unauthorized direct writes.
- Unauthorized UPDATE and DELETE.
- UPSERT and REPLACE collision paths.
- Unauthorized projection changes.

Connection-local authorization must not be assumed to provide protection against a process that can replace the database file or alter the schema.

## 8. Operational Security

Startup must validate:

- Supported database schema version.
- Expected migration identifiers.
- Required triggers and indexes.
- Foreign key enforcement.
- Database integrity.
- Required schema manifest.

If required security objects are missing or altered:

- Financial posting must remain disabled.
- Inventory posting must remain disabled where integrity cannot be established.
- The application must report the integrity failure.
- Recovery must use a controlled operational workflow.

Backup and restore must validate:

- Consistent SQLite snapshot.
- WAL state.
- Integrity check.
- Foreign key check.
- Migration version.
- Ledger totals.
- Sequence high-water marks.
- Trigger and index parity.

Old executables must be prevented from writing after an incompatible database upgrade.

## 9. Required Architecture Tests

| ID | Acceptance requirement |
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

These are planned acceptance tests, not completed test results.

## 10. Remaining Technical Questions

The following require detailed design and evidence before implementation:

1. Exact coordination mechanism for two scoped authorities within one transaction.
2. How the Inventory Executor and Financial Executor share internal inventory-write infrastructure without exposing capabilities.
3. Exact SQLite trigger and callback design.
4. Actor snapshot retention and identity consistency.
5. Product and User deletion/deactivation policy.
6. Database schema manifest and trigger integrity verification.
7. Same-user process isolation strategy.
8. Old executable compatibility enforcement.
9. Restore lineage and financial replay verification.
10. Integration testing against the exact distributable Release binaries.

## 11. Implementation Readiness

Current status:

| Area | Status |
|---|---|
| Business policy | Approved |
| Financial/Inventory authority design | Approved |
| Independent Inventory Executor | Approved |
| Stock Movement immutability policy | Approved |
| SQLite security controls | Approved |
| Production factory enforcement | Blocked |
| Q1-06 integration verification | Outstanding |
| Q1-07 lifecycle verification | Outstanding |
| Release artifact compatibility | Unverified |
| Stock movement enforcement | Not implemented / unverified |

## 12. Final Verdict

**READY FOR FURTHER TECHNICAL REVIEW**

This document consolidates approved architecture decisions and defines additional verification requirements.

It does not prove that the architecture is implemented or enforced.

It does not authorize source-code modifications, schema changes, migrations, production database changes or Phase 19A-1.

Implementation requires separate explicit authorization from the user.