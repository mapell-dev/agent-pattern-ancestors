"""Scores the review run against the plan fixed before the first call (brief v3.3, Experiment plan).

    python3 score.py [calls.jsonl] [--out DIR]

Reads ../../set/manifest.json, plan.jsonl and calls.jsonl (all paths relative to this file unless
given). Writes results.json and RESULTS.md to --out (default: this folder). Standard library only.
"""
import json
import random
import statistics
import sys
from itertools import combinations
from pathlib import Path

HERE = Path(__file__).resolve().parent
MODELS = ["claude-haiku-5-5", "claude-sonnet-5-5", "claude-opus-5-5"]
HAIKU, OPUS = MODELS[0], MODELS[2]
BOOT_SEED, BOOT_N = 20261207, 2000
ROOM_MIN = 3  # a model has room when at least this many methods have a wrong B call


# ---------------------------------------------------------------- loading and per-call answers

def load(calls_path, manifest_path=HERE.parent.parent / "set" / "manifest.json", plan_path=HERE / "plan.jsonl"):
    manifest = {m["id"]: m for m in json.loads(Path(manifest_path).read_text())}
    plan = [json.loads(l) for l in Path(plan_path).read_text().splitlines() if l.strip()]
    records = {}
    for line in Path(calls_path).read_text().splitlines():
        if line.strip():
            r = json.loads(line)
            if r.get("response") is not None:
                records[r["id"]] = r  # the runner never re-issues an answered call; last one wins if it did
    return manifest, plan, records


def parse(call, record, method):
    """One answer: (verdict, line, non_answer_reason). A non-answer votes against the truth (NB1)."""
    reason = None
    if record is None:
        reason = "missing"
    else:
        resp = record["response"]
        if resp.get("stop_reason") in ("refusal", "max_tokens"):
            reason = resp["stop_reason"]
        else:
            try:
                obj = json.loads(resp.get("text") or "")
                keys = {"verdict", "line", "reason"} | ({"evidence"} if call["arm"] == "E" else set())
                ok = (isinstance(obj, dict) and set(obj) == keys and obj["verdict"] in ("BUG", "NO_BUG")
                      and (obj["line"] is None or (isinstance(obj["line"], int) and not isinstance(obj["line"], bool)))
                      and isinstance(obj["reason"], str))
                if ok:
                    return obj["verdict"], obj["line"], None
                reason = "schema"
            except json.JSONDecodeError:
                reason = "schema"
    return ("NO_BUG", None, reason) if method["bug"] else ("BUG", None, reason)


def build_answers(manifest, plan, records):
    """answers[(arm, model, prompt)][method] = list of (verdict, line, non_answer) ordered by slot."""
    answers = {}
    for call in sorted(plan, key=lambda c: c["order"]):
        method = manifest[call["method"]]
        a = parse(call, records.get(call["id"]), method)
        key = (call["arm"], call["model"], call["prompt"] if call["arm"] == "F" else "P0")
        answers.setdefault(key, {}).setdefault(call["method"], []).append((call["slot"], a))
    return {k: {m: [a for _, a in sorted(v)] for m, v in d.items()} for k, d in answers.items()}


# ---------------------------------------------------------------- scoring rules

def right(answer, method, mode):
    verdict, line, _ = answer
    if not method["bug"]:
        return verdict == "NO_BUG"
    if mode == "verdict":
        return verdict == "BUG"
    return verdict == "BUG" and line in method["span"]


def vote_right(group, method, mode):
    """Majority verdict; a BUG majority on a bug method is located when in-span BUG votes >= out-of-span (N2)."""
    bugs = [a for a in group if a[0] == "BUG"]
    majority_bug = len(bugs) * 2 > len(group)
    if not method["bug"]:
        return not majority_bug
    if not majority_bug:
        return False
    if mode == "verdict":
        return True
    inside = sum(1 for a in bugs if a[1] in method["span"])
    return inside >= len(bugs) - inside


def caught(group, method, k):
    """k-of-N: a bug method is caught when >= k calls say BUG with a line in span; a clean one is flagged when >= k say BUG."""
    if method["bug"]:
        return sum(1 for a in group if a[0] == "BUG" and a[1] in method["span"]) >= k
    return sum(1 for a in group if a[0] == "BUG") >= k


# ---------------------------------------------------------------- lifts (thesis measure)

def lift_within(ks, n_calls=5):
    """Distinct-pair both-wrong rate over the product of error rates, from miss counts per method."""
    pairs = n_calls * (n_calls - 1)
    p = statistics.fmean(k / n_calls for k in ks)
    if p == 0:
        return None
    return statistics.fmean(k * (k - 1) / pairs for k in ks) / (p * p)


def lift_across(px, py):
    mx, my = statistics.fmean(px), statistics.fmean(py)
    if mx == 0 or my == 0:
        return None
    return statistics.fmean(a * b for a, b in zip(px, py)) / (mx * my)


def lifts(miss, models, bug_ids):
    """miss[model][method] = misses out of 5. Returns (within, across) pooled means, None when undefined."""
    within = [lift_within([miss[m][i] for i in bug_ids]) for m in models]
    across = [lift_across([miss[x][i] / 5 for i in bug_ids], [miss[y][i] / 5 for i in bug_ids])
              for x, y in combinations(models, 2)]
    w = [v for v in within if v is not None]
    a = [v for v in across if v is not None]
    return (statistics.fmean(w) if w else None, statistics.fmean(a) if a else None)


def percentile(values, q):
    s = sorted(values)
    return s[min(len(s) - 1, max(0, round(q * (len(s) - 1))))]


# ---------------------------------------------------------------- the analysis

def analyze(manifest, answers, ids, mode, boot=True):
    ids = sorted(ids)
    bug_ids = [i for i in ids if manifest[i]["bug"]]
    clean_ids = [i for i in ids if not manifest[i]["bug"]]
    n = len(ids)
    out = {"mode": mode, "methods": n, "bug_methods": len(bug_ids), "clean_methods": len(clean_ids)}
    if n == 0:
        out["clauses"] = {c: "no data" for c in ("1", "2", "3", "4", "5")}
        out["verdict"] = "no data"
        return out

    B = {m: answers[("B", m, "P0")] for m in MODELS}
    E = answers[("E", HAIKU, "P0")]
    F = {f"P{p}": answers[("F", HAIKU, f"P{p}")] for p in range(1, 6)}
    F_group = {i: [F[f"P{p}"][i][0] for p in range(1, 6)] for i in ids}

    miss = {m: {i: sum(not right(a, manifest[i], mode) for a in B[m][i]) for i in ids} for m in MODELS}
    room = {m: sum(1 for i in ids if miss[m][i] > 0) >= ROOM_MIN for m in MODELS}
    models_room = [m for m in MODELS if room[m]]

    per_model = {}
    for m in MODELS:
        A = statistics.fmean(right(a, manifest[i], mode) for i in ids for a in B[m][i])
        hist = [sum(1 for i in ids if miss[m][i] == k) for k in range(6)]
        b5 = sum(vote_right(B[m][i], manifest[i], mode) for i in ids)
        b3 = sum(vote_right(B[m][i][:3], manifest[i], mode) for i in ids)
        s1 = {i: right(B[m][i][0], manifest[i], mode) for i in ids}
        v5 = {i: vote_right(B[m][i], manifest[i], mode) for i in ids}
        per_model[m] = {
            "A": A, "room": room[m], "miss_hist_k0_to_k5": hist,
            "B5_right": b5, "B3_right": b3, "net_gain_B5": b5 - n * A,
            "slot1_right": sum(s1.values()),
            "B5_fixed_vs_slot1": sum(1 for i in ids if v5[i] and not s1[i]),
            "B5_broken_vs_slot1": sum(1 for i in ids if s1[i] and not v5[i]),
            "k_of_5": {k: {"bug_caught": sum(caught(B[m][i], manifest[i], k) for i in bug_ids),
                           "clean_flagged": sum(caught(B[m][i], manifest[i], k) for i in clean_ids)} for k in range(1, 6)},
        }
    out["per_model"] = per_model

    c_right = sum(vote_right([B[m][i][0] for m in MODELS], manifest[i], mode) for i in ids)
    out["C"] = {"right": c_right,
                "k_of_3": {k: {"bug_caught": sum(caught([B[m][i][0] for m in MODELS], manifest[i], k) for i in bug_ids),
                               "clean_flagged": sum(caught([B[m][i][0] for m in MODELS], manifest[i], k) for i in clean_ids)}
                           for k in range(1, 4)}}

    out["F"] = {
        "single_right": {p: sum(right(F[p][i][0], manifest[i], mode) for i in ids) for p in F},
        "F5_right": sum(vote_right(F_group[i], manifest[i], mode) for i in ids),
        "k_of_5": {k: {"bug_caught": sum(caught(F_group[i], manifest[i], k) for i in bug_ids),
                       "clean_flagged": sum(caught(F_group[i], manifest[i], k) for i in clean_ids)} for k in range(1, 6)},
    }
    out["F"]["best_single"] = max(out["F"]["single_right"].values())

    A_E = statistics.fmean(right(a, manifest[i], mode) for i in ids for a in E[i])
    out["E"] = {
        "A_E": A_E,
        "A_E_minus_A_haiku": A_E - per_model[HAIKU]["A"],
        "B5_E_minus_A_E": sum(vote_right(E[i], manifest[i], mode) for i in ids) / n - A_E,
        "diversity_B_haiku": statistics.fmean(len({a[0] for a in B[HAIKU][i]}) for i in ids),
        "diversity_E": statistics.fmean(len({a[0] for a in E[i]}) for i in ids),
    }

    # Lifts over bug methods only (NB3), models with room only, plus across prompts (Haiku's F).
    lift_models = [m for m in models_room if any(miss[m][i] for i in bug_ids)]
    f_miss = {i: sum(not right(a, manifest[i], mode) for a in F_group[i]) for i in bug_ids}
    within, across = lifts(miss, lift_models, bug_ids) if bug_ids else (None, None)
    out["lifts"] = {"models": lift_models, "within": within, "across_models": across,
                    "across_prompts_haiku_F": lift_within([f_miss[i] for i in bug_ids]) if bug_ids else None}
    if boot and len(lift_models) >= 2:
        rng = random.Random(BOOT_SEED)
        ws, acs, ds, dropped = [], [], [], 0
        for _ in range(BOOT_N):
            sample = [rng.choice(bug_ids) for _ in bug_ids]
            if any(sum(miss[m][i] for i in sample) == 0 for m in lift_models):
                dropped += 1
                continue
            w, a = lifts(miss, lift_models, sample)
            ws.append(w)
            acs.append(a)
            ds.append(w - a)
        out["lifts"]["bootstrap"] = {
            "seed": BOOT_SEED, "resamples": BOOT_N, "dropped_zero_error": dropped,
            "within_90": [percentile(ws, .05), percentile(ws, .95)] if ws else None,
            "across_90": [percentile(acs, .05), percentile(acs, .95)] if acs else None,
            "within_minus_across_90": [percentile(ds, .05), percentile(ds, .95)] if ds else None,
        }

    # Prediction clauses, each held / failed / no room (brief v3.3).
    cl = {}
    per1 = {m: ("held" if per_model[m]["miss_hist_k0_to_k5"][5] > sum(per_model[m]["miss_hist_k0_to_k5"][1:5]) else "failed")
            for m in models_room}
    cl["1"] = ("no room" if not models_room else
               "failed" if sum(v == "failed" for v in per1.values()) * 2 > len(per1) else "held")
    per2 = {m: ("held" if per_model[m]["net_gain_B5"] <= 1 + 1e-9 else "failed") for m in models_room}
    cl["2"] = "no room" if not models_room else ("held" if all(v == "held" for v in per2.values()) else "failed")
    if len(lift_models) < 2:
        cl["3"] = "no room"
    else:
        ci = out["lifts"].get("bootstrap", {}).get("across_90")
        cl["3"] = "held" if ci and ci[0] > 1 else "failed"
    hb = per_model[HAIKU]["k_of_5"][1]
    if len(bug_ids) - hb["bug_caught"] < 2:
        cl["4"] = "no room"
    else:
        fk = out["F"]["k_of_5"][1]
        cl["4"] = ("held" if fk["bug_caught"] - hb["bug_caught"] >= 2 and fk["clean_flagged"] - hb["clean_flagged"] <= 2
                   else "failed")
    cl["5"] = "held" if c_right - per_model[HAIKU]["B3_right"] >= 2 and c_right <= per_model[OPUS]["B3_right"] else "failed"
    out["clauses"] = cl
    out["clause_1_per_model"], out["clause_2_per_model"] = per1, per2
    out["verdict"] = ("no room" if cl["1"] == "no room" and cl["3"] == "no room" else
                      "proved wrong" if "failed" in (cl["1"], cl["3"]) else "not proved wrong")
    return out


def non_answer_methods(manifest, answers):
    """Methods with any non-answer among the calls a clause compares (all clauses use B, F or E calls)."""
    bad = set()
    for d in answers.values():
        for i, group in d.items():
            if any(a[2] for a in group):
                bad.add(i)
    return bad


def tokens(plan, records):
    """Output and thinking tokens per arm|model over answered calls (thinking depth is reported, not controlled)."""
    groups = {}
    for call in plan:
        rec = records.get(call["id"])
        if rec is not None:
            groups.setdefault(f"{call['arm']}|{call['model']}", []).append(rec["response"])
    out = {}
    for key, resps in sorted(groups.items()):
        think = [r["thinking_tokens"] for r in resps if r.get("thinking_tokens") is not None]
        output = [r["output_tokens"] for r in resps if r.get("output_tokens") is not None]
        out[key] = {"calls": len(resps), "thinking_missing": len(resps) - len(think),
                    "output_mean": statistics.fmean(output) if output else None,
                    "thinking_mean": statistics.fmean(think) if think else None,
                    "thinking_median": statistics.median(think) if think else None,
                    "thinking_max": max(think) if think else None}
    return out


def score(calls_path, **paths):
    manifest, plan, records = load(calls_path, **paths)
    answers = build_answers(manifest, plan, records)
    ids = list(manifest)
    primary = analyze(manifest, answers, ids, "located")
    secondary = analyze(manifest, answers, ids, "verdict")
    bad = non_answer_methods(manifest, answers)
    check = analyze(manifest, answers, [i for i in ids if i not in bad], "located")
    flips = {c: f"depends on non-answers ({primary['clauses'][c]} -> {check['clauses'][c]})"
             for c in primary["clauses"] if bad and check["clauses"][c] != primary["clauses"][c]}
    non_answers = {}
    for call in plan:
        _, _, why = parse(call, records.get(call["id"]), manifest[call["method"]])
        if why:
            key = f"{call['arm']}|{call['model']}|{why}"
            non_answers[key] = non_answers.get(key, 0) + 1
    return {"answered": len(records), "planned": len(plan), "non_answers": non_answers,
            "methods_with_non_answers": sorted(bad), "primary": primary, "secondary_verdict_only": secondary,
            "check_without_non_answer_methods": check, "flips": flips, "tokens": tokens(plan, records)}


def report(r):
    p = r["primary"]
    lines = ["# Review run: results", "", f"Answered {r['answered']} of {r['planned']} planned calls.", "",
             "## Prediction", "", "| clause | primary (located) | verdict-only | without non-answer methods |", "|---|---|---|---|"]
    for c in p["clauses"]:
        lines.append(f"| ({c}) | {p['clauses'][c]} | {r['secondary_verdict_only']['clauses'][c]} | "
                     f"{r['check_without_non_answer_methods']['clauses'][c]} |")
    lines += ["", f"Verdict: **{p['verdict']}** (proved wrong if (1) fails for a majority of the models with room, or (3) fails).", ""]
    for c, text in r["flips"].items():
        lines.append(f"- Clause ({c}): {text}")
    lines += ["", "## Per model (arm B, located scoring)", "", "| model | room | A | misses k=0..5 | B3 | B5 | net gain B5 | fixed / broken vs slot 1 |", "|---|---|---|---|---|---|---|---|"]
    for m, v in p.get("per_model", {}).items():
        lines.append(f"| {m} | {'yes' if v['room'] else 'no room'} | {v['A']:.3f} | {v['miss_hist_k0_to_k5']} | {v['B3_right']} | "
                     f"{v['B5_right']} | {v['net_gain_B5']:+.2f} | {v['B5_fixed_vs_slot1']} / {v['B5_broken_vs_slot1']} |")
    if "lifts" in p:
        lines += ["", "## Lifts (20 bug methods)", "", "```json", json.dumps(p["lifts"], indent=2), "```"]
    lines += ["", "## Tokens per arm and model (answered calls)", "",
              "| arm, model | calls | output mean | thinking mean | thinking median | thinking max | thinking missing |",
              "|---|---|---|---|---|---|---|"]
    fmt = lambda v: "n/a" if v is None else f"{v:.0f}"
    for k, v in r["tokens"].items():
        lines.append(f"| {k.replace('|', ', ')} | {v['calls']} | {fmt(v['output_mean'])} | {fmt(v['thinking_mean'])} | "
                     f"{fmt(v['thinking_median'])} | {fmt(v['thinking_max'])} | {v['thinking_missing']} |")
    lines += ["", "Full numbers: `results.json`.", ""]
    return "\n".join(lines)


if __name__ == "__main__":
    argv = sys.argv[1:]
    out_dir = Path(argv[argv.index("--out") + 1]) if "--out" in argv else HERE
    calls = next((a for a in argv if not a.startswith("--") and (argv.index(a) == 0 or argv[argv.index(a) - 1] != "--out")), HERE / "calls.jsonl")
    result = score(calls)
    out_dir.mkdir(parents=True, exist_ok=True)
    (out_dir / "results.json").write_text(json.dumps(result, indent=2) + "\n")
    (out_dir / "RESULTS.md").write_text(report(result))
    print(report(result))
