"""Seeded draw for the review set: which bug kind each bug method gets, and which ids are bug or clean.

Run once before any method is written: python3 draw.py > DRAW.txt
"""
import random

SEED = 20261202
KINDS = [
    "K1 off by one at a boundary (index, count or range-end arithmetic)",
    "K2 a null or empty input the contract allows",
    "K3 a culture-sensitive string comparison",
    "K4 integer overflow",
    "K5 a disposed or unawaited resource",
    "K6 a wrong comparison operator (a threshold, ordering or comparer, not an index bound)",
    "K7 a missing case in a switch over the contract's values",
    "K8 a mutated input the contract says is unchanged",
]
BUGS, CLEAN, CAP = 20, 12, 4

rng = random.Random(SEED)
slots = [k for k in range(len(KINDS)) for _ in range(CAP)]  # at most CAP per kind
kinds = rng.sample(slots, BUGS)
ids = list(range(1, BUGS + CLEAN + 1))
rng.shuffle(ids)

print(f"seed {SEED}; {BUGS} bug methods, {CLEAN} clean, at most {CAP} per kind")
rows = [(i, KINDS[k]) for i, k in zip(ids[:BUGS], kinds)] + [(i, "clean") for i in ids[BUGS:]]
for i, label in sorted(rows):
    print(f"M{i:02d}  {label}")
print()
for k, name in enumerate(KINDS):
    print(f"{name.split()[0]}: {kinds.count(k)}")
