#!/bin/sh
# Held-out tickets through the plain API (runs/HELDOUT-API-PLAN.md). Run from the demo repo, in a shell where you set ANTHROPIC_API_KEY.
# A stopped run resumes: rerun this script and it skips the calls already in calls.jsonl.
set -u
cd "$(git rev-parse --show-toplevel)" || exit 1
[ -n "${ANTHROPIC_API_KEY:-}" ] || { echo "ANTHROPIC_API_KEY is not set in this shell." >&2; exit 1; }
out=03-routing/runs/heldout-api
git rev-parse HEAD > $out/demo-commit.txt
git status --short > $out/tree-status.txt
dotnet --version > $out/dotnet-version.txt
ROUTING_MODEL=claude-haiku-5-5 \
  dotnet run --project 03-routing/Routing -- --heldout 5 03-routing/runs/heldout/tickets.json $out/calls.jsonl --api > $out/run.log 2> $out/stderr.txt
rc=$?
echo "exit $rc" > $out/exit.txt
echo "done, exit $rc: $(wc -l < $out/calls.jsonl 2>/dev/null || echo 0) of 240 calls in $out/calls.jsonl"
exit $rc
