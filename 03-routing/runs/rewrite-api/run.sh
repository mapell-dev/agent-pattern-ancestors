#!/bin/sh
# Rewrite through the plain API (runs/REWRITE-API-PLAN.md). Run from the demo repo root, in a shell where you set ANTHROPIC_API_KEY.
set -u
cd "$(git rev-parse --show-toplevel)" || exit 1
[ -n "${ANTHROPIC_API_KEY:-}" ] || { echo "ANTHROPIC_API_KEY is not set in this shell." >&2; exit 1; }
out=03-routing/runs/rewrite-api
git rev-parse HEAD > $out/demo-commit.txt
git status --short > $out/tree-status.txt
dotnet --version > $out/dotnet-version.txt
ROUTING_MODEL=claude-haiku-5-5 ROUTING_TICKETS=boundary ROUTING_POLICY=disjoint \
  dotnet run --project 03-routing/Routing -- --real 5 > $out/2026-11-12-api-haiku-x5-boundary-disjoint.txt 2> $out/stderr.txt
rc=$?
echo "exit $rc" > $out/exit.txt
echo "done, exit $rc: $out/2026-11-12-api-haiku-x5-boundary-disjoint.txt"
exit $rc
