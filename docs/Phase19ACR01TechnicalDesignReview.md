# VyaparOS Phase 19A · CR-01 technical design review

**Durable command admission, idempotency and crash recovery**
**Review disposition** · Design review complete. Implementation NOT AUTHORIZED.
**Status of every new mechanism, role, rule, alternative, scenario response and verification specification below** · **PROPOSED — NOT APPROVED**. The 28 existing decisions are unchanged.

## Executive summary

Recommend **Option D for direction approval only**. Make intent discoverable before execution, serialize dispatch across processes, and record an independent observation of a committed result before treating the work as settled for delivery. Only the Financial Command Executor can post or seal a terminal outcome. The external record can stop work and point to evidence. It cannot issue an invoice, assign a financial number, certify a rejection, release funds or create a missing outcome.

**The limit matters.** A crash after dispatch and before an independent observation can leave an admitted intent with no conclusive result. If the primary history is later lost, the journal cannot distinguish a lost commit from a rollback in every case. None of A–D guarantees automatic recovery after arbitrary data loss. D makes this uncertainty visible and blocks duplicates at the cost of availability. An operator may have to leave a command unresolved indefinitely. The accepted gap before rejection-audit commit remains.

**Decision needed.** The option comparison is ready for user review. Full CR-01 closure depends on choosing a trustworthy witness, intent scope, noncommit evidence standard, recovery authority and outage policy. No runtime property was verified.

## Evidence and scope

Working tree at `D:/New folder/app/kirana-inventory-management`, branch `dev`, HEAD `8e0ea68934b640d1b0298a4a42127361bffd2096`. At entry 27 untracked documentation files, no tracked differences. The working-tree documents are material inputs independent of HEAD.

| Controlling V3.2 input | Applied here |
|---|---|
| [Phase19AConsolidatedTechnicalArchitectureV3.2.md](Phase19AConsolidatedTechnicalArchitectureV3.2.md) | 511–587 · terminal key, admission, independent evidence and retry gate |
| [Phase19AConsolidatedDecisionRegisterV3.2.md](Phase19AConsolidatedDecisionRegisterV3.2.md) | 29, 32, 47, 50, 54, 63 · AD-02, AD-05, TQ2, TQ5, TQ9 and CR-01 |
| [Phase19AArchitectureAcceptanceCriteriaV3.2.md](Phase19AArchitectureAcceptanceCriteriaV3.2.md) | 252 onward and 334 onward · CR-01-01 through CR-01-12 and adjacent recovery cases |
| [Phase19AImplementationReadinessV3.2.md](Phase19AImplementationReadinessV3.2.md) | 59, 70 · durable admission and restart prerequisites |
| [Phase19AArchitectureTraceabilityMatrixV3.2.md](Phase19AArchitectureTraceabilityMatrixV3.2.md) | 15–26 and exact coverage index · local outcomes versus external payout evidence |
| [Phase19AV3.2DocumentationAuditReport.md](Phase19AV3.2DocumentationAuditReport.md) | 42 onward · present owner gap and competing outcome analysis |

Historical evidence informs risks only. [Q1 SQLite review](Phase19AQ1SQLiteFinancialIntegrityReview.md) lines 62–99 and 130 covers lock, denial and uncertain commit behavior. [Provider evidence](Phase19AQ1Condition1ProviderEvidence.md) lines 3, 157–182 describes a pooled capability leak and isolated lifecycle experiments. [Factory audit](Phase19AQ1Condition1FactoryEnforcementAudit.md) line 214 records the previous enforcement gap. V3.2's one-context boundary controls over any earlier second-context proposal.

### Existing implementation · source-confirmed only

Each path is repository-relative. Lines identify static control flow. They cannot establish actual transaction results or the installed schema.

| Location | Observation and limit |
|---|---|
| [src/Kirana.App/ViewModels/PaymentViewModel.cs](../src/Kirana.App/ViewModels/PaymentViewModel.cs) 292, 355–383 and [src/Kirana.Application/Billing/CompleteSaleRequest.cs](../src/Kirana.Application/Billing/CompleteSaleRequest.cs) 5–37 | CompleteSaleAsync constructs an intent with lines, payments and nullable cashier. The UI catches errors and clears IsSaving. This UI state cannot identify a previous commit after restart. |
| [src/Kirana.App/ViewModels/CustomerLedgerViewModel.cs](../src/Kirana.App/ViewModels/CustomerLedgerViewModel.cs) 171–184 and [src/Kirana.Application/Customers/RecordCreditPaymentRequest.cs](../src/Kirana.Application/Customers/RecordCreditPaymentRequest.cs) 7–15 | RecordRepaymentAsync passes customer, amount, method and optional reference. Two valid collections can share those values. |
| [src/Kirana.App/ViewModels/SalesReturnViewModels.cs](../src/Kirana.App/ViewModels/SalesReturnViewModels.cs) 276–288 and [src/Kirana.Application/Returns/SalesReturnRequests.cs](../src/Kirana.Application/Returns/SalesReturnRequests.cs) 6–38 | ProcessReturnAsync receives sale, line, disposition and refund details. A sale ID can have many valid partial returns. None of these three request types supplies a durable command key. |
| [src/Kirana.Application/Billing/SaleService.cs](../src/Kirana.Application/Billing/SaleService.cs) 32, 228, 312–358, 374–396 | CompleteSaleAsync obtains an invoice number, stages stock, tender, customer balance and credit effects, saves, then calls the logger. An error after the save cannot by itself prove failure of the sale. |
| [src/Kirana.Application/Customers/CustomerCreditService.cs](../src/Kirana.Application/Customers/CustomerCreditService.cs) 21–51, 72–104 | RecordRepaymentAsync validates outstanding credit, allocates a receipt number, reduces debts and cache, saves the payment and calls audit. Validation exceptions at 27–47 are not keyed committed denials. |
| [src/Kirana.Application/Returns/SalesReturnService.cs](../src/Kirana.Application/Returns/SalesReturnService.cs) 138–150, 200, 249–270, 318–346 | ProcessReturnAsync numbers the return, stages inventory and directly reduces CreditBalance for store credit, saves then logs. Repeating this intent can affect both stock and money. |
| [src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs](../src/Kirana.Infrastructure/Persistence/EfSequenceGenerator.cs) 15–33 and [src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs](../src/Kirana.Infrastructure/Persistence/EfAuditLogger.cs) 6–29 | NextNumericAsync creates or advances SequenceCounter and saves. RecordAsync stages AuditLog and saves the tracker. Neither call establishes an exclusive, keyed terminal protocol. A counter gap is not a verdict. |
| [src/Kirana.Infrastructure/DependencyInjection.cs](../src/Kirana.Infrastructure/DependencyInjection.cs) 25–34 and [src/Kirana.Infrastructure/Persistence/KiranaDbContext.cs](../src/Kirana.Infrastructure/Persistence/KiranaDbContext.cs) 16–51 | General scoped context alias, Data Source connection string, sequence and audit services, business sets. No protected admission or terminal sets identified here. |
| [src/Kirana.Application/Inventories/InventoryAdjustmentService.cs](../src/Kirana.Application/Inventories/InventoryAdjustmentService.cs) 140, 245, 253 | Explicit begin, commit and rollback exist for inventory adjustment. No equivalent outer begin/commit/rollback or explicit application retry found in the three posting method ranges above. Multiple save calls are not evidence of one encompassing transaction. |
| [src/Kirana.App/App.xaml.cs](../src/Kirana.App/App.xaml.cs) 104–133, 189, 271–276 | Startup migrates, seeds and schedules backup. Idempotent setup comments refer to seed behavior. No unresolved-command scan found in this path. |
| [src/Kirana.Infrastructure/Backup/SqliteBackupService.cs](../src/Kirana.Infrastructure/Backup/SqliteBackupService.cs) 57–74, 275–290, 318–321 | Snapshot via BackupDatabase, checksum, creation metadata, app version, store name and asset count. No command frontier or independent ancestry proof in the manifest construction. |
| [src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs](../src/Kirana.Infrastructure/Backup/SqliteRestoreService.cs) 68–76, 94–114, 127–147, 200–222 | Safety copy, asset changes, database swap and later raw RestorePerformed audit. A post-swap error can reach a message claiming the old data stayed in place. Pool clearing alone cannot exclude another process. |

A production C# search for command/request IDs, idempotency, admission journals, reconciliation holds, unknown outcomes, explicit retry strategies and ambient transactions did not identify a durable financial admission or retry implementation in these flows. This is negative source evidence within the cited boundaries. It does not exclude internal provider waits, external integrations or manual resubmission.

## Alternatives and comparison · PROPOSED — NOT APPROVED

**A · Single transaction.** Insert a command row, business effects, sequence and success seal together, or a rejection alone. A unique outcome key serializes competing writers. Strong local atomicity and low maintenance. An aborted transaction erases the admission as well. A restore can erase both intent and outcome. No independent indication of an interrupted request survives.

**B · Separate admission in the same store.** A metadata-only transaction commits an immutable intent before the executor opens its separate posting attempt. Each unit owns its own resources. Never split the posting itself. A unique admission and conditional dispatch claim handle concurrency. Failure before durable admission prevents execution. Failure after it leaves an orphan to investigate. Claim recovery and outcome joining add complexity. Restoring that file can erase all three records together.

**C · Independent journal.** Serialize intake and dispatch outside the store, retain intent and observed results there, keep financial truth in the executor transaction. Better survival across file replacement. Journal outages block admission. A crash between stores leaves discrepancies. Journal integrity, coordinated locks and privacy become mandatory. Journal-only deduplication cannot protect a restored or bypassed primary writer.

**D · Hybrid.** Use C's durable external admission with a primary command binding and exclusive terminal constraint inside the posting transaction. Add independently retained lineage checkpoints, a restore fence and a reviewed hold workflow. Unlike B, no second preposting transaction in the primary file is required. Unlike C alone, enforce local uniqueness and require generation agreement independently of journal dispatch. No distributed atomic commit is presumed.

| Dimension | Option A | Option B | Option C | Option D |
|---|---|---|---|---|
| Precommit crash discovery | Lost on rollback | Local receipt survives normal crash | External admission survives | External admission plus dispatch boundary |
| Duplicate prevention | Local unique key | Admission and terminal keys | Shared journal claims, weak against bypass | Intent reservation, claim, local key and source checks |
| Lost acknowledgement | Read surviving seal | Join admission and seal | Correlate observation with seal | Verify graph, seal, lineage and witness |
| Restore lineage | Same file rolls back | Same loss as A | Independent clue, ancestry unspecified | Anchored ancestry with explicit gap handling |
| Multi-process safety | SQLite serializes local writes | Atomic local claim required | Shared serialized journal required | Shared coordinator plus SQLite writer and generation fence |
| Auditability | Committed results only | Local abandoned requests | External observations may lag | Separate immutable observations, terminal facts and decisions |
| Security | Same-file tampering risk | Same trust domain | New privileged metadata surface | Independent protection and least privilege, larger review scope |
| Operational complexity | Low | Moderate | High | Highest, dual recovery and outage handling |
| Failure recovery | Current-file replay only | Scan pending rows | Reconcile two timelines | Reconcile or quarantine, never infer from absence |
| Residual risk | Invisible interrupted work | Lost post-backup admissions | Split histories and stale leases | Lost unwitnessed tail, false positives and unavailability |

**Recommendation.** D has the strongest defense against a replacement request after a rewind because the copy being restored cannot erase its own independent worklist. This benefit requires genuinely independent storage and an enforced exclusive writer boundary. If either is infeasible, do not claim restore-safe deduplication with A or B. Reassess deployment and keep the gate closed.


## Identity and duplicate prevention · PROPOSED — NOT APPROVED

| Data | Rule |
|---|---|
| Logical key | Unique (StoreId, CommandId). Use an opaque random UUID generated once for a durable original intent, before first dispatch. Never include outcome, kind, generation, timestamp or attempt number in terminal uniqueness. |
| Original request | Bind trusted origin, stable draft or receipt-intent ID, source document and line IDs, external reference where meaningful and any superseded command. Reserve (StoreId, OriginalIntentId) across clients. A sale ID alone is not unique intent. |
| Content | Command type and schema version, canonicalization version, policy version, authenticated actor and approval references, intended business timestamp if material, customer or explicit walk-in, expected versions, ordered lines, scaled quantities, discounts, tender, allocations, currency, reason and references as applicable. |
| Canonical form | Versioned typed UTF-8 representation with fixed field ordering and escaping, integer paise, exact scaled quantities, invariant integers, explicit null versus absent and defined string handling per field. Preserve significant line and tender order. Reject duplicate fields, unknown versions and ambiguous values. Do not silently sort allocations or coerce missing values. |
| Comparison | Persist canonical bytes under access controls and SHA-256 over a versioned, length-delimited representation. Compare bytes as well as digest under the recorded version. A digest is neither authorization nor proof of uniqueness. Reject unsupported historical formats pending review. |
| Evidence metadata | Durable UTC admission time, original database generation and fence epoch, journal position, attempt ID, dispatch sequence and observed result reference. Keep mutable transport, retry time and current generation outside the canonical business comparison. Never hash or persist PINs, passwords, session credentials, tokens or secrets. |
| Actor | Bind original authenticated actor and immutable TQ4 attribution. Record investigator, approver and retrying principal separately. Recheck access on replay. A different principal cannot rewrite the original intent. |

Same key and identical bytes yield authorized result replay, pending status or hold, never another posting by lookup. Changed bytes conflict even across command types. Keep the original unchanged. Different keys sharing the same intent resolve to the original or hold. For independent intents with equal content, use source constraints and candidate matching only as signals. Two genuine identical cash sales must remain possible. A person fabricating a fresh draft cannot always be recognized from content. Where overlap cannot be bounded, fence the affected workflow or store until review. Never use time proximity as proof. Legacy documents without keys remain historical evidence only. Reconcile from original references and receipts without manufacturing a prior key or automatically replaying them.

## Execution protocol · PROPOSED — NOT APPROVED

1. **Admission.** Authenticate and authorize. A single shared coordinator serializes atomic intent reservation and append of canonical identity, generation and admission sequence in an independently protected durable journal. Acknowledge admission only after durable confirmation. Resolve ambiguous appends by the same key and original intent. No execution if persistence is uncertain. A UI draft is not evidence of admission.
2. **Dispatch.** Verify store generation, maintenance fence and journal continuity. Atomically claim the admitted intent once, append attempt ID and monotonic fencing epoch before any executor may begin. Use a nontransferable live owner fence coordinated with restore. A lost heartbeat triggers investigation, never ownership transfer by timeout. Duplicate clients can only query status. The coordinator has no business-table write privileges.
3. **Primary attempt.** The Financial Command Executor opens a fresh private nonpooled connection, registers inactive protections, verifies security settings and creates one context and one explicit writer transaction. Acquire the write lock before decision reads. Check live dispatch ownership, anchored generation, canonical equality, existing terminal and source versions under lock. A stale claim or infrastructure fault aborts. Never grant a new writer while a prior owner might commit. If the external fence cannot be enforced across the commit interval, block rollout.
4. **Exactly one local result if committed.** Use a single append-only terminal namespace with a unique key across both kinds. Bind the canonical request and attempt. Success requires one linked operation, executor-owned sequence, postings, any joint inventory, reconciled projections and terminal success audit in that transaction. For a deterministic denial before mutation, persist only the keyed terminal rejection evidence with attempted and allowed values, reason, actor, inputs and versions. No counter, stock, successful operation or money movement. Separate unique constraints on two independent outcome tables are insufficient.
5. **Failure boundary.** Only the executor saves, including staged generated IDs. Audit and sequence helpers cannot flush. A fault after staging leads to full rollback and retirement, never a salvaged denial. Revoke before commit and again in cleanup. A failed precommit revoke prevents commit. A postcommit cleanup error cannot undo a verified result. An uncertain commit, rollback or process death means hold. Do not open a second financial context to record a rejection.
6. **Observation and delivery.** After commit, verify result by fresh authoritative read and append an independent observation referencing the seal, graph or denial evidence, generation and commit position. Record delivery separately. Require a durable observation before reporting a settled result to the UI. On observation failure show pending reconciliation even if the local commit is known. Never undo or repost it. A later authorized replay returns frozen result data. No receipt reprint or lookup initiates a payment.
7. **Restart.** Before enabling either affected writer, acquire the access fence, verify evidence continuity and compare admissions, dispatches, observations, holds, outstanding retry permits and local seals in both directions. Rebuild the worklist from immutable facts. An admitted item with provably no dispatch needs fresh eligibility checks, not automatic execution. Incomplete dispatched items stay held until reconciled. A terminal without required admission, wrong generation, payload divergence or broken seal is an incident. Block the entire store when scope cannot be proven.

External admission and observations are separate metadata operations. Neither can participate as an extra financial context or create an independent business commit. This ordering deliberately leaves a window between primary commit and observation. It preserves TQ2, TQ5 and TQ9 without promising cross-store atomicity.

## Minimum lifecycle · PROPOSED — NOT APPROVED

Keep three concepts separate. Admission and dispatch are durable coordination events. Succeeded and Rejected are immutable financial terminal facts. Uncertainty, reconciliation and delivery are overlays, not additional terminal outcomes. Received is transient. Executing means dispatch was granted, not that any effect occurred.

| From → to | Owner and required evidence |
|---|---|
| Received → Admitted | Coordinator, durable reservation with canonical identity and journal position. Before this there is no execution permission. |
| Admitted → Executing | Coordinator, exclusive dispatch event bound to attempt, verified generation and live fence. |
| Executing → Succeeded or Rejected | Executor only, corresponding committed primary seal and complete success graph or rejection-only evidence. |
| Executing → OutcomeUnknown | Recovery coordinator on ambiguous failure or open dispatch found at restart. Persist hold if possible. If unavailable, default closed and reconstruct from unresolved dispatch. |
| Any discrepancy → ReconciliationRequired | Recovery coordinator records incident and affected scope. Also applies over a known result when delivery, lineage or journal integrity is disputed. No terminal mutation. |
| OutcomeUnknown → ReconciliationRequired | Recovery scan links the case to available evidence. No elapsed-time transition to execution. |
| ReconciliationRequired → ReconciledCommitted | Verified existing success or rejection reference and reviewed evidence. Recovery merely recognizes the prior terminal. If absent from the active history, keep the restore fence until repaired. |
| ReconciliationRequired → ReconciledNotCommitted | Independent reviewer records affirmative noncommit evidence for every dispatch and no conflicting effects. This is not a business rejection. |
| ReconciledNotCommitted → RetryAuthorized → Executing | Approver grants a one-use permit under the retry gate. Coordinator atomically consumes it into a fresh dispatch. A crash after consumption is another unresolved dispatch. |
| Admitted without dispatch or ReconciledNotCommitted → Closed | Reviewed withdrawal with proof no attempt can execute. Retain tombstone. A corrected new intent links back and never replaces an unresolved command. |
| Verified terminal → delivery recorded or case closed | Delivery service or reviewer appends acknowledgement or closure only. Terminal remains replayable under authorization. |

Forbidden transitions include success to rejection, rejection to success, either terminal to retry, unknown to cancelled or superseded to evade investigation, and any automatic clearance by timeout, restart or missing rows. Contradictions override delivery and execution permissions even when an old observation looks conclusive.

## Lineage and restore · PROPOSED — NOT APPROVED

**Identity.** Anchor a stable logical StoreId outside the replaceable file. Give each active database generation an immutable generation ID, origin backup ID, parent snapshot generation and position, previously active generation, restore operation ID and monotonic activation epoch. A restore is a new branch from a historical snapshot, not an extension of the displaced tail. Preserve both relationships. Never scope the original terminal key by branch.

**Checkpoint.** Under an admission and writer barrier capture a consistent SQLite snapshot including committed WAL data. Bind a unique backup ID to database and asset digests, schema and migration manifest, store and generation, highest contiguous terminal position, admission frontier, journal sequence, unresolved key set and a checkpoint covering actual included identities and outcomes. Separate financial invoice counters from these positions. A maximum ID hides holes. Capture exceptions and in-flight admissions explicitly. Write the verified manifest and lineage evidence outside the restore target before qualifying the backup.

**Independent trust.** Retain append-only intent, dispatch, hold, decision and observation events with actor, UTC time, version and previous-event linkage. Protect continuity with independently retained authenticated checkpoints and restricted service identities. Check for truncation, forks, replay and missing tails. A checksum stored beside a file cannot prove freshness. The journal and its trust anchor must not be rewound by the same restore. Define access, retention, recovery of trust material and loss procedures before implementation. Windows ACLs alone cannot distinguish same-user executables.

**Replacement.** Acquire a cross-process maintenance fence. Stop admission, deny both executors and startup migration or seed, drain or terminate old writers under controlled operations, close handles and prove quiescence. Never rely on pool clearing, a stale lease or file renaming. Preserve a verified safety copy and external phase journal before changing assets or database. If any old handle can still write, do not swap. Require supported-client checks and independent storage access enforcement against old binaries. Reopen only through fresh generation-bound handles.

**Reconciliation after replacement.** Independently identify the active file, matching assets and external restore phase. Verify integrity, schema, triggers, FKs, ledger, seals and stock. Compare full admitted and observed sets from the backup point through the displaced generation and any successor. Record gaps by key. A later admission with no dispatch needs reviewed revalidation. A later dispatch without a result stays held. A later witnessed commit missing locally is a recovery incident, never permission to execute again. Recover the verified newer history or keep posting blocked pending a separately authorized recovery process. Do not turn a journal observation into an inserted sale. A post-swap audit error leaves the active generation to be established. Require external approval to reopen after every discrepancy is resolved or safely isolated.

## Reconciliation authority and retry gate · PROPOSED — NOT APPROVED

- **Intake operator** may report an incident and view authorized status. No self-clearance, new-key workaround or privileged retry.
- **Investigator** collects immutable admission, dispatch and canonical evidence, prior and current generation checkpoints, primary terminal and linked rows, actor and permission history, stock and sequence deltas, receipts, register and payout references, process exit and transaction evidence. Record missing and contradictory items.
- **Independent authorized supervisor** reviews the evidence and decision. **Operations custodian** separately attests generation, writer exclusion and recovery integrity. Neither may post, change sealed rows or invent receipts through reconciliation. A matching intact terminal can be replayed automatically after authorization on an uncontested lineage. Disputed cases require review.
- **Committed** requires a verified terminal on authoritative history, payload match and full reconciled graph or isolated rejection. A displaced historical seal may establish a prior commit while current recovery remains blocked. An observation without primary evidence prevents retry but cannot manufacture a terminal.
- **Not committed** requires affirmative evidence for every possible attempt, such as a trusted continuous dispatch record proving no grant was ever issued, or authenticated evidence of confirmed rollback before any possible commit with the original writer excluded and no competing dispatch. Verify the complete generation chain and absence of conflicting effects. A process exit, timeout, empty lookup, stale copy or supervisor opinion alone is insufficient.
- **Decision record** appends case ID, store, intent, command and attempts, prior state, evidence references, contradictions, findings, authority, timestamps, rationale and scope. Corrections append a linked review. Preserve all prior records. A hold cannot expire into approval.
- **Gate R** requires the prior owner to be incapable of committing, affirmative noncommit on all relevant histories, resolved storage and audit faults, no unresolved stock, financial or external effects, cleared duplicate holds, current permission and policy eligibility, exact original key and bytes, available retry budget and a one-use reviewed permit. Recheck under the writer lock. Use fresh resources. A changed request needs a separately reviewed new intent after closure. BP-04 independently forbids another external handoff during uncertainty, even when local rollback is known.


## Failure matrix · PROPOSED — NOT APPROVED

R means every condition in Gate R above. Review means investigator plus independent supervisor. Ops means operations custodian. All rows assume a controlled system. A compromised fence escalates to a store-wide hold.

| # and failure | Durable fact and unknown | Block | Resolving evidence and authority | Retry |
|---|---|---|---|---|
| 1 · Crash before durable admission | Possibly only a draft. Caller cannot know whether append landed. | Dispatch and replacement ID | Coordinator verifies original intent against intact journal and proves no grant. Review if uncertain. | First admission under original identity only after proof. If already admitted use row 2. |
| 2 · Crash after admission before transaction | Intent survives. A grant might already exist. | Automatic execution | Coordinator checks complete grant history and fence. Review any open grant. | First dispatch after revalidation if provably never granted. Otherwise R. |
| 3 · Crash during posting | Grant survives. Staged saves do not prove commit. | Repost, counter repair and stock adjustment | Recovery checks authoritative seal, financial and stock graph and transaction evidence. Review gaps. | R only. |
| 4 · Crash immediately before commit | Last observed stage is precommit. Actual boundary may be unknown. | Assuming rollback | Review requires conclusive abort or valid terminal after writer exclusion. | R only on proven noncommit. |
| 5 · Database commit acknowledgement lost | Grant known. Commit call result ambiguous to caller. | Second execution | Recovery reads original lineage and validates seal plus graph. Review contradictions. | If committed never. Otherwise R only with independent proof. |
| 6 · Crash immediately after commit | Primary terminal exists if generation survives. Observation may be missing. | Redo or external handoff | Recovery verifies seal and appends missing observation once. Review displaced histories. | Never for committed work. |
| 7 · Success without UI response | Valid success, delivery unknown. | Posting again | Authorized service returns frozen result by identical intent and records delivery. | Response replay only. |
| 8 · Committed rejection without UI response | Durable rejection, delivery unknown. | Success or duplicate rejection for same key | Authorized service verifies denial-only evidence and returns original reason. | No retry of that intent. Corrected work needs new linked intent. |
| 9 · Crash before denial commit | Admission and possibly dispatch, no guaranteed denial evidence. | Claiming durable rejection or assuming no processing | Review audit storage, original writer and available rollback evidence. Preserve the accepted gap. | R only. Otherwise hold indefinitely. |
| 10 · Concurrent identical submissions | One durable reservation can win. Other caller may not know state. | Second grant and second terminal | Coordinator compares bytes, original reference and active fence. Executor enforces local uniqueness. | Join status or replay. R only for proven abort. |
| 11 · Same ID, changed payload | Stored bytes differ. Reason unknown. | Overwrite and changed execution | Coordinator rejects conflict. Review identity misuse without changing original result. | Never retry changed bytes under same key. |
| 12 · Retry after restart | Persisted events survive within verified retention. Process memory is gone. | Submission before worklist scan | Recovery checks admissions, outstanding permits, grants, seals and generations. Review unresolved items. | Replay verified terminal, first dispatch if never granted, else R. |
| 13 · Restore older backup | Snapshot prefix known. Later work may be absent. | Reusing keys or treating older absence as proof | Ops compares displaced tail, external checkpoints and restored graph. Review affected intents. | No replay as new work. R only after lineage closure and proven noncommit. |
| 14 · Journal and primary disagree | Conflicting evidence. Neither alone establishes safe execution. | Both posting and settled-result claims in affected scope | Ops establishes provenance. Review verifies archived generation, seals, dispatch and external receipts. | No while contradictory. R after proof only. |
| 15 · Missing, corrupt or unavailable evidence | Recovery coverage unknown. | Dispatch, automatic clearance and unsafe reopening | Ops restores independently verified records and checks continuity. Review confirms scope. | No until complete proof. Permanent hold possible. |
| 16 · Restore with an old live connection | Old handle may write a different generation. | Swap if pending, otherwise both writers and reopening | Ops isolates handles, proves termination and examines both histories and assets. Review any competing effects. | Only after safe activation and R. |
| 17 · Prolonged unresolved command | Hold persists. Age adds no outcome evidence. | Expiry, deletion and resubmission | Supervisor escalates investigation and records periodic review. Ops preserves evidence. | Never by age. R only. |
| 18 · Operator tries new ID | Original unresolved. Similar request may be genuine or evasive. | Conflicting source use and replacement dispatch | Coordinator links original intent. Review source documents, user context and legitimate distinct purpose. | Original only under R. Distinct verified business may proceed separately if isolated. |

## Proposed acceptance specifications · PROPOSED — NOT APPROVED

No test executed. All rows are **NOT VERIFIED**. Retain the 226 V3.2 criteria unchanged, especially CR-01-01 through CR-01-12, CR-06-10 through CR-06-12, CASE-X1, CASE-P4, Q1-04 through Q1-09 and TQ5-01 through TQ5-08. These review-local identifiers supplement them without renumbering.

| ID | Fault or comparison | Required evidence and result |
|---|---|---|
| DCR-01 | Lose admission acknowledgement before and after append | Original-intent lookup yields zero or one durable admission, never two grants. No early primary writes. |
| DCR-02 | Race two processes and a changed-payload caller | One matching reservation, changed request denied, no second terminal. Retain both traces. |
| DCR-03 | Kill at each save, denial branch, before and after commit and before delivery | Reopen independently. Verify full graph and one seal, denial only or hold with no false claim. Compare sequence, ledger and movements. |
| DCR-04 | Disable observation storage after successful primary commit | Exactly one posting. UI shows pending. Repair observation from verified seal without re-execution. |
| DCR-05 | Crash after consuming a retry permit before execution | Permit cannot be reused. Dispatch remains visible and held pending proof. |
| DCR-06 | Restore equal high-water marks with a hole or divergent sibling generation | Per-key comparison rejects both despite equal maxima. Preserve conflicting manifests. |
| DCR-07 | Remove journal tail or rewind journal and local copy together | Independent anchor detects mismatch or missing assurance blocks posting. No silent bootstrap. |
| DCR-08 | Pause old writer across lease expiry and restore attempt | No successor grant or swap until physical exclusion is proven. Retain process, handle and fence traces. |
| DCR-09 | Supply valid local rollback with unresolved external payout | No new payout. Record BP-04 hold until independent supervisor evidence. |
| DCR-10 | Attempt self-approval, supersession, elapsed-time release and a distinct equal-value sale | Deny first three and retain decisions. Permit separate sale only with established independent intent. |
| DCR-11 | Use legacy record, unsupported canonical version and conflicting historical receipt | Preserve unknown status, deny conversion to automatic replay and retain source evidence. |
| DCR-12 | Inspect canonical vectors, audit, crash diagnostics and journal exports | No credentials or secrets. Equal supported encodings compare equal. Material source or approval changes conflict. |

## Decision register and implementation gate

Existing AD-02, AD-05, TQ2, TQ5 and TQ9 retain their V3.2 design status alongside the other 23 decisions. No additional approval is inferred.

| ID | New decision requiring review | Outstanding closure condition | Status |
|---|---|---|---|
| DR-01 | Hybrid D and one authoritative primary terminal | Agree on availability loss and impossibility of guaranteed automatic resolution | PROPOSED — NOT APPROVED |
| DR-02 | Identity format, canonical bytes, intent reservation and duplicate scope | Specify draft continuity, references, legitimate repeat sales, version compatibility and legacy cutover | PROPOSED — NOT APPROVED |
| DR-03 | Independent durable journal and checkpoint anchor | Choose location, trust separation, outage behavior, retention, recovery and protection from simultaneous rewind | PROPOSED — NOT APPROVED |
| DR-04 | Dispatch, attempt exclusion and restore fence | Demonstrate a viable process boundary, stale-owner exclusion and old-client denial across commit | PROPOSED — NOT APPROVED |
| DR-05 | Evidence standard, authority and retry permit | Name permitted roles, separation of duties, accepted rollback proof, escalation and retry limits | PROPOSED — NOT APPROVED |
| DR-06 | Backup frontier, generations and recovery | Specify complete checkpoint membership, asset reconciliation, displaced history preservation and authorized reopening | PROPOSED — NOT APPROVED |
| DR-07 | Observation and UI delivery protocol | Define pending-state presentation, restricted operations during outage, result replay and receipt handling | PROPOSED — NOT APPROVED |

### Dependency order and runtime verification · PROPOSED — NOT APPROVED

**Before implementation.** Block until the seven decisions, threat model, durable ordering assumptions, failure handling and data ownership are reviewed, including CR-02 identity, CR-03 writer routing, CR-04 stock history, CR-05 guard feasibility and CR-06 restore coordination. Require an agreed evidence plan and separate explicit implementation authorization. A journal on the same replaceable volume without independent continuity assurance cannot satisfy the stated restore guarantee.

**Future sequence if separately authorized.**

1. Freeze canonical vectors, intent semantics, source constraints, terminal contract and role matrix. Establish a legacy baseline and recovery plan on copies.
2. Establish independent journal durability, recovery checkpointing, writer exclusion and operational fencing. Validate no-dispatch-before-admission and failure on unavailable evidence.
3. Introduce exclusive primary executor and transaction guards, one outcome namespace, stage-only helpers and protected joint inventory. Prove save ordering before migrating users of the existing services.
4. Integrate typed commands, pending-state UI, original-key replay, reconciliation decisions, permit consumption and audit-only denial. Prevent dual writers throughout cutover.
5. Integrate backup checkpoints, restore and startup validation, old-client exclusion and role-specific recovery tooling. Keep all production enablement gated.

**Future runtime qualification.** Use disposable file databases, a separately isolated witness, two processes, independent readers and controlled crash injection. Record build, actual loaded SQLite path, hash, version, settings, schema, generation, lock timeline, transaction and handle identity, journal events and sanitized before/after financial evidence. Exercise every matrix row on both sides of each durable boundary. Include storage-full, cancellation, delayed ownership, abrupt process loss, network or disk outage, corrupted evidence, stale backup and post-swap audit failure. Distinguish application termination from power-loss durability testing. Repeat Q1-06 and Q1-07 on the actual distribution. Require reviewed evidence of denial, recovery and absence of duplicate effects, not merely successful application responses. Current source inspection establishes none of these runtime guarantees.

**Disposition.** Submit D and DR-01 through DR-07 for user design review. CR-01 remains open for final approval until the mechanisms and proof standards are settled. This review grants no implementation or release authorization.
