# Isolation run: plan and prediction (committed before the first call)

## Question

The earlier runs went through the Claude Code CLI. A capture of two identical CLI calls on 2026-11-11 showed the
model inputs were not byte-identical: the CLI injects context around the ticket, and it carries a fresh per-session
path on every call (and sometimes an extra "tokens left" line). Does the boundary-ticket variation survive when the
model input is byte-identical across calls?

## Design

- **Client.** The plain Anthropic API through the Anthropic C# SDK 13.4.0 (`AsIChatClient`), Microsoft.Extensions.AI
  10.11.0: the demo's existing `--real` path. No CLI, no injected context. The request is built from the same prompt
  text and options every time; the SDK sends no `temperature` (13.4.0 does not read `ChatOptions.Temperature`), so
  the API default applies.
- **Model.** `claude-haiku-5-5`, pinned by id (`ROUTING_MODEL`), a dated id rather than an alias, so no resolution step; the `--real` path does not record the response's model id per call.
- **Tickets and policy.** The 12 boundary tickets from `Tickets.cs`, original descriptions (no `ROUTING_POLICY`),
  labels from `LABELS.md`.
- **Conditions.** Both shapes, both team sets (three teams; with Refunds), 5 runs per ticket and configuration:
  12 x 4 x 5 = 240 calls, the same design as the 2026-11-10 same-day control
  (`2026-11-10-cli-haiku-x5-boundary-original.txt`). Calls run in the program's fixed order.
- **Run by Marcin** with `isolation/run.sh`, from a shell where he set `ANTHROPIC_API_KEY` himself. Output:
  `isolation/2026-11-11-api-haiku-x5-boundary-original.txt`, plus the demo commit and SDK versions.

## Metric

Per configuration: tickets whose answers varied between identical runs; right answers out of 60. Per ticket:
right answers out of 20.

## Decision rule

- **Prediction (Marcin's):** with byte-identical inputs, at least 2 of the 12 boundary tickets vary between identical
  runs in at least one configuration.
- **Refuted by:** 0 or 1 tickets varying in every configuration.
- **What the article says.** Confirmed: the variation is the model's, not the CLI's context; the "identical calls"
  sentence is backed by plain-API calls. Refuted: the earlier variation rests at least in part on the CLI's per-call
  context; the title's claim is narrowed to what the plain API shows, and the article says so.
- Every run is reported, failures included. An API error or a crash is reported, not retried silently.
