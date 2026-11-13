# Routing runs

Every run behind the article "Your LLM router is a pattern from 2003, minus one promise", failures included.

| Files | What |
|---|---|
| `2026-11-08-cli-attempt1-FAILED.*` | first attempt; crashed on the schema marker before any result |
| `2026-11-08-cli-haiku-x3.*` | run 1: 11 clear tickets, no written policy in the prompt, 132 calls (two clear refund tickets went to Billing once each) |
| `2026-11-08-cli-haiku-x3-boundary.*` | run 2: written policy, 23 tickets, 276 calls |
| `2026-11-10-*` | rewritten descriptions, same-day control, Sonnet: 5 runs per boundary ticket, 720 calls, plus the 44-call clear-ticket check |
| `HELDOUT-PLAN.md`, `heldout/` | held-out test: plan and prediction committed first, 12 new tickets, blind labels, 240 calls, score, keyword baseline |
| `ISOLATION-PLAN.md`, `isolation/` | the 12 boundary tickets through the plain API (C# SDK, `claude-haiku-5-5`), byte-identical input: plan and prediction committed first, 240 calls, result (221 of 240 right; 1 of 12 tickets varied, prediction refuted) |
| `REWRITE-API-PLAN.md`, `rewrite-api/` | the rewritten descriptions on the same 12 tickets through the plain API: plan and prediction committed first, 240 calls, result (240 of 240, prediction confirmed) |
| `HELDOUT-API-PLAN.md`, `heldout-api/` | the held-out tickets through the plain API, same order as the CLI run: plan and prediction committed first, 240 calls, score and result (tickets with a miss 7 to 2, misses 45 to 11, prediction confirmed) |
| `LABELS.md`, `RESULTS.md` | labels and their provenance; results recomputed by script from the raw answers |
| `transcripts/` | the blind labeler (2026-11-08), the held-out ticket writer, and the held-out blind labeler: prompt and full answer |

`*.commit` files name the demo commit each run used. Local home paths are redacted to `~`; nothing else in the raw files is changed. Links in `RESULTS.md` to files outside this repository point to the author's private working notes.
