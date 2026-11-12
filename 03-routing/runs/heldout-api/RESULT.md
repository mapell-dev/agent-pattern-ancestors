# Held-out tickets through the plain API: result (scored against HELDOUT-API-PLAN.md, commit cd70e86)

Run by Marcin on 2026-11-12, 17:40 to 17:46 UTC: plain Anthropic API via the C# SDK 13.4.0, `claude-haiku-5-5` pinned
and returned on all 240 calls, demo commit `cd70e86`, exit 0, empty stderr, 0 crashes. Same tickets, labels and
seeded order as the CLI run of 2026-11-11 (all 240 calls matched it by order; no duplicates). Score:
`SCORE.txt` (`python3 heldout/score_heldout.py heldout heldout-api/calls.jsonl`). Its last line ("REFUTED: drop of
75% or more") applies the CLI plan's rule (`HELDOUT-PLAN.md`), not this plan's; see Verdict.

| 11 comparable tickets | Original, API | Rewritten, API | Original, CLI (11-11) | Rewritten, CLI (11-11) |
|---|---|---|---|---|
| Right answers (of 110) | 65 | 99 | 56 | 96 |
| Total misses | 45 | 11 | 54 | 14 |
| Tickets with a miss | 7 | 2 | 8 | 4 |
| Tickets that varied | 6 | 1 | 5 | 3 |
| Misses that repeated the same wrong route on every run of that ticket and shape | 25 of 45 | 10 of 11 | 35 of 54 | 10 of 14 |

- **The four tickets on borders the rewrite covers** (h01, h03, h08, h10): 9 of 40 right with the original
  descriptions, 40 of 40 with the rewrite. **The other seven:** 14 misses → 11; 10 of the 11 are h06 ("her name is
  still the billing contact", Billing every time, labeled Account, soft), as through the CLI.
- **Variation on byte-identical input:** with the original descriptions 6 of the 11 new tickets varied between
  identical calls (h01 in shape 1; h04, h08, h10 in shape 2; h02 and h03 in both). On the 12 tuned boundary
  tickets the isolation run (`isolation/RESULT.md`) had 1 of 12. With the rewrite, 1 of 11 (h02).

## Verdict

**Informative** (the original descriptions missed on 7 comparable tickets, at least 3 required).
**Prediction confirmed:** through the plain API the rewrite has fewer comparable tickets with a miss (7 → 2) and fewer
total misses (45 → 11, down 76%). Per the plan, the Limits and Verdict lines that say the plain-API gain is untested
are replaced by this result.

Not tested here: Sonnet on new tickets; the four-team set on new tickets. The two held-out runs are a day apart.
