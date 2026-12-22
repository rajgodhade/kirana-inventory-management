# Phase 19A Implementation Readiness Checklist

**Ready for technical approval review.** Implementation has no authorization. See the [policy](Phase19ABusinessPolicy.md), [register](Phase19ADecisionRegister.md) and [technical design](Phase19ATechnicalDesign.md).

## Gates and dependencies

- [x] D1–D10 are documented and mapped to planned checks.
- [ ] Review T12 Q1–Q4, record decisions or explicit scope limits and approve the schema, recovery mappings, audit protocol and capabilities. Obtain separate implementation authorization.
- [ ] 19A-1 foundation. Verify exact adapters and valuation, keys, constraints, append-only protections and migration rehearsal with behavior disabled.
- [ ] 19A-2 executor. Prove atomicity, replay, busy handling, versions and rejection evidence before enabling writers.
- [ ] 19A-3 sales and repayments. Verify principal, exact allocation and frozen receipt evidence.
- [ ] 19A-4 returns. Verify cumulative valuation, stock, tax, multi-leg reservations, confirmations and recovery.
- [ ] 19A-5 allocations and corrections. Verify lot dependencies, unrelated allocations and linked exchanges.
- [ ] 19A-6 readers. Convert every financial reader, inactive servicing and register views before cutover. Track print checkbox and clipped action columns independently.
- [ ] 19A-7 activation. Rehearse on isolated consistent backups, verify FK/index/trigger preservation and restore, exclude old writers, reconcile each balance and obtain supervisor approvals. Never roll back by dropping posted history.

## Acceptance matrix

All cases are planned. Use domain tests, application commands, independent file-backed SQLite connections and WinUI integration as applicable in Kirana.Tests and Kirana.App.Tests. Values are paise. Each success includes T10 evidence. Denial means rejection diagnostics with no success posting. Every financial rejection preserves prior state.

| ID | Scenario | Expected financial state | Expected audit |
|---|---|---|---|
| A1 | 10000 in thirds, midpoint 1/2 | 3333 + 3334 + 3333, midpoint 1 | Cumulative caps, basis and approvals |
| A2 | Equal lines 3333 each, payable 10000. Also half of 5001 and 4999 together | Lowest ID gets 3334, others 3333. Combined halves 5000 | Budget rank and grouped quantities |
| A3 | 333/1250 of 10000. Prior valid thirds total 6666 at final | 2664 and final 3334 respectively | Scaled inputs, prior consumption and cap |
| A4 | Excess quantity, approval one over cap, fractional paise, negative input or overflow | Reject, no stock or money change. Review calculation path for no float/double | Denial and keyed reconciliation error on excess entitlement |
| G1 | Original CGST/SGST 1 each, halves. Separate IGST 3 in thirds | First half 1 each, second 0 each. IGST 1 each time | Independent component deltas and snapshots |
| G2 | Missing tax evidence or changed discounts. Follow-up 6000 after 4000 of 10000 | Unknown stays unknown, original net preserved. Follow-up no stock/GST repeat | Evidence status and linked approval |
| F1 | Unpaid 49500 returned in full | Origin debt zero, wallet and payout zero | Relief 49500 and original credit ID |
| F2 | Sale 40000, cash 20000, credit 20000, repayment allocation 500, return 20000 twice | Relief 19500 then zero. Obligations 500 then 20000 | Two settlements with source reservations |
| F3 | Debt 74800 after repayment, then F1 relief | All screens show 25300. Reprint preserves original 74800 after repayment | One account version and frozen receipt, no new posting on read |
| F4 | Fully repaid 49500, return 1800 to wallet | Debt zero, wallet 1800, capacity consumed 1800 | Issue lot, allocation and consumption |
| F5 | Other invoice target 500 after origin cleared | Only approved identified target reduced by 500, otherwise unchanged | Permission, invoice, reason and approval or denial |
| W1 | Apply 700 of 1000 to same ID debt 900 | Wallet 300, debt 200 | Lot debit and linked relief |
| W2 | Different ID, even with matching name | Reject, both unchanged | Ownership denial |
| P1 | 50000 split cash 30000 and UPI 20000. Confirm cash | 30000 consumed, 20000 reserved and pending | One cash confirmation, register and consumption links |
| P2 | Confirm 10000 against 20000 leg | Reject, 20000 held | Partial-leg denial |
| P3 | Definitive failure and authorized retry | Same reservation, one consumption on success | Failure proof, new attempt, confirmation |
| P4 | Unknown outcome, cashier retry, supervisor investigation | Freeze reserve. Proof paid consumes once, unpaid retains reserve in Failed, inconclusive stays unknown | Retry denial, supervisor and evidence for each branch |
| P5 | Second confirmation with same or different key | One payout only | Replay original or conflict, one confirmation |
| R1 | Paid 500, claim 500, then actual matched recovery 500 | Open 500 until receipt. Paid stays 500, received 500, open zero, at most 500 restored once | Claim, distinct receipt and matched release |
| R2 | Formal closure without receipt | No recovery cash or renewed capacity | Resolution evidence only |
| C1 | Replace unused issue 1000 | Compensate lot and reallocate backing once. Entitlement unchanged | Original, compensation, replacement and approval |
| C2 | Used 700 or all of 1000 | Simple reversal blocked, no automatic unwinding | Dependency denial, reviewed entries if resolved |
| C3 | Later repayment, return or follow-up depends on target | Reject unsafe reversal. Preserve paid legs and tax | Linked dependency findings and review |
| I1 | Deactivate with debt 500, collect 200 | Inactive, debt 300, new sales and credit rejected | Status, authorized receipt and denials |
| I2 | Deactivate and reactivate with wallet 800 | Wallet unchanged throughout | Both lifecycle events |
| I3 | Inactive with pending payout and recovery | Authorized existing work proceeds, unauthorized unchanged | Inactive permission and leg/receipt evidence or denial |
| L1 | Verified zero and supported positive balance | Activate individually once, preserve originals | Verifier, supervisor, evidence and opening IDs |
| L2 | Negative cache, missing allocation, unknown funding or insufficient proof | Affected values unresolved, no reset or automatic wallet | Assessment with discrepancy evidence |
| L3 | Duplicate activation with new key, old refund already reported | No duplicate opening or drawer refund | Denial and distinct legacy recognition only |
| E1 | Return 100000 with debt 30000, replacement 80000 | Residual 70000 subject to funding. Replacement separately paid | Two linked operations and invoice |
| E2 | Replacement fails | Return remains, no replacement postings | Return success and sale failure diagnostics |
| X1 | Same key replay, changed payload, lost response | One result, conflict on mismatch | One committed operation and success audit |
| X2 | Inject sequence, batch, save or audit failure | Roll back all local effects including counters | No committed success audit, separate failure diagnostic |
| X3 | Concurrent final unit, repayment vs return, wallet race or busy retry | Serialized valid outcomes, no overuse | Winning versions and stale rejection or replay |
| X4 | Applied 7500 of 10000 tender, change 2500. Reserve 4000, consume another 3000 | Available 500, reject further 501 across destinations | Source-specific events and excess denial |
