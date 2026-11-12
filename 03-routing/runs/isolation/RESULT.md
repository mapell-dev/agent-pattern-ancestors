# Isolation run: result (scored against ISOLATION-PLAN.md, commit 39aa591)

Run by Marcin on 2026-11-11: plain Anthropic API via the C# SDK 13.4.0, `claude-haiku-5-5` pinned, demo commit
`39aa591`, 240 calls, exit 0, empty stderr, 0 crashes. Raw output: `2026-11-11-api-haiku-x5-boundary-original.txt`.
Counts recomputed by hand from the raw answers.

| Configuration | Right (of 60) | Tickets that varied | CLI control 2026-11-10: right, varied |
|---|---|---|---|
| Shape 1, three teams | 58 | 1 | 45, 2 |
| Shape 1, with Refunds | 53 | 1 | 50, 2 |
| Shape 2, three teams | 55 | 0 | 52, 4 |
| Shape 2, with Refunds | 55 | 0 | 57, 2 |
| All | 221 of 240 | 1 distinct ticket | 204 of 240 |

- **Varied:** one ticket, "Downloading an invoice PDF gives me a blank page.", in shape 1 only: Technical, Technical,
  Technical, Billing, Billing (three teams) and Billing, Billing, Technical, Technical, Technical (with Refunds).
  Shape 2 sent it to Billing in all 10 runs.
- **Misses (19):** the PDF ticket 14 (4 inside the varied runs, 10 the same wrong route every time); the login 403
  ticket in shape 1 with Refunds, Technical in 5 of 5. 15 of the 19 misses repeated the same wrong route on every run.
- **SSO ticket:** right in 20 of 20 through the plain API; through the CLI on 2026-11-10 it missed 12 times
  (Technical to Account). The CLI's requests carry extra constant context (an agent identity line, account and
  environment context; captured on 2026-11-11, summary in the author's notes), so context the router's author never wrote changed
  this ticket's route.

## Verdict

**Prediction refuted** (decision rule: refuted by 0 or 1 tickets varying): with byte-identical inputs, 1 of 12
boundary tickets varied. Per the plan, the article says the earlier variation rests at least in part on the CLI's
per-call context, and narrows the claim to what the plain API shows: "same message, same route" still broke on one
ticket with byte-identical input, and most boundary misses repeated the same wrong route.

Not tested here: the rewritten descriptions and Sonnet through the plain API; the held-out run also went through
the CLI.
