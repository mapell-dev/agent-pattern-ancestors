# Rewrite through the plain API: plan and prediction (committed before the first call)

## Question

The rewritten descriptions were compared with the original ones only through the Claude Code CLI (both arms on
the same path). Through the plain API the original descriptions already scored 221 of 240 on the boundary tickets
(`isolation/RESULT.md`), against 204 through the CLI. Does the rewrite still add right answers on the plain API,
where the CLI's per-call context is gone?

## Design

Identical to the isolation run (`ISOLATION-PLAN.md`, `39aa591`) except for the descriptions, so the two runs
compare on one path: plain Anthropic API via the C# SDK 13.4.0, `claude-haiku-5-5` pinned by id, the 12 boundary
tickets from `Tickets.cs`, both shapes, both team sets, 5 runs per ticket and configuration, 240 calls, the
program's fixed order (the same order the 221 run used, kept for comparability, not randomized),
`ROUTING_POLICY=disjoint` (the rewritten descriptions, printed at the top of the output). Labels unchanged
(`LABELS.md`). Run by Marcin with `rewrite-api/run.sh` from a shell where he set `ANTHROPIC_API_KEY`. The original
descriptions are not rerun; the comparison arm is the 2026-11-11 isolation run, a day earlier.

## Metric

Right answers out of 240 (and per configuration out of 60); tickets with any miss; tickets that varied between
identical runs per configuration.

## Decision rule

- **Prediction (Marcin's, 2026-11-12: "Better than 221 (Proposed)"):** the rewrite gets more than 221 of 240 right.
- **Refuted by:** 221 or fewer.
- **What the article says.** Confirmed: the rewrite also adds right answers on the plain API, by the measured
  amount, compared across one day on one path. Refuted: the rewrite's gain was measured only through the CLI and
  did not carry over to the plain API; the lede and Verdict scope the rewrite claim to the CLI.
- Every run is reported, failures included. An API error or a crash is reported, not retried silently.
