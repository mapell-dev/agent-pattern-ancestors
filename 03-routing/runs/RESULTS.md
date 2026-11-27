# Routing experiment: results

## Run 2026-11-08, Claude Code CLI, haiku, 3 runs per ticket

Raw output: `2026-11-08-cli-haiku-x3.txt` (demo commit `b2c6c1b`, clean tree). An earlier attempt crashed on the schema's `$schema` marker before any result (`2026-11-08-cli-attempt1-FAILED.txt`); fixed in the adapter.

Setup: 11 tickets (`Tickets.cs`); each ticket routed by both shapes, first with three teams + Other, then with Refunds added; 3 runs each; 132 calls. **Caveat:** through `claude -p`, so each call carries Claude Code's own context (about 43,000 tokens measured on 2026-11-08; on 2026-11-11, CLI 2.1.321, the same flags carried about 900 input tokens per routing call, including a per-session path that differs on every call); close to, not the same as, a plain API call.

| | Three teams | With Refunds added |
|---|---|---|
| Shape 1 (model names the route) | 33 / 33 right | 31 / 33 right: two refund tickets went to Billing in one run of three each |
| Shape 2 (model writes the field) | 33 / 33 right | 33 / 33 right |
| Crashes (label outside the set, no label) | 0 | 0 |
| Tickets whose right team did not change but whose route did ("moved") | | **0** |

Per ticket (the two that varied, shape 1 with Refunds):
- "I cancelled last week, where is my money back?": Refunds, Billing, Refunds.
- "Your outage cost us a day, we want a refund for October.": Refunds, Refunds, Billing.

## What this does and does not support

- **Not supported: "adding a route moves inputs that used to route correctly."** None of the eight tickets whose right team stayed the same moved, in either shape. The demo candidate from the research note is not shown by this test set.
- **Not seen with a real model: the crashes.** In 66 shape-1 calls Haiku always answered with a name from the set. The out-of-set and no-label failures exist (the code and the tests show what happens), but this run gives no evidence that they are frequent.
- **Seen, small: inconsistency at the boundary.** Only the tickets that sit between two teams varied, only in shape 1, and only after the new team was added. With 3 runs this is two observations, not a rate. The cause is not isolated: shape 1 is free text, shape 2 goes through structured output (a tool call in the CLI), so the difference may come from the output path, not from routing.
- **Supported: the counter-thesis.** With a handful of clear routes and a capable model, shape 1 rarely misses.

### Limits (run 1)

One model (haiku), one harness (Claude Code CLI), 11 hand-written tickets, most of them clear by construction, 3 runs. The expected labels were written before the run and not changed after it.

## Run 2026-11-08, boundary tickets, Claude Code CLI, haiku, 3 runs per ticket

Raw output: `2026-11-08-cli-haiku-x3-boundary.txt` (demo commit `59f22aa`, clean tree, exit 0). 23 tickets (the 11 above plus 12 boundary tickets), 276 calls. **Not comparable one-to-one with run 1:** the prompt now carries the written team policy (`LABELS.md`), for both shapes.

**Correction to the raw file:** its `MOVED` markers and "moved" column are wrong as a measure. They flag any difference between the three runs before and after Refunds was added, but the boundary tickets vary between *identical* runs too, so most "moves" are run-to-run variation. Replaced in the demo at `12e0a11` by "pulled into Refunds" (answers sent to the new team on tickets whose right team did not change) and a "varies between identical runs" flag. The numbers below are recomputed from the raw answers by script.

| | Clear (11 tickets × 3) | Boundary (12 × 3) | of the boundary misses, on soft labels | Pulled into Refunds | Crashes |
|---|---|---|---|---|---|
| Shape 1, three teams | 33/33 | 30/36 | 5 of 6 | | 0 |
| Shape 1, with Refunds | 33/33 | 30/36 | 4 of 6 | 1 | 0 |
| Shape 2, three teams | 33/33 | 30/36 | 5 of 6 | | 0 |
| Shape 2, with Refunds | 33/33 | 32/36 | 4 of 4 | 0 | 0 |

Tickets whose answers varied between identical runs: 2 to 4 per configuration, all boundary tickets.

Where the 22 boundary misses fall:
- **18 on soft labels** (tickets the blind labeler also found ambiguous or leaning): the invoice PDF bug (Billing instead of Technical), the SSO break after a workspace rename (Account instead of Technical, **every run of shape 1 with three teams**), data residency (Billing or Account instead of Other).
- **4 on firm labels:** "the app crashed during checkout and charged me twice" in shape 1 (Billing twice, Refunds once; this is the ticket whose label I changed from Billing to Technical after the blind labeling, so the model sided with my first reading in 2 of 6 answers), and "remove my colleague's access and stop charging for her seat" once to Billing in shape 2.

## What the two runs support (and what they don't)

- **Clear tickets route perfectly.** 132 of 132 answers across both shapes and both configurations in run 2, 66/66 for three teams in run 1. Capable model plus clear routes: the counter-thesis holds.
- **Misroutes live at the boundary, and they are silent and not repeatable.** On boundary tickets 22 of 144 answers missed (15%; 11 to 17% per configuration), and the same ticket went to different teams on identical runs. Nothing raised an error. A Content-Based Router evaluating conditions gives the same message the same route every time; this router does not. **This is the broken assumption the pilot can show with its own data: deterministic rule evaluation.**
- **Most misses are where the policy itself is unclear.** 18 of 22 misses fell on tickets a blind labeler also called ambiguous. The SSO ticket went to Account every time in one configuration: "workspace settings" in Account's description pulled it. The route descriptions are the routing rules (POSA 4's "the router must know every channel" becomes "every description competes for every ticket"), and overlapping descriptions produce the wobble.
- **Adding a route barely moved anything.** One answer in 108 pulled into Refunds where it did not belong (shape 1). The "a new route moves old inputs" idea is not supported at this scale.
- **Shape 2 is not more accurate than shape 1.** Equal with three teams, 32 vs 30 of 36 with Refunds; too few runs to call a difference. Its closed set and default never fired: 0 crashes and 0 out-of-set answers in 276 calls (the CLI enforces the schema anyway). Its value in this data is not accuracy; it is that the failure modes it handles (out-of-set, no answer) cannot reach the handlers. The data does not show how often those happen.

## Limits (both runs)

One model (haiku) through one harness (Claude Code CLI, with its own context on every call); 23 hand-written tickets; 3 runs per configuration, so rates are rough and differences between shapes are not significant. Labels fixed before each run; one label changed after blind labeling and before the run (`LABELS.md`). A plain API run would remove the harness caveat.

## Runs 2026-11-10: rewritten descriptions (5b), same-day control, Sonnet

Asked for after an external review (`../REVIEW-2026-11-10-backend.md`, points 1, 4, 5). Demo commit `69e3961`, clean
tree, every run exit 0, 0 crashes. Claude Code CLI; the aliases resolved to `claude-haiku-5-5` and
`claude-sonnet-5-5` in a probe the same day. The 12 boundary tickets, **5 runs per ticket**, both shapes, both team
sets: 240 calls per arm. Labels unchanged from `LABELS.md`. Numbers recomputed by script from the raw answers
(the script reproduces the 2026-11-08 numbers exactly).

**The rewrite** (`ROUTING_POLICY=disjoint`, printed at the top of each run file): each team's description says where
its neighbour's share starts. Billing owns what an invoice says, Technical owns whether a page or download works,
integrations and SSO are Technical even after a workspace change, login errors are Account, legal and compliance
questions are Other. Every ticket keeps its label. Clear-ticket check under the rewrite (11 tickets × 1 run × 4
configurations): 44/44.

| Arm | Right (boundary, 4 configs × 60) | Tickets with a miss | Tickets that varied (per config) | Majority of 5 (per config) |
|---|---|---|---|---|
| Haiku, original descriptions (control) | 45, 50, 52, 57 = **204/240** | 5 of 12 | 2, 2, 4, 2 | 9, 10, 11, 12 of 12 |
| Haiku, rewritten descriptions | 55, 60, 57, 59 = **231/240** | 4 of 12 | 3, 0, 2, 1 | 12 of 12 in all four |
| Sonnet, original descriptions | 53, 54, 51, 52 = **210/240** | 3 of 12 | 1, 1, 1, 2 | 11, 11, 10, 11 of 12 |

Order of configurations: shape 1 three teams, shape 1 with Refunds, shape 2 three teams, shape 2 with Refunds.

Where the misses fall:
- **Haiku control (36 misses):** invoice PDF 15 (Technical → Billing), SSO 12 (Technical → Account), crash and charged
  twice 6, colleague's seat 2, login 403 1. The same tickets as 2026-11-08.
- **Haiku rewritten (9 misses):** crash and charged twice 4 (Technical → Billing), outage credit 3 (Billing →
  Technical), SSO 1, card declined 1 (Billing → Refunds). The two big misses (PDF 15 → 0, SSO 12 → 1) mostly vanish;
  the outage ticket, which no run missed before, now misses 3 times.
- **Sonnet original (30 misses):** login 403 **20 of 20** to Technical (shape 1 and 2, both team sets, every run),
  outage credit 9 (to Technical), cancelled charge 1. Not the tickets Haiku misses.

## What the 2026-11-10 runs support (and what they don't)

- **The overlap reading is supported on this test set.** With the borders written into the descriptions, misses
  fell from 36 to 9 of 240 and a majority of 5 got every boundary ticket right in every configuration. Caveat: I
  wrote the rewrite after seeing which tickets failed, and the test set is the same 12 tickets. This shows the
  descriptions caused these misses; it does not show the rewrite generalizes. A held-out set of new boundary
  tickets would.
- **A bigger model wobbles less but isn't more right.** Sonnet varied on 1 or 2 tickets per configuration (Haiku
  2 to 4) and its accuracy against the policy was about the same as Haiku's (210 vs 204 of 240). Its misses are
  consistent: the login 403 ticket went to Technical in all 20 answers. "Same message, same route" mostly held for
  Sonnet, and it still disagreed with the written policy where two descriptions overlap ("login" for Account,
  "errors" for Technical). Consistency isn't correctness. Note that Sonnet was also the blind labeler, and as a
  labeler it agreed with Account for this ticket while marking it soft.
- **Voting helps once the descriptions are fixed, not before.** Majority of 5 on the original descriptions:
  9 to 12 of 12 (Haiku), 10 to 11 (Sonnet). On the rewritten ones: 12 of 12 everywhere.
- **The multi-intent ticket stays hard.** "Crashed during checkout and charged me twice" misses under both
  descriptions; its label comes from the tie-break rule, and the model doesn't always apply it.
- **The 2026-11-08 run reproduces.** The same-day control misses on the same tickets as two days earlier.

## Limits (2026-11-10)

Same harness caveat (CLI context on every call). 12 boundary tickets written by me; the rewrite was written knowing
the failures. Sonnet was not run with the rewritten descriptions. Temperature can't be set on either model (see the
review triage).

## Run 2026-11-11: isolation, plain API (`isolation/`)

Pre-registered in `ISOLATION-PLAN.md` (`39aa591`). Plain API via the C# SDK, `claude-haiku-5-5` pinned, original descriptions, the 12 boundary tickets, 5 runs per configuration, 240 calls. Right: 58, 53, 55, 55 = **221/240**. Tickets that varied: 1, 1, 0, 0 (one distinct ticket, the invoice PDF, shape 1 only). 15 of 19 misses repeated the same wrong route. SSO 20/20 right (12 misses through the CLI the day before). **Prediction refuted**; see `isolation/RESULT.md`.

## Run 2026-11-12: rewritten descriptions, plain API (`rewrite-api/`)

Pre-registered in `REWRITE-API-PLAN.md` (`8565603`). Same design as the isolation run with `ROUTING_POLICY=disjoint`. Right: 60, 60, 60, 60 = **240/240**; no ticket missed, no ticket varied. **Prediction confirmed** (more than 221). On the rewrite's own tuned tickets; held-out tickets not run through the API. See `rewrite-api/RESULT.md`.

## Derived numbers in the article

Numbers the article states that no single run file holds, with their derivation from the files above. Added on release day, 2026-11-27.

- **About 2,000 routing calls, and 1,000 for the first shape.** Every run with the written policy: 276 (2026-11-08 boundary) + 44 (2026-11-10 clear, rewritten) + 720 (2026-11-10, three arms of 240) + 240 (`isolation/`) + 240 (`rewrite-api/`) + 240 (`heldout/`) + 240 (`heldout-api/`) = 2,000. Each run splits its calls evenly between the shapes, so shape 1 got 1,000, and none of its answers named a team outside the set. Run 1 (132 calls, no written policy) is not in either number.
- **65% (like for like).** The CLI held-out run used three teams only. On the 12 tuned tickets, CLI, three teams only (2026-11-10 Haiku): misses 15 + 8 = 23 with the original descriptions, 5 + 3 = 8 with the rewrite, a drop of 65%. On the new tickets (`heldout/SCORE.txt`): 54 to 14, 74%. Recomputed after the run; the plan's 75% threshold came from all four configurations (36 to 9).
- **The CLI held-out prediction held by a single answer.** The plan (`HELDOUT-PLAN.md`) needed a drop under 75%. 54 to 14 misses is 74.1%; 13 misses would have been 75.9%.
- **4 of 40 to 38 of 40 (CLI), 9 of 40 to 40 of 40 (plain API).** The four tickets on borders the rewrite names (h01, h03, h08, h10), ten answers each. CLI: 0 + 3 + 0 + 1 = 4, then 10 + 9 + 9 + 10 = 38 (`heldout/SCORE.txt`). Plain API: 1 + 4 + 2 + 2 = 9, then 40 (`heldout-api/SCORE.txt`).
- **The other seven: misses 18 to 12 (CLI).** h02, h04, h05, h06, h09, h11, h12. CLI original: 0 + 3 + 0 + 10 + 4 + 1 + 0 = 18; rewritten: 2 + 0 + 0 + 10 + 0 + 0 + 0 = 12. h02 is the one that got worse, 10 right to 8. Through the plain API: 14 to 11 (`heldout-api/RESULT.md`); four of the seven (h05, h09, h11, h12) were right on all ten calls with the original descriptions.
- **Keyword router: 5 of 11.** `heldout/keyword-baseline.txt` against the labels in `heldout/SCORE.txt`, h07 excluded: right on h04, h06, h09, h11, h12.
- **The original descriptions' majority answer: 6 of 11 on either path.** The most frequent of a ticket's ten answers (both shapes) with the original descriptions, against its label. Right on h02, h04, h05, h09, h11, h12 through the CLI, and on the same six through the plain API.
- **Seven varied tickets, all soft.** On byte-identical input (plain API, original descriptions): 1 of the 12 tuned tickets varied (the invoice PDF, `isolation/RESULT.md`) and 6 of the 11 new ones (h01, h02, h03, h04, h08, h10, `heldout-api/RESULT.md`). All seven carry soft labels (`LABELS.md`, `heldout/SCORE.txt`).
- **CLI variation on firm labels.** In the 2026-11-08 boundary run, "The app crashed during checkout and charged me twice." (ticket 10, firm) varied in shape 1 under both team sets, and "Please remove my colleague's access and stop charging us for her seat." (firm) varied in shape 2 with three teams.
