# Experiment plan and prediction (frozen)

Copied unchanged from the article's brief (section "Experiment plan", brief v3.5, 2026-12-03)
before the first review call. The prediction is the "Prediction [4]" item. Paths under `sources/`
and the review files named here live in the article's private working folder; the demo's own
files are named by their paths in this repository.

v3 (2026-12-02), after the second plan review (R1 to R12 in `PLAN_REVIEW-2026-12-02.md`;
Marcin: "Verified, fix them (Recommended)"). v2's seeded-bug design is kept; its scoring,
settings and prediction are replaced. Numbers in brackets are `EXPERIMENT_CHECKLIST.md` items.

- **Question.** When a reviewer model judges the same method several times, do its misses
  concentrate on the same methods, more than the misses of different prompts or different models
  do? POSA's voting variant asks for "at least three different implementations"; the run measures
  how much that condition buys, and Knight and Leveson's result says not to expect independence
  even then.
- **Claim type [1].** Arm B is descriptive (how a model's misses are distributed). The
  comparisons between B, F, C and E are comparative. No causal claim: F, C and E each vary more
  than one factor (Confounds).
- **Task.** Review one short C# method against its contract. Anthropic's voting example is code
  review ("Reviewing a piece of code for vulnerabilities, where several different prompts review
  and flag the code").
- **Units [2].** 32 methods: 20 with one planted bug, 12 clean. Each 15 to 40 lines with an XML
  doc comment stating its contract; comments inside the body stripped; `dotnet format` applied.
  Bug kinds drawn by a seeded random draw from a fixed list (off by one at a boundary, a null or
  empty input the contract allows, a culture-sensitive string comparison, integer overflow, a
  disposed or unawaited resource, a wrong comparison operator, a missing case in a switch over
  the contract's values, a mutated input the contract says is unchanged), at most four per kind.
  n is reported in methods.
- **Ground truth [8].** Mechanical. Each bug method has a fixed twin; xUnit tests derived from the
  contract fail on the bug method and pass on the twin; a clean method passes all its tests. At
  freeze, each bug method's span is recorded (N1): the lines where it differs from its twin, plus,
  for an omission bug (a missing guard, case or await), a pre-registered list of acceptable lines
  (for example the signature, the switch head, the dereferencing line). v3.3: a fix that only inserts
  lines counts the shown lines around the insertion point, and a bug whose fix changes a different
  line than the one where the wrong result or exception happens also counts that pre-registered
  effect line (Marcin, 2026-12-02: "Tak, dodaj"; `EFFECT` in the demo's `set/fixes.py`). Before the freeze: a fresh subagent reads all
  32 contract-and-test pairs against a checklist (contract unambiguous for the tested behavior;
  exactly one defect; no tells such as odd names or leftover hints) and flags candidates; then
  Marcin reads all 32 against the same checklist (Marcin, 2026-12-02: "I read all 30
  (Recommended)"; the set is 32). Methods are fixed or replaced only before the freeze; the
  freeze commit is in the plan; nothing is edited or dropped after a review call. Marcin's
  read-through covers all 32 (Marcin, 2026-12-02: "Yes, all 32 (Recommended)"). Rule for a BUG
  verdict on a clean method, fixed now: Claude writes a test for the stated defect and a fix; the
  span is the diff of that fix (not the model's line) and applies to all 800 calls (m3); both are
  committed before the test runs, and shows them to Marcin; if the test fails, the method is
  reported as a ground-truth correction (scored as a bug with that span from then on, said in the
  text); if it passes, the verdict is a false alarm.
- **Set build, 2026-12-02 (before the freeze).** Built in the demo branch `04-parallelization`
  (`04-parallelization/set/README.md`): seeded draw `DRAW.txt` (seed 20261202), 52 contract tests
  green, each of the 20 bug methods seen failing its contract for the planted reason. A fresh
  subagent audit flagged 10 methods; applied: contracts tightened where a second defect or a
  contradiction existed (M02, M05, M13, M18, M28; also M01, M03), undocumented guards documented,
  and three clean methods replaced (M10 async retry, M11 log-level switch, M22 lazy CSV iterator)
  because 4 of 5 async/disposal and 3 of 4 switch methods were bugs. Span rule made explicit: a fix
  that only inserts lines counts the shown lines around the insertion point. Effect lines for
  non-omission bugs added (M02, M04, M20, M24, M27, M29, M32; Marcin: "Tak, dodaj").
- **Runner and scoring, 2026-12-02 (before the freeze).** Demo `04-parallelization/Runner`
  (Anthropic C# SDK 13.4.0, `selftest` checks the request on the wire offline: effort, schema, no
  thinking or sampling fields) and `runs/review/score.py` with `test_score.py` (12 synthetic sets,
  outcomes worked out by hand, every clause both held and failed; four mutations of the scoring
  each caught). Definitions the dry run forced, accepted by Marcin (2026-12-02: "Przyjmuję"): a model with room but no miss on a bug method is left out of the lifts, so
  clause (3) has no room when fewer than two models remain (the "always BUG" set); clause (1) fails
  when a majority of the models with room fail it, clause (2) holds only when every model with room
  holds it; a call with no response at scoring time counts as a non-answer; the non-answer check
  drops a method with a non-answer in any arm. Clause (5) has no room rule and fails when every
  model is perfect.
- **Live docs check, 2026-12-03 (before the freeze).** Seven pages saved to `sources/` (URL, date,
  sha256, verbatim excerpts; raw pages outside the repo). Model ids, default effort, adaptive
  thinking on all three (always on for Opus 5.5), `display` omitted, no sampling parameters, no
  prefill, `output_config.format` on every model, `anyOf` for `line`: as above. The
  adaptive-thinking URL now redirects to "Steering thinking". **Arm E redesigned (Marcin,
  2026-12-03: "Przeredaguj E"):** structured outputs and refusals pages say a property that asks for the model's
  reasoning "might lead to a `reasoning_extraction` refusal", list the category for all three
  models, bill it before any output and give no fallback ("change the prompt rather than retry")
  (`sources/anthropic-structured-outputs-2026-12-03.md` line 2990,
  `sources/anthropic-refusals-and-fallback-2026-12-03.md` lines 213-233). Arm E's `analysis`
  field ("work through the method against its contract") is that pattern, so E's refusals would
  be scored as wrong votes and E's difference would measure refusals, not reasoning. The `reason`
  field (one sentence) is the short explanation the page allows. The field is now `evidence`
  ("the contract clauses and the concrete inputs you checked, and what the method returns or
  throws for each. Keep it short."), the page's "evidence behind a result"; the reasoning itself
  stays in adaptive thinking. E therefore tests written evidence before the verdict, a narrower
  analogue of self-consistency's sampled reasoning paths; named as a limit. The runner's
  `selftest` fails if the E prompt asks for reasoning (reason, think, step, work through,
  scratchpad). Any `reasoning_extraction` refusal in the run is still a non-answer and is
  reported by category.
- **Writer [9].** Claude (Opus) writes the methods and Opus is a panel model: named as a limit;
  Opus's results also reported alone; a result that holds for Haiku and Sonnet does not rest on
  Opus.
- **Answer format.** The method is shown with line numbers. Structured output
  (`output_config.format`, a JSON schema): `verdict`
  (`BUG` or `NO_BUG`), `line` (integer or null), `reason` (one sentence). Arm E's schema puts an
  `evidence` string before those three fields (the contract clauses and concrete inputs checked,
  and what the method returns or throws for each; not reasoning, see "Live docs check"). A response that is not schema-valid, or a
  `stop_reason` of `refusal` (category recorded) or `max_tokens`, counts as a wrong vote and is
  reported per arm, kind and method. Inside every vote and k-of-N count a non-answer is `NO_BUG`
  on a bug method and `BUG` with no line on a clean method (NB1). The primary scoring decides each
  clause; as a check, each clause is recomputed after dropping every method that has a non-answer
  in the compared calls, and a clause whose status flips is reported as "depends on non-answers"
  (N3). Transport retries by the SDK (429, 5xx) are logged separately from
  these. Prefill is not available on these models, so the schema is the format control.
- **Model settings [6].** `claude-haiku-5-5`, `claude-sonnet-5-5`, `claude-opus-5-5`. Effort
  pinned to `medium` for all three (`output_config.effort`; the default is `medium` on Haiku 5.5
  and Opus 5.5 and `high` on Sonnet 5.5). Thinking: the parameter is omitted, so all three run
  adaptive thinking, which cannot be switched off on Opus 5.5; the thinking display stays omitted.
  Temperature and other sampling parameters cannot be set
  (`sources/anthropic-messages-api-params-2026-12-02.md`). Per call recorded: returned model id,
  timestamp, `stop_reason`, input, output and cache-read tokens (output includes thinking),
  thinking tokens (`usage.output_tokens_details.thinking_tokens`, from 2026-12-03), the
  SDK version and the machine. `max_tokens` 16,000 for every arm (N3). Facts above from the `claude-api` reference (cached 2026-11-03); the
  live pages (models overview, effort, adaptive thinking, structured outputs, pricing) were saved to
  `sources/` on 2026-12-03 (`sources/anthropic-*-2026-12-03.md`, with the thinking and refusals
  pages) and agree with every fact above; the run follows them where they differ from the
  reference (R12, m10). See "Live docs check, 2026-12-03".
- **Client.** The Anthropic C# SDK 13.4.0 (pinned in the demo's
  `03-routing/Routing/Routing.csproj`) called directly for this run, because effort and the
  output schema are not part of `IChatClient`'s options; the binding is checked against the SDK
  docs before the code is written. Microsoft.Extensions.AI 10.11.0 stays for the article's
  `Task.WhenAll` sample. Package URLs on nuget.org and a permalink to the csproj at the demo's
  public commit go into the Provenance line (R12).
- **Arms.** P0 is B's prompt; F's five prompts P1 to P5 are different from P0 and from each other
  (correctness against the contract, edge cases, a test writer's view, a security reviewer's view,
  "what would break in production"), written before the freeze.
  - B: each model, P0, 5 calls per method. 3 x 32 x 5 = 480 calls.
  - F: Haiku, P1 to P5, one call each. 32 x 5 = 160 calls.
  - E: Haiku, P0 with the `evidence` field first (written evidence before the verdict, on top
    of adaptive thinking), 5 calls per method. 32 x 5 = 160 calls.
  - C: derived from B, no new calls.
  - Total 800 calls, fixed [10]. Call order randomized across arms with a recorded seed; run by
    Marcin with his own key through a resumable run script that never re-issues a call that
    already has a response.
- **Scoring, fixed before the run [3, 12].**
  - A call is right on a bug method when `verdict` is `BUG` and `line` falls inside the method's
    span (a located hit); on a clean method when `verdict` is `NO_BUG`. Verdict-only accuracy is
    reported as a secondary number, and every clause is also reported under it (N1).
  - A vote (N2): first the majority verdict; when it is `BUG` on a bug method, the vote is
    located when at least as many of its `BUG` votes are in span as out of span (so at N = 3,
    NO_BUG / in span / out of span counts as located; a lenient rule, applied to B, C and F alike,
    and said in the text).
  - A: per model, mean per-call accuracy over its 5 B calls, as a fraction (m4). Slot 1, slot 2
    and so on are a model's B calls for a method in the order the run script issued them (m5).
  - Per model in B: the histogram of misses per method (k = 0 to 5); methods with 0 < k < 5 are
    the only ones a vote can change, methods with k = 5 the ones no vote of copies can fix.
  - B5 and B3: majority of calls 1 to 5 and 1 to 3. Net gain of B5 over A = (methods B5 gets
    right) minus 32 x A, in methods (N6); also counted against slot 1 as methods fixed and broken.
  - C: majority of the three models' slot-1 calls (N = 3), against each model's B3 (N = 3).
    The named best model is Opus, fixed now.
  - k-of-N flagging (R7): for B (each model), F and C, a bug method is caught at k when at least k
    of its N calls say `BUG` with a line in span; a clean method is flagged at k when at least k
    calls say `BUG`. Report both per k.
    This is the aggregator in Anthropic's example ("flag the code if they find a problem") and the
    one the verdict will recommend or reject.
  - F: single-call accuracy per prompt, F5 (majority) against the best single prompt, and F's
    k-of-5 curve against Haiku's B k-of-5 curve.
  - E: A_E minus A for Haiku is the difference that written evidence makes on top of adaptive
    thinking (a difference, confounded with output length and answer position); B_E minus A_E is
    the voting difference within E; answer diversity (distinct verdicts in 5 calls)
    per method for B and E.
  - Correlation (the thesis's measure, Knight and Leveson's coincident-failure test transposed,
    R3, R4, N4). Lift of a pair family = (mean over methods of the both-wrong rate) / (product of
    the two mean error rates). Both-wrong rate per method: within a model, k_i(k_i - 1)/20 for
    distinct pairs of its 5 B calls; across models, p_i^X p_i^Y from the two models' B calls;
    across prompts, the same distinct-pair formula over Haiku's 5 F prompts. Pooling: the
    within-model lift is the mean over models with room; the across-model lift is the mean over
    the model pairs where both have room. Lifts are computed over the 20 bug methods (clean
    methods reported separately), because pooling misses and false alarms with different rates
    pushes any lift above 1 on its own (NB3). A bootstrap resample in which a model has no error
    is dropped, and the number dropped is reported (NB2). 90% intervals by bootstrap over methods (2,000
    resamples, seed recorded), for each lift and for the within-minus-across difference. The
    within-model lift tends to exceed the across-model lift for any data (Cauchy-Schwarz, up to
    estimator bias), so that order is reported as a description, never as a test (m1); the test is whether the across-model
    lift exceeds 1. The binomial comparison of v2 is dropped.
- **Room rule [4, 13] (R6, m1).** A model has no room when fewer than 3 of the 32 methods have a
  wrong answer in at least one of its 5 B calls:
  its comparisons are reported as "no room" and do not count for or against the prediction. If
  all three have no room, the article says the task was too easy to test the thesis and uses the
  fallback title. Differences of a few methods out of 32 are reported as counts, without
  significance language; intervals are given only for the lifts. Clause (4) has no room when
  Haiku's B at k = 1 leaves fewer than 2 bug methods uncaught. Clause (3) has no room when fewer
  than two models have room (NB2).
- **Fair baseline [5].** Opus, one call (A for Opus).
- **Confounds [7].** F changes prompt content and diversity together: bounded by each prompt's
  single-call accuracy and F5 against the best single prompt. C changes model and competence
  together: Opus named as best in advance; if Opus's B3 beats C, it is reported as the better
  single reviewer winning (Condorcet), not as support. E changes written evidence, output length
  and answer position together, on top of adaptive thinking: reported as such. Effort is
  equalized across models; thinking depth is not controllable and is reported through thinking
  tokens per call (`score.py`: mean, median and max per arm and model, calls without a count listed).
- **Competing explanations [9].** Self-consistency: arm E, its two differences reported
  separately. A label artifact: removed by tests. Writer bias: see Writer. Shared difficulty: an
  across-model lift above 1 shows that different models miss the same methods more than chance,
  which is Knight and Leveson's finding; the run cannot separate "the methods are hard for
  everyone" from "the reviewers share a blind spot", and the article says so.
- **Carry-over [11].** Each call is independent; no conversation state.
- **Exploratory [12].** Anything noticed after the run (for example, a prompt that refuses) is
  labeled an observation.
- **Kit [14].** In demo `04-parallelization/runs/`: plan and prediction, the frozen set with tests
  and spans, the prompts and schemas, the run script, `calls.jsonl`, the scoring script, results.
  Before the freeze the scoring script runs on synthetic answer sets (all right, all wrong,
  "always BUG", "always NO_BUG", one model perfect, non-answers everywhere, a model with no room)
  and each clause's outcome on them is checked by hand: a clause that cannot fail on any of them,
  or crashes, sends the plan back before any paid call (observation 548); committed before the first call where the checklist
  says so.
- **Prediction [4].** Re-chosen for v3 by Marcin before any call (the v2 choice referenced metrics
  that v3 drops): Marcin, 2026-12-02, "Proposed v3 (Recommended)", over the alternative "models
  share it too". Wording Claude's, choice his (recorded deviation, as before); copied unchanged
  into the kit before the first call. Each clause is reported held or failed next to its result: (1) for each model with room, more of its missed methods have k = 5 than 0 < k < 5;
  (2) B5's net gain over A is at most 1 method for each model with room; (3) different models also
  miss the same bug methods more than chance: the across-model lift over the 20 bug methods has
  its 90% interval above 1
  (Marcin, 2026-12-02: "Models share misses (Recommended)", replacing the v3 clause "the
  within-model lift is higher than the across-model lift", which cannot fail by construction);
  (4) at k = 1, F catches at least 2 more bug methods than Haiku's B, while flagging at most 2 more
  clean methods (m2); (5) C beats Haiku's B3 by at least 2 methods and does not beat Opus's B3.
  Proved wrong if (1) fails for a majority of the models with room (m3), or (3) fails.
- **Cost.** 800 calls, `max_tokens` 16,000 as a cap (calls rarely use it). Estimate from list prices (Haiku 5.5 $0.10/$0.50, Sonnet 5.5 $2/$10, Opus 5.5
  $4/$20 per MTok input/output; `claude-api` reference cached 2026-11-03; the same on the live pricing page,
  `sources/anthropic-pricing-2026-12-03.md`, Haiku's rate for prompts up to 100,000 tokens)
  and about 1,200 input and 1,500 output tokens per call including thinking: about $6 for Opus's
  160 calls, $3 for Sonnet's, under $1 for Haiku's 480. Recorded from usage after the run.
- **Schedule (date 2026-12-23).** Set, tests and spans, subagent pass: 12-03 to 12-04. Marcin's
  read-through and the freeze: 12-05. Runner and scoring script on synthetic answers: 12-05. Run:
  12-06 or 12-07. Outline revised from the results (step 5): 12-08.

Included runs (none run yet):

- B: 3 models x 32 methods x 5, prompt P0: in, planned.
- F: Haiku x 32 methods x prompts P1 to P5: in, planned.
- E: Haiku with an evidence field x 32 methods x 5: in, planned.
- v1 routing-ticket design: out, retired 2026-12-02 (P2, P4).
