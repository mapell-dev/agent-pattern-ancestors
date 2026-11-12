# Boundary tickets: how the labels were set

2026-11-08, before any model saw the boundary tickets.

1. A written routing policy was added to the prompt of both shapes (`Routers.Policy`): what each team owns, Refunds taking "refunds and credits" from Billing in the four-team version, and a tie-break: "if a ticket asks for more than one thing, pick the team that owns the first thing it asks for".
2. I wrote 12 boundary tickets and labeled them from that policy.
3. A fresh agent (Sonnet), shown only the policy and the ticket texts, labeled them blind.

**Agreement: 11 of 12.** The one disagreement, ticket 10 "The app crashed during checkout and charged me twice.": I had Billing (the charge is the problem to solve); the blind labeler had Technical ("crashes" is the first thing named). The policy's own rule is "first thing", so the label was changed to Technical before the run. My reading used a judgment the policy does not state.

**Soft labels** (the blind labeler marked them genuinely ambiguous or leaning; a different reader could disagree):

| # | Ticket | Label | Why soft |
|---|---|---|---|
| 1 | can't log in, error 403 | Account | "login" (Account) and "errors" (Technical) describe one problem |
| 2 | invoice PDF blank page | Technical | "invoices" (Billing) vs "bug" (Technical) |
| 5 | rate limit too low, can we upgrade | Billing | the ask is a plan change; the limit reads as performance |
| 7 | SSO stopped after workspace rename | Technical | "integrations" vs "workspace settings" |
| 3 | card declined, money left the account | Billing / Billing | leaning: an implied refund would make it Refunds in the four-team policy |
| 9 | data in the EU, before we pay | Other | leaning: the invoice is the reason, not the ask |

A model answer that differs from a soft label is a disagreement with the policy's reading, not necessarily an error. RESULTS.md reports them separately.
