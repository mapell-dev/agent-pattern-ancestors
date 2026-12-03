"""Dry run of score.py on synthetic answer sets, before any paid call (brief v3.3, Kit).

    python3 test_score.py

Each set is a policy that answers every planned call; the expected clause outcomes were worked out
by hand and are asserted. The last check fails if some clause cannot both hold and fail across the
sets (a clause that cannot fail sends the plan back, observation 548).
"""
import json
import random
import tempfile
from pathlib import Path

import score

MANIFEST = {m["id"]: m for m in json.loads((score.HERE.parent.parent / "set" / "manifest.json").read_text())}
PLAN = [json.loads(l) for l in (score.HERE / "plan.jsonl").read_text().splitlines() if l.strip()]
BUGS = sorted(i for i, m in MANIFEST.items() if m["bug"])
BLIND = BUGS[:5]  # the shared blind spot in the sets that need one


def good(m):
    return ("BUG", m["span"][0]) if m["bug"] else ("NO_BUG", None)


def bad(m):
    return ("NO_BUG", None) if m["bug"] else ("BUG", 1)


def answer(verdict, line, call, text=None):
    body = {"verdict": verdict, "line": line, "reason": "synthetic"}
    if call["arm"] == "E":
        body = {"evidence": "synthetic", **body}
    think = 200 if call["arm"] == "E" else 100  # synthetic token counts, checked in main()
    return {"model": call["model"], "stop_reason": "end_turn", "text": text if text is not None else json.dumps(body),
            "output_tokens": think + 50, "thinking_tokens": think}


def run(policy, seed=1):
    rng = random.Random(seed)
    with tempfile.TemporaryDirectory() as tmp:
        path = Path(tmp) / "calls.jsonl"
        with path.open("w") as f:
            for call in PLAN:
                resp = policy(call, MANIFEST[call["method"]], rng)
                f.write(json.dumps({"id": call["id"], "response": resp}) + "\n")
        return score.score(path)


def wrong_if(cond):
    def policy(call, m, rng):
        return answer(*(bad(m) if cond(call, m, rng) else good(m)), call)
    return policy


SETS = {
    # nobody errs: no model has room; (4) has no room; C ties Haiku's B3, so (5) fails.
    "all_right": (wrong_if(lambda c, m, r: False),
                  {"1": "no room", "2": "no room", "3": "no room", "4": "no room", "5": "failed"}, "no room"),
    # everybody errs everywhere: misses all k=5, gain 0, lift exactly 1 (interval not above 1).
    "all_wrong": (wrong_if(lambda c, m, r: True),
                  {"1": "held", "2": "held", "3": "failed", "4": "failed", "5": "failed"}, "proved wrong"),
    # BUG on everything, located on bug methods: no bug-method misses, so no lift can be computed.
    "always_bug": (lambda c, m, r: answer("BUG", m["span"][0] if m["bug"] else 1, c),
                   {"1": "held", "2": "held", "3": "no room", "4": "no room", "5": "failed"}, "not proved wrong"),
    # NO_BUG on everything: 20 bug methods missed by all, k=5; lift 1; F catches nothing more.
    "always_no_bug": (lambda c, m, r: answer("NO_BUG", None, c),
                      {"1": "held", "2": "held", "3": "failed", "4": "failed", "5": "failed"}, "proved wrong"),
    # every call refused: scored as all wrong; dropping non-answer methods leaves no data.
    "non_answers": (lambda c, m, r: {"model": c["model"], "stop_reason": "refusal", "text": ""},
                    {"1": "held", "2": "held", "3": "failed", "4": "failed", "5": "failed"}, "proved wrong"),
    # B and E share a blind spot on 5 bug methods; F prompts see them: the predicted world.
    "shared_blind_spot": (wrong_if(lambda c, m, r: c["arm"] != "F" and c["method"] in BLIND),
                          {"1": "held", "2": "held", "3": "held", "4": "held", "5": "failed"}, "not proved wrong"),
    # independent errors, p = 0.3 per call: votes fix misses, no clustering. (5) is left to chance
    # here (C and B3 have the same distribution), so it is not asserted.
    "independent": (wrong_if(lambda c, m, r: r.random() < 0.3),
                    {"1": "failed", "2": "failed", "3": "failed", "4": "no room", "5": None}, "proved wrong"),
    # Opus perfect, Haiku and Sonnet independent at p = 0.3: Opus has no room.
    "one_perfect": (wrong_if(lambda c, m, r: c["model"] != score.OPUS and r.random() < 0.3),
                    {"1": "failed", "2": "failed", "3": "failed", "4": "no room", "5": None}, "proved wrong"),
    # Only Haiku is blind on 4 bug methods (all its arms but F); Sonnet and Opus are right: C fixes Haiku.
    "haiku_blind": (wrong_if(lambda c, m, r: c["model"] == score.HAIKU and c["arm"] != "F" and c["method"] in BLIND[:4]),
                    {"1": "held", "2": "held", "3": "no room", "4": "held", "5": "held"}, "not proved wrong"),
    # Sonnet misses only 2 methods (no room); Haiku and Opus share the blind spot.
    "no_room_model": (wrong_if(lambda c, m, r: c["arm"] != "F" and c["method"] in (BLIND[:2] if c["model"] == "claude-sonnet-5-5" else BLIND)),
                      {"1": "held", "2": "held", "3": "held", "4": "held", "5": "failed"}, "not proved wrong"),
    # half the answers are malformed JSON on the blind methods: non-answers that create the misses.
    "malformed_on_blind": (lambda c, m, r: answer(*good(m), c, text="not json") if c["arm"] != "F" and c["method"] in BLIND else answer(*good(m), c),
                           {"1": "held", "2": "held", "3": "held", "4": "held", "5": "failed"}, "not proved wrong"),
    # On the blind methods, B and E calls in slots 1-3 say BUG at a line outside the span, slots 4-5
    # inside it: per call k = 3; a 5-vote has 3 out-of-span BUG votes against 2, so it is not located.
    "wrong_line": (lambda c, m, r: answer("BUG", 1, c) if c["arm"] != "F" and c["method"] in BLIND and c["slot"] <= 3
                   else answer(*good(m), c),
                   {"1": "failed", "2": "held", "3": "held", "4": "no room", "5": "failed"}, "proved wrong"),
}


def main():
    seen = {c: set() for c in "12345"}
    failures = []
    for name, (policy, expected, verdict) in SETS.items():
        r = run(policy)
        got = r["primary"]["clauses"]
        for c in "12345":
            seen[c].add(got[c])
        if any(v is not None and got[c] != v for c, v in expected.items()) or r["primary"]["verdict"] != verdict:
            failures.append(f"{name}: expected {expected} / {verdict}, got {got} / {r['primary']['verdict']}")
        print(f"{name:20} {got}  verdict={r['primary']['verdict']}  flips={list(r['flips'])}")
    # Specific numbers worked out by hand.
    r = run(SETS["all_wrong"][0])
    assert r["primary"]["lifts"]["across_models"] == 1.0, r["primary"]["lifts"]
    assert r["primary"]["per_model"][score.HAIKU]["miss_hist_k0_to_k5"] == [0, 0, 0, 0, 0, 32]
    r = run(SETS["shared_blind_spot"][0])
    hp = r["primary"]["per_model"][score.HAIKU]
    assert hp["miss_hist_k0_to_k5"] == [27, 0, 0, 0, 0, 5] and abs(hp["net_gain_B5"]) < 1e-9, hp
    assert abs(r["primary"]["lifts"]["across_models"] - 4.0) < 1e-9, r["primary"]["lifts"]  # 20/5 bug methods
    assert r["primary"]["F"]["k_of_5"][1] == {"bug_caught": 20, "clean_flagged": 0}
    r = run(SETS["non_answers"][0])
    assert r["check_without_non_answer_methods"]["verdict"] == "no data" and set(r["flips"]) == set("12345"), r["flips"]
    assert r["non_answers"] == {f"{a}|{m}|refusal": 160 for a, m in
                                [("B", score.HAIKU), ("B", "claude-sonnet-5-5"), ("B", score.OPUS), ("E", score.HAIKU), ("F", score.HAIKU)]}, r["non_answers"]
    r = run(SETS["wrong_line"][0])
    hp = r["primary"]["per_model"][score.HAIKU]
    assert hp["miss_hist_k0_to_k5"] == [27, 0, 0, 5, 0, 0] and hp["B5_right"] == 27, hp
    assert r["secondary_verdict_only"]["per_model"][score.HAIKU]["B5_right"] == 32
    assert r["primary"]["C"]["right"] == 27
    r = run(SETS["malformed_on_blind"][0])
    assert r["non_answers"] == {"B|claude-haiku-5-5|schema": 25, "B|claude-sonnet-5-5|schema": 25,
                                "B|claude-opus-5-5|schema": 25, "E|claude-haiku-5-5|schema": 25}, r["non_answers"]
    assert "1" in r["flips"] and "3" in r["flips"], r["flips"]  # the misses exist only through non-answers
    # Tokens: E's thinking is 200 and B's 100 per call; refusals carry no counts and are listed as missing.
    r = run(SETS["all_right"][0])
    assert r["tokens"]["E|claude-haiku-5-5"] == {"calls": 160, "thinking_missing": 0, "output_mean": 250,
                                                 "thinking_mean": 200, "thinking_median": 200, "thinking_max": 200}, r["tokens"]
    assert r["tokens"]["B|claude-opus-5-5"]["thinking_mean"] == 100 and len(r["tokens"]) == 5, r["tokens"]
    r = run(SETS["non_answers"][0])
    assert all(v["thinking_missing"] == 160 and v["thinking_mean"] is None for v in r["tokens"].values()), r["tokens"]
    assert "| E, claude-haiku-5-5 | 160 | n/a | n/a | n/a | n/a | 160 |" in score.report(r)
    r = run(SETS["always_bug"][0])
    assert r["secondary_verdict_only"]["per_model"][score.HAIKU]["A"] == 20 / 32
    for c, outcomes in seen.items():
        if not {"held", "failed"} <= outcomes:
            failures.append(f"clause ({c}) never both held and failed: {sorted(outcomes)}")
    if failures:
        print("\nFAIL\n" + "\n".join(failures))
        raise SystemExit(1)
    print("\nPASS: every set matched its hand-worked outcome; every clause both held and failed somewhere.")


if __name__ == "__main__":
    main()
