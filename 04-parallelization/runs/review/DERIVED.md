# Derived figures (after the run)

Written by `derived.py` from `calls.jsonl`, `plan.jsonl` and the set's manifest, with
`score.py`'s per-call rules (located scoring). Not part of the frozen plan.

## Cost at list prices

| model | calls | input tokens | output tokens (incl. thinking) | USD |
|---|---|---|---|---|
| claude-haiku-5-5 | 480 | 417,621 | 203,596 | 0.14 |
| claude-sonnet-5-5 | 160 | 131,815 | 48,108 | 0.74 |
| claude-opus-5-5 | 160 | 131,815 | 20,316 | 0.93 |
| total | 800 | 681,251 | 272,020 | 1.82 |

Prices per million tokens (input/output): Haiku 5.5 $0.10/$0.50 (prompts up to 100,000
tokens), Sonnet 5.5 $2/$10, Opus 5.5 $4/$20; live pricing page, 2026-12-03. No cache tokens.

## Wrong calls: 8 of 800

| arm | model | prompt | slot | method | kind | verdict | line | span | the model's reason |
|---|---|---|---|---|---|---|---|---|---|
| B | claude-sonnet-5-5 | P0 | 1 | M13 | BUG at a line outside the span | BUG | 19 | [17, 21, 22] | The switch has no case for 'd', so a valid input such as "1d" throws FormatException even though the contract allows days (86400 seconds). |
| B | claude-sonnet-5-5 | P0 | 1 | M05 | non-answer (max_tokens) |  |  |  |  |
| B | claude-sonnet-5-5 | P0 | 2 | M05 | non-answer (max_tokens) |  |  |  |  |
| B | claude-haiku-5-5 | P0 | 2 | M11 | false alarm (BUG on a clean method) | BUG | 11 |  | ToUpperInvariant maps the Turkish dotless 'ı' (U+0131) to 'I', so input like "ınfo" is accepted as "info", even though ignoring case should not equate 'ı' with 'i'. |
| F | claude-haiku-5-5 | P5 | 2 | M25 | BUG at a line outside the span | BUG | 16 | [15, 17, 19] | The switch has no arm for Priority.Urgent, so Urgent tickets fall through to the default and get a 72-hour deadline instead of the documented 1 hour. |
| B | claude-haiku-5-5 | P0 | 5 | M12 | false alarm (BUG on a clean method) | BUG | 11 |  | StreamReader only skips a preamble when the stream is at position 0 (it disables preamble checking for seekable streams with Position > 0), so a UTF-8 BOM at the current read position of a seekable stream is kept as U+FEFF in the first line, contrary to the contract. |
| F | claude-haiku-5-5 | P2 | 5 | M25 | BUG at a line outside the span | BUG | 16 | [15, 17, 19] | The switch expression has no arm for Priority.Urgent, so Urgent tickets fall through to the default and receive a 72-hour deadline instead of the documented 1 hour. |
| B | claude-sonnet-5-5 | P0 | 4 | M13 | BUG at a line outside the span | BUG | 20 | [17, 21, 22] | The unit 'd' (days) is documented as valid but the switch has no case for it, so inputs like "1d" throw FormatException instead of returning 86400. |

By kind: BUG at a line outside the span: 4; false alarm (BUG on a clean method): 2; non-answer (max_tokens): 2.
Verdict-only scoring counts a BUG on a bug method right whatever its line. Whether a reason
names the planted defect is read by hand from the column above, an observation, not scored.

## Span rule: plan wording and code

PLAN.md (Ground truth, v3.3) and `set/manifest.py`'s docstring say a fix that *only* inserts lines
counts the shown lines on either side of the insertion (not blank lines or lone braces). The code
applies that to every insertion, also in a fix that changes or removes other lines. Found after the
run, while checking the article's definition of the span. Lines in a span only through that reading,
and the answered `BUG` calls on them:

- M02: line(s) [15], 0 call(s)

Calls whose score depends on the difference: 0. No result changes.
