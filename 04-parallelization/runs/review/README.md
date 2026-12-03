# Review run (part 4, parallelization)

800 calls: arm B (three models, prompt P0, 5 calls per method), F (Haiku, prompts P1 to P5), E
(Haiku, P0 with an evidence field first). Plan, prediction and scoring rules: `PLAN.md`, the article's brief section
copied into this folder before the first call.

| File | What |
|---|---|
| `PLAN.md` | the experiment plan and prediction, frozen before the first call |
| `prompts/`, `schemas/` | system prompts (lens + `answer.txt`, + `E.txt` for arm E) and the structured-output schemas |
| `plan.jsonl` | the 800 calls in issue order (seed 20261206); slot = order of issue per arm, model and method |
| `request-sample.json` | one rendered request, for reading |
| `calls.jsonl` | one record per answered call (raw text, stop reason, usage, returned model, SDK and OS) |
| `transport.jsonl` | HTTP attempts that failed or were retried by the SDK (429, 5xx), apart from the answers |
| `score.py` | the scoring, fixed before the run; writes `results.json` and `RESULTS.md` |
| `test_score.py` | the dry run: 12 synthetic answer sets with hand-worked outcomes |
| `derived.py`, `DERIVED.md` | figures derived after the run, outside the frozen plan: cost at list prices and every wrong call with its kind and reason |

From the repository root:

```bash
dotnet run --project 04-parallelization/Runner -- selftest
dotnet run --project 04-parallelization/Runner -- run --dry
dotnet run --project 04-parallelization/Runner -- run --parallel 4
python3 04-parallelization/runs/review/score.py
python3 04-parallelization/runs/review/derived.py
```

`run` needs `ANTHROPIC_API_KEY` in the environment and can be stopped and restarted: it never
re-issues a call that already has a response, and retries calls that ended in an error.
