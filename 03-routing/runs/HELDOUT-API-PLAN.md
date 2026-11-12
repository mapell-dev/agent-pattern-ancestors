# Held-out tickets through the plain API: plan and prediction (committed before the first call)

## Question

The rewritten descriptions were tested on the 12 held-out tickets only through the Claude Code CLI
(`HELDOUT-PLAN.md`; result in `heldout/SCORE.txt`: tickets with a miss 8 → 4 of 11, total misses 54 → 14). On the
tuned boundary tickets, the plain API already missed less with the original descriptions (221 of 240, against 204
through the CLI; `isolation/RESULT.md`). Does the rewrite's gain on new tickets carry over to the plain API, where the
CLI's per-call context and the adapter's default system line are gone?

## Design

Identical to the held-out run except for the path:

- **Tickets and labels:** `heldout/tickets.json` and `heldout/labels.json`, unchanged; h07 stays out of the
  comparison (its labels differ between policies).
- **Conditions:** original vs rewritten descriptions, both shapes, three teams only, 5 runs per ticket and
  condition: 12 × 2 × 2 × 5 = 240 calls, in the same seeded random order (seed 20261111), so both description sets
  are interleaved as before.
- **Path:** plain Anthropic API via the C# SDK 13.4.0 (`AnthropicClient().AsIChatClient`, the client the isolation
  and rewrite-API runs used), `claude-haiku-5-5` pinned; the model id the response returns is recorded on every
  call. Runner: `--heldout 5 ... --api` (added with this plan; without a key it refuses and writes nothing).
- **Run:** by Marcin with `heldout-api/run.sh` from a shell where he set `ANTHROPIC_API_KEY`. Output
  `heldout-api/calls.jsonl`, one line per call, written as it happens; a stopped run resumes.
- **Scoring:** `python3 heldout/score_heldout.py heldout heldout-api/calls.jsonl` (the same scorer, pointed at the
  new calls). Its printed verdict line belongs to `HELDOUT-PLAN.md`; this plan's verdict is scored by the rule below.

## Metric

Per comparable ticket and arm: right answers out of 10, whether it missed at all. Totals per arm: tickets with a
miss (of 11), total misses (of 110). Tickets that varied are reported but are not part of the prediction: on
byte-identical input almost nothing varied in the isolation run (1 of 12), so "fewer that vary" could fail on 0 vs 0.

## Decision rule

- **Informative only if** the original descriptions miss on at least 3 comparable tickets through the API.
  Otherwise the run is reported as uninformative.
- **Prediction (Marcin's, 2026-11-12: "Fewer misses, both counts (Recommended)"):** through the plain API, the
  rewrite has fewer comparable tickets with a miss and fewer total misses than the original descriptions.
- **Refuted by:** as many or more tickets with a miss, or as many or more total misses.
- **What the article says.** Confirmed: the rewrite's gain on new tickets holds through the plain API too; the
  Limits and Verdict lines that say it is untested are replaced by the result. Refuted: the gain on new tickets was
  measured through the CLI and did not carry over to the plain API; the lede and the description scope it to the
  CLI and say so. Uninformative: say so; the CLI result stands as the only held-out measurement.
- Every run is reported, failures included. An API error or a crash is reported, not retried silently; resuming a
  stopped run is not a retry of answered calls.
