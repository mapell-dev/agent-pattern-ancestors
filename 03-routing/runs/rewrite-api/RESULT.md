# Rewrite through the plain API: result (scored against REWRITE-API-PLAN.md, commit 8565603)

Run by Marcin on 2026-11-12: plain Anthropic API via the C# SDK 13.4.0, `claude-haiku-5-5` pinned, rewritten
descriptions (`ROUTING_POLICY=disjoint`, printed at the top of the output), demo commit `d15b6cd`, 240 calls, exit 0,
empty stderr, 0 crashes. Raw output: `2026-11-12-api-haiku-x5-boundary-disjoint.txt`. Counts recomputed from the
raw answers.

| Configuration | Rewritten, plain API (2026-11-12) | Original, plain API (2026-11-11) | Rewritten, CLI (2026-11-10) |
|---|---|---|---|
| Shape 1, three teams | 60 of 60, 0 varied | 58, 1 varied | 55, 3 varied |
| Shape 1, with Refunds | 60 of 60, 0 varied | 53, 1 varied | 60, 0 varied |
| Shape 2, three teams | 60 of 60, 0 varied | 55, 0 varied | 57, 2 varied |
| Shape 2, with Refunds | 60 of 60, 0 varied | 55, 0 varied | 59, 1 varied |
| All | **240 of 240**, no ticket with a miss, no ticket varied | 221 of 240 | 231 of 240 |

## Verdict

**Prediction confirmed** (more than 221 of 240): the rewrite adds right answers on the plain API too, 221 to 240,
compared across one day on one path. On these 12 tickets every call took the same route, and the right one.

Scope: these are the tickets the rewrite was written against, so 240 of 240 measures the rewrite on its own tuned
set; the held-out tickets did not run through the plain API. Fixed call order, as in the isolation run.
