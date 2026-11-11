# Held-out run: plan, written before any held-out ticket exists

Committed 2026-11-11, before the tickets are generated and before any run. Accepted by Marcin the
same day as part of brief v1 for part 3 (publishing-platform `agent-pattern-ancestors/03-routing/BRIEF.md`,
"Experiment plan").

## Question

The rewritten team descriptions (`ROUTING_POLICY=disjoint`, frozen at commit `69e3961`) cut Haiku's
boundary misses from 36 to 9 of 240 answers on the 12 tickets they were written against. Do they also
help on boundary tickets they were not written against?

## Design

- **Tickets.** 12 new boundary tickets, written once by a fresh agent (Claude Opus) that sees only the
  original policy (team descriptions and the tie-break rule, below), never the old tickets, the old
  results or the rewrite. Two per pair: Billing/Technical, Technical/Account, Billing/Account,
  Account/Other, Billing/Other; plus two multi-intent tickets. No regeneration: the first set is the set.
- **Labels.** A second fresh agent (Claude Sonnet), blind to the writer's intended pair, labels each
  ticket twice: under the original policy and under the rewritten descriptions. A ticket whose two labels
  differ is reported apart and kept out of the comparison.
- **Conditions.** Original vs rewritten descriptions, both shapes (model names the route; model writes
  the field), three teams only. Router: Claude Haiku through the Claude Code CLI (`--claude-cli`), 5 runs
  per ticket and condition: 12 x 2 x 2 x 5 = 240 calls. Calls in one random order across all conditions,
  seed 20261111. The resolved model id is read from the CLI's JSON output on every call; the CLI version
  is recorded.
- **Deterministic baseline.** `KeywordRouter` (committed with this plan, before the tickets): the team of
  the earliest policy keyword in the ticket, Other when none matches. Run once on the 12 held-out and the
  23 old tickets. Its keywords were written from the policy's words by an author who had seen the old
  tickets (and before the held-out tickets existed), so its score on the old tickets (10 of 12 boundary
  tickets right when the plan was committed) is contaminated and is not reported as a comparison. Only
  its held-out score counts.

## Metric

Per comparable ticket and arm (original, rewritten): right answers out of 10 (two shapes x 5 runs),
whether it missed at all, whether its answers varied between identical runs within a shape.

## Decision rule

- **Informative only if** the original descriptions miss on at least 3 comparable tickets. Otherwise the
  run is reported as uninformative.
- **Prediction (Marcin's):** the rewrite has fewer comparable tickets with a miss, and fewer that vary,
  than the original descriptions, while its total misses fall by less than 75% (the drop on the tuned
  tickets was 36 to 9, 75%).
- **Refuted by:** no fewer tickets with a miss; or a drop of 75% or more.
- **What the article says.** Confirmed: the rewrite also helps on new tickets, by less than on the tuned
  ones. Refuted with no drop: the rewrite fitted the old tickets and does not generalize. Refuted with a
  large drop: it generalizes at least as well as measured. Uninformative: say so; the earlier result stays
  an observation.
- Every run is reported, failures included.

## The original policy (all the ticket writer sees)

Which support team should handle this ticket?

- Billing: invoices, charges, payment methods, plans and prices, refunds and credits
- Technical: errors, crashes, bugs, performance, integrations
- Account: profile, login, users and their access, workspace settings, deleting or restoring an account
- Other: anything no team above owns

If a ticket asks for more than one thing, pick the team that owns the first thing it asks for.
