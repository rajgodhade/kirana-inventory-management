# Phase 19A Decision Register

The [policy v1.1](Phase19ABusinessPolicy.md) contains the owner-supplied decisions. Approval applies to business rules only. [Design v1.2](Phase19ATechnicalDesign.md) supersedes v1.1 proposals where they conflict. [Acceptance IDs](Phase19AImplementationReadiness.md) identify planned checks.

| ID | Decision | Status | Design | Checks | Remaining detail |
|---|---|---|---|---|---|
| D1 | Exact cumulative rational entitlement, half away from zero, final remainder and logged excess rejection | Approved | T3, T8 | A1–A4 | Q1 error durability |
| D2 | Independently round cumulative original CGST/SGST/IGST half away, preserving unknowns | Approved | T3 | G1–G2 | Q4 reporting |
| D3 | Confirm independent whole legs only | Approved | T5 | P1–P2 | Q2 short-payment handling |
| D4 | Retry definitive failures with authority, freeze unknowns pending evidenced supervisor verification | Approved | T5 | P3–P5 | Q2 channel proof |
| D5 | Preserve originals and review entry compensations without cascades | Approved | T6 | C1–C3 | Q3 role mapping |
| D6 | Separate recovery owed from actual receipt, no early funding reuse | Approved | T6 | R1–R2 | Q2 matching |
| D7 | Wallet restricted to same Customer ID, no transfers | Approved | T3, T7 | W1–W2 | Q3 tender workflow |
| D8 | Permit deactivation with balances, block new business and control existing servicing | Approved | T7, T10 | I1–I3 | Q3 permission mapping |
| D9 | Verify balances individually, preserve provenance and require supervisor approval once | Approved | T11 | L1–L3 | Q3 evidence |
| D10 | Exchange links two independent operations, preserving committed return on sale failure | Approved | T7 | E1–E2 | Q3 wallet usage path |

The accompanying architecture requirements apply throughout, including gross debt, originating-debt priority, authorized other invoices, funding conservation, immutable snapshots, atomicity and replay. See F1–F5 and X1–X4. No prior recommendation adds an approved exception.
