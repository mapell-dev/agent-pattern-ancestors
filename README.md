# Agent pattern ancestors

Runnable C# demos for a blog series that takes the agent patterns from Anthropic's
["Building effective agents"](https://www.anthropic.com/engineering/building-effective-agents) (2024)
and finds the older design pattern each one descends from: Gang of Four (1994), POSA (1996 to 2007),
Enterprise Integration Patterns (2003).

One folder per article. Each demo runs by default on a scripted fake chat client: deterministic,
free, no API key. The fake shows what a pattern does with each kind of answer. It cannot show how
often a real model gives that answer, so every demo also has a real-model mode.

## Requirements

.NET 10 SDK (pinned in `global.json`).

## 03-routing

Routing is EIP's Content-Based Router with a model in it. The demo builds it in two shapes over one
labeled test set (`Tickets.cs`):

1. **The model names the route** (`Routers.ModelNamesTheRoute`): the code looks the label up and trusts it.
2. **The model writes the field, code routes it** (`Routers.ModelWritesTheField`): the model returns one
   value from a closed enum through `IChatClient.GetResponseAsync<T>`, and a `switch` with a default arm routes it.

```bash
dotnet run --project 03-routing/Routing          # scripted model
dotnet test                                        # one test per failure case
ANTHROPIC_API_KEY=... dotnet run --project 03-routing/Routing -- --real 3   # real model, 3 runs per ticket (costs money)
```

The real-model run also adds a fourth team (Refunds) and marks every ticket whose right answer did not
change but whose route did. Set `ROUTING_MODEL` to change the model (default `claude-haiku-5-5`).

## 04-parallelization

Parallelization is POSA's Master-Slave (1996) for voting, and EIP's Splitter and Aggregator (2003) for
sectioning. `Fanout/` fans one task out to parts with `Task.WhenAll` and merges the answers two ways:
by concatenation, and by an aggregator that decides which answers belong together, when the set is
complete, and how to combine them. `Voting.MajorityAsync` asks several reviewers one question and takes
the majority.

```bash
dotnet run --project 04-parallelization/Fanout     # scripted model: both merges on the same answers
dotnet test 04-parallelization/Fanout.Tests        # seams 1 and 3, a part that does not parse, a part that throws, two votes
```

The real-model part is the review run in `04-parallelization/runs/review/`: 32 C# methods with planted
bugs proven by tests, three models, 800 calls, with its plan, records and scoring (its own README).

## License

MIT
