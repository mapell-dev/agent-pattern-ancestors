# Review run: results

Answered 800 of 800 planned calls.

## Prediction

| clause | primary (located) | verdict-only | without non-answer methods |
|---|---|---|---|
| (1) | no room | no room | no room |
| (2) | no room | no room | no room |
| (3) | no room | no room | no room |
| (4) | no room | no room | no room |
| (5) | failed | failed | failed |

Verdict: **no room** (proved wrong if (1) fails for a majority of the models with room, or (3) fails).


## Per model (arm B, located scoring)

| model | room | A | misses k=0..5 | B3 | B5 | net gain B5 | fixed / broken vs slot 1 |
|---|---|---|---|---|---|---|---|
| claude-haiku-5-5 | no room | 0.988 | [30, 2, 0, 0, 0, 0] | 32 | 32 | +0.40 | 0 / 0 |
| claude-sonnet-5-5 | no room | 0.975 | [30, 0, 2, 0, 0, 0] | 31 | 32 | +0.80 | 2 / 0 |
| claude-opus-5-5 | no room | 1.000 | [32, 0, 0, 0, 0, 0] | 32 | 32 | +0.00 | 0 / 0 |

## Lifts (20 bug methods)

```json
{
  "models": [],
  "within": null,
  "across_models": null,
  "across_prompts_haiku_F": 12.5
}
```

## Tokens per arm and model (answered calls)

| arm, model | calls | output mean | thinking mean | thinking median | thinking max | thinking missing |
|---|---|---|---|---|---|---|
| B, claude-haiku-5-5 | 160 | 365 | 269 | 154 | 1254 | 0 |
| B, claude-opus-5-5 | 160 | 127 | 42 | 0 | 609 | 0 |
| B, claude-sonnet-5-5 | 160 | 301 | 208 | 0 | 16000 | 0 |
| E, claude-haiku-5-5 | 160 | 529 | 253 | 172 | 1507 | 0 |
| F, claude-haiku-5-5 | 160 | 378 | 279 | 176 | 1490 | 0 |

Full numbers: `results.json`.
