"""Figures derived after the run, not part of the frozen scoring: cost and the wrong calls by kind.

    python3 derived.py        # writes DERIVED.md next to this file

Uses score.py's loading and per-call rules unchanged, so a wrong call here is a wrong call there.
"""
import json
from collections import Counter

import score

# List prices in USD per million tokens (input, output), from the live pricing page saved 2026-12-03;
# Haiku 5.5's rate is the one for prompts up to 100,000 tokens. Output tokens include thinking.
PRICES = {"claude-haiku-5-5": (0.10, 0.50), "claude-sonnet-5-5": (2.00, 10.00), "claude-opus-5-5": (4.00, 20.00)}


def kind(call, record, method, verdict, line, non_answer):
    if non_answer:
        return f"non-answer ({non_answer})"
    if not method["bug"]:
        return "false alarm (BUG on a clean method)"
    if verdict == "NO_BUG":
        return "missed bug (NO_BUG on a bug method)"
    return "BUG at a line outside the span" if line is not None else "BUG with no line"


def reason_of(record):
    try:
        return json.loads(record["response"]["text"])["reason"].replace("|", "\\|")
    except (json.JSONDecodeError, KeyError, TypeError):
        return ""


def main():
    manifest, plan, records = score.load(score.HERE / "calls.jsonl")
    assert len(records) == len(plan), (len(records), len(plan))
    cost, tokens, wrong = Counter(), Counter(), []
    for call in sorted(plan, key=lambda c: c["order"]):
        rec, method = records[call["id"]], manifest[call["method"]]
        resp = rec["response"]
        assert not resp.get("cache_read_input_tokens") and not resp.get("cache_creation_input_tokens"), call["id"]
        p_in, p_out = PRICES[call["model"]]
        cost[call["model"]] += (resp["input_tokens"] * p_in + resp["output_tokens"] * p_out) / 1e6
        tokens[call["model"], "in"] += resp["input_tokens"]
        tokens[call["model"], "out"] += resp["output_tokens"]
        answer = score.parse(call, rec, method)
        if not score.right(answer, method, "located"):
            wrong.append((call, method, kind(call, rec, method, *answer), answer, rec))

    out = ["# Derived figures (after the run)", "",
           "Written by `derived.py` from `calls.jsonl`, `plan.jsonl` and the set's manifest, with",
           "`score.py`'s per-call rules (located scoring). Not part of the frozen plan.", "",
           "## Cost at list prices", "",
           "| model | calls | input tokens | output tokens (incl. thinking) | USD |", "|---|---|---|---|---|"]
    for m in score.MODELS:
        n = sum(1 for c in plan if c["model"] == m)
        out.append(f"| {m} | {n} | {tokens[m, 'in']:,} | {tokens[m, 'out']:,} | {cost[m]:.2f} |")
    out += [f"| total | {len(plan)} | {sum(tokens[m, 'in'] for m in score.MODELS):,} | "
            f"{sum(tokens[m, 'out'] for m in score.MODELS):,} | {sum(cost.values()):.2f} |", "",
            "Prices per million tokens (input/output): Haiku 5.5 $0.10/$0.50 (prompts up to 100,000",
            "tokens), Sonnet 5.5 $2/$10, Opus 5.5 $4/$20; live pricing page, 2026-12-03. No cache tokens.",
            "", f"## Wrong calls: {len(wrong)} of {len(plan)}", "",
            "| arm | model | prompt | slot | method | kind | verdict | line | span | the model's reason |", "|---|---|---|---|---|---|---|---|---|---|"]
    for call, method, k, (verdict, line, non_answer), rec in wrong:
        out.append(f"| {call['arm']} | {call['model']} | {call['prompt']} | {call['slot']} | {call['method']} | {k} | "
                   f"{'' if non_answer else verdict} | {line if line is not None else ''} | {method.get('span') or ''} | {reason_of(rec)} |")
    out += ["", "By kind: " + "; ".join(f"{k}: {n}" for k, n in sorted(Counter(w[2] for w in wrong).items())) + ".",
            "Verdict-only scoring counts a BUG on a bug method right whatever its line. Whether a reason",
            "names the planted defect is read by hand from the column above, an observation, not scored.", ""]
    (score.HERE / "DERIVED.md").write_text("\n".join(out))
    print("\n".join(out))


if __name__ == "__main__":
    main()
