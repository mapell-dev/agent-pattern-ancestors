"""Score the held-out run against runs/HELDOUT-PLAN.md. Usage: python3 score_heldout.py <heldout dir> [calls.jsonl]
(the optional calls file scores another path's run, e.g. heldout-api/calls.jsonl, on the same tickets and labels)"""
import json, sys
from collections import defaultdict
from pathlib import Path

d = Path(sys.argv[1])
labels = {x["id"]: x for x in json.loads((d / "labels.json").read_text())}
tickets = {t["id"]: t for t in json.loads((d / "tickets.json").read_text())}
calls_path = Path(sys.argv[2]) if len(sys.argv) > 2 else d / "calls.jsonl"
calls = [json.loads(l) for l in calls_path.read_text().splitlines() if l.strip()]

comparable = [i for i in sorted(labels) if labels[i]["policyA"] == labels[i]["policyB"]]
excluded = [i for i in sorted(labels) if i not in comparable]
arm_label = {"original": "policyA", "disjoint": "policyB"}

answers = defaultdict(list)  # (id, policy, shape) -> answers
for c in calls:
    answers[(c["id"], c["policy"], c["shape"])].append(c["answer"])

models = sorted({c["modelId"] for c in calls})
print(f"calls: {len(calls)}; model ids: {models}; crashes: {sum(c['answer'] == 'CRASH' for c in calls)}")
print(f"comparable tickets: {len(comparable)}; excluded (labels differ between policies): {excluded}\n")

summary = {}
print(f"{'ticket':6} {'label':10} {'orig right':>10} {'rewr right':>10}  orig answers / rewritten answers")
for arm in ("original", "disjoint"):
    summary[arm] = {"misses": 0, "missed_tickets": 0, "varied_tickets": 0, "right": 0, "total": 0}
for i in comparable:
    row = []
    for arm in ("original", "disjoint"):
        label = labels[i][arm_label[arm]]
        a1, a2 = answers[(i, arm, 1)], answers[(i, arm, 2)]
        right = sum(x == label for x in a1 + a2)
        total = len(a1) + len(a2)
        s = summary[arm]
        s["right"] += right; s["total"] += total; s["misses"] += total - right
        s["missed_tickets"] += right < total
        s["varied_tickets"] += len(set(a1)) > 1 or len(set(a2)) > 1
        row.append((right, total, ",".join(a1) + " | " + ",".join(a2)))
    conf = labels[i]["policyAConfidence"]
    print(f"{i:6} {labels[i]['policyA'] + (' (soft)' if conf == 'soft' else ''):10} "
          f"{row[0][0]:>4}/{row[0][1]:<5} {row[1][0]:>4}/{row[1][1]:<5}  {row[0][2]}  //  {row[1][2]}")

o, r = summary["original"], summary["disjoint"]
print("\narm        right   misses  tickets with a miss  tickets that varied")
for name, s in (("original", o), ("rewritten", r)):
    print(f"{name:10} {s['right']:>3}/{s['total']:<4} {s['misses']:>5}   {s['missed_tickets']:>8} of {len(comparable)}"
          f"   {s['varied_tickets']:>10} of {len(comparable)}")

informative = o["missed_tickets"] >= 3
drop = (o["misses"] - r["misses"]) / o["misses"] if o["misses"] else 0.0
print(f"\ninformative (original misses on >= 3 comparable tickets): {informative} ({o['missed_tickets']})")
print(f"drop in total misses: {o['misses']} -> {r['misses']} = {drop:.0%} (tuned tickets: 75%)")
if not informative:
    verdict = "UNINFORMATIVE"
elif r["missed_tickets"] >= o["missed_tickets"]:
    verdict = "REFUTED: no fewer tickets with a miss"
elif drop >= 0.75:
    verdict = "REFUTED: drop of 75% or more"
elif r["varied_tickets"] < o["varied_tickets"]:
    verdict = "CONFIRMED: fewer tickets with a miss, fewer varied, drop under 75%"
else:
    verdict = "PARTLY CONFIRMED: fewer tickets with a miss and drop under 75%, but not fewer varied"
print("verdict:", verdict)
