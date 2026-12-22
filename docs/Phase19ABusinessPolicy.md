# Phase 19A Business Policy v1.1

This is the business baseline for VyaparOS customer credit, Udhaar, store credit and returns. Authority comes from the owner's ten-decision consolidation register and its accompanying financial requirements. The [decision register](Phase19ADecisionRegister.md) maps each rule to the [proposed design](Phase19ATechnicalDesign.md) and [acceptance checks](Phase19AImplementationReadiness.md). Technical proposals carry no business approval.

## Accounting boundaries

All examples use integer INR paise unless marked ₹. Preserve original sales, discounts, receipts, allocations, returns, historical valuations and audit history. Commands are idempotent and local financial changes atomic. Correct by appending evidence. Historical refunds never become new confirmations.

- Gross debt is the sum of open receivables after real repayment allocations and supported adjustments. It governs repayment and debt controls. Wallet is separate. Net position is informational only. Neither debt nor available wallet may become negative.
- For approved benefit F, first relieve O = min(F, open debt on the originating sale) across that sale's credits. F = O + U + W + X. U is explicitly approved other-invoice relief with permission, target invoice references and reason. W is store credit issued. X is external obligation, including unpaid legs. A payout preference cannot bypass O.
- Back residual allocations with eligible value once. External payouts require actual traceable money. Unpaid principal, cash change, debt cancellation and newly issued wallet create no external capacity. Eligible funding = available + reserved + consumed. Each allocation amount = reserved + consumed + released. Link confirmation to consumption.
- A follow-up approval may consume remaining invoice entitlement without repeating physical return, stock or tax movements. Keep goods value, benefit, payout and tax evidence distinct. Classify the economic event explicitly. A zero payout alone cannot prove forfeiture or exchange.

## D1 — Cumulative entitlement

Use R1 proportional budgets from the original payable and original net line totals. Assign whole paise by largest remainder with stable original sale-item ID ties. Use long paise and exact rational calculations, never float or double. Round cumulative entitlement half away from zero. Available increment equals new cumulative entitlement less previously approved consumption across the invoice. The final eligible return gets the exact remainder. Reject excess quantity or entitlement, record a reconciliation error for over-entitlement attempts and never clamp excess. Reject overflow.

₹100 in thirds gives ₹33.33, ₹33.34, ₹33.33. Half of one paise rounds to one. For two line budgets of 5001 and 4999, returning half of each gives 5000 after rounding the combined fraction once. For 10000 over 1250 scaled units, returning 333 gives 2664.

## D2 — GST components

For CGST, SGST and IGST independently, round each original snapshot component times cumulative returned fraction half away from zero using exact rational arithmetic and long paise. Subtract that component's prior approved reversal. Never exceed the original component. Preserve unknown evidence. Customer relief, wallet and external refunds cannot establish statutory credit-note eligibility. For two components of one paise each, half quantity reverses one of each and the final half reverses zero of each.

## D3 — Whole payout legs

Use manual confirmation. Multiple independent legs may settle an obligation. Confirm exactly one full leg per confirmation. For ₹500 split into ₹300 cash and ₹200 UPI, confirming cash leaves ₹200 pending. Reject partial leg confirmation.

## D4 — Failed and unknown outcomes

A definitive failure permits authorized retry. Unknown outcome requires supervisor verification and retained evidence. Keep the reservation throughout uncertainty and prohibit blind retries. Proof of receipt leads to confirmation. Proof of nonpayment leads to failed status and permits authorized retry. Prevent duplicate confirmations.

## D5 — Corrections

Preserve originals. Disable automatic dependency cascades and generic whole-operation reversal. Consumed credit or dependent entries require reviewed entry-level compensation with reason, actor, references, applicable approval and audit evidence. Account corrections must not replay physical or GST effects.

## D6 — Recovery

Keep the original confirmed payout immutable. Record the recovery receivable separately from actual recovery received. Require evidence and the original payout reference. An expected recovery creates no reusable funding. Show outstanding recovery until settled or formally resolved. Only actual money received can support renewed capacity.

## D7 — Wallet ownership

Use wallet only against invoices with exactly the same Customer ID. Never transfer wallet across customers. Any supported cross-customer debt allocation requires a separately authorized process and cannot use wallet transfer. This policy does not enable such a process.

## D8 — Inactive customers

Allow deactivation despite open debt, wallet, payout, recovery or other unresolved items. Preserve history and every balance. Block all new sales and new credit for that customer. Continue authorized existing debt collection and controlled existing payout and recovery work. Require action-specific authority for inactive accounts. Neither status change settles funds.

## D9 — Legacy activation

Individually verify every historical balance. Retain original amounts, provenance, supporting evidence, verifier and supervisor approver. Supervisor approval is mandatory before activation. Prevent duplicate opening activation. Insufficient evidence leaves the balance Unresolved and unknown. Never reset balances to a cache or interpret unknown as zero.

## D10 — Exchanges

Record a return and a new sale as separately identified, audited operations linked by an exchange reference. Apply D1–D7 to the return. The replacement requires its own invoice and payment settlement and remains subject to D8. Preserve a committed return if the sale fails. Use D5 for corrections.

For a ₹1,000 return with ₹300 origin debt, only ₹700 remains for eligible residual settlement. A replacement costing ₹800 requires its own funding. Even without debt, the ₹200 price difference alone establishes no wallet entitlement.
