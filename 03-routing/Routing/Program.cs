using System.Text.Json;
using Anthropic;
using Microsoft.Extensions.AI;
using Routing;
using Shared;

// dotnet run                        scripted model: shows the mechanics, free, no key
// dotnet run -- --real [N]          a real model through the API (ANTHROPIC_API_KEY), N runs per ticket, costs money
// dotnet run -- --claude-cli [N]    a real model through Claude Code (`claude -p`, your subscription), N runs per ticket
// The model comes from ROUTING_MODEL (default claude-haiku-5-5 for the API, haiku for the CLI).
// ROUTING_POLICY=disjoint uses the rewritten team descriptions (Routers.Policy); ROUTING_TICKETS=boundary or clear
// runs only that half of the test set.
// dotnet run -- --keyword [tickets.json]          the deterministic keyword baseline, no model
// dotnet run -- --heldout N tickets.json out.jsonl  the held-out run (runs/HELDOUT-PLAN.md), Claude Code CLI, N runs
//   add --api for the same run through the plain API (runs/HELDOUT-API-PLAN.md, ANTHROPIC_API_KEY)
if (args.Contains("--keyword"))
{
    var extra = args.Length > 1 ? System.Text.Json.JsonSerializer.Deserialize<List<HeldOut.HeldOutTicket>>(
        File.ReadAllText(args[1]), new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))! : [];
    foreach (var t in Tickets.All) Console.WriteLine($"old  {(t.Boundary ? "boundary" : "clear   ")} expected {t.Expected,-9} keyword {KeywordRouter.Route(t.Text),-9} {t.Text}");
    foreach (var t in extra) Console.WriteLine($"held {t.Id} {t.Pair,-17} keyword {KeywordRouter.Route(t.Text),-9} {t.Text}");
    return;
}
if (args.Contains("--heldout"))
{
    var api = args.Contains("--api");
    if (api && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
    {
        Console.Error.WriteLine("--heldout --api needs ANTHROPIC_API_KEY in the environment.");
        Environment.ExitCode = 1;
        return;
    }
    var heldOutModel = Environment.GetEnvironmentVariable("ROUTING_MODEL") ?? (api ? "claude-haiku-5-5" : "haiku");
    IChatClient heldOutClient = api ? new AnthropicClient().AsIChatClient(heldOutModel) : new ClaudeCliChatClient(heldOutModel);
    await HeldOut.RunAsync(heldOutClient, args[2], args[3], int.Parse(args[1]), seed: 20261111);
    return;
}

var cli = args.Contains("--claude-cli");
var real = cli || args.Contains("--real");
var repeat = real && args.Length > 1 && int.TryParse(args[^1], out var n) ? n : 1;

if (!real)
{
    var shape1 = new ScriptedChatClient(prompt => Find(prompt).ScriptedLabel);
    var shape2 = new ScriptedChatClient(prompt => Find(prompt).ScriptedJson);

    Console.WriteLine("Scripted model. The answers are fixed in Tickets.cs; this run shows what each shape does with them.\n");
    Console.WriteLine("Shape 1: the model names the route");
    foreach (var t in Tickets.All)
    {
        string outcome;
        try
        {
            var route = await Routers.ModelNamesTheRoute(shape1, Enum.GetNames<Team>(), t.Text);
            outcome = route == t.Expected.ToString() ? "ok" : $"MISROUTED to {route}, no error";
        }
        catch (KeyNotFoundException e) { outcome = $"CRASH: {e.Message}"; }
        Console.WriteLine($"  {t.Expected,-9} {Show(t.ScriptedLabel),-44} {outcome}");
    }

    Console.WriteLine("\nShape 2: the model writes the field, code routes it");
    foreach (var t in Tickets.All)
    {
        var team = await Routers.ModelWritesTheField(shape2, t.Text, Team.Other);
        var outcome = team == t.Expected ? "ok"
            : team == Team.Other ? "sent to Other: a person sees it"
            : $"MISROUTED to {team}, no error";
        Console.WriteLine($"  {t.Expected,-9} {Show(t.ScriptedJson),-44} {outcome,-32} -> {Routers.Handle(team)}");
    }

    var schema = (shape2.LastOptions?.ResponseFormat as ChatResponseFormatJson)?.Schema;
    Console.WriteLine($"\nSchema sent with shape 2: {(schema is { } s ? JsonSerializer.Serialize(s) : "none")}");
    Console.WriteLine("\nThe fourth-route experiment (does adding Refunds move other tickets?) needs a real model: --real.");
    return;
}

if (!cli && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
{
    Console.Error.WriteLine("--real needs ANTHROPIC_API_KEY in the environment. Use --claude-cli to run on your Claude subscription instead.");
    Environment.ExitCode = 1;
    return;
}

var model = Environment.GetEnvironmentVariable("ROUTING_MODEL") ?? (cli ? "haiku" : "claude-haiku-5-5");
IChatClient client = cli ? new ClaudeCliChatClient(model) : new AnthropicClient().AsIChatClient(model);
var only = Environment.GetEnvironmentVariable("ROUTING_TICKETS");
var tickets = Tickets.All.Where(t => only switch { "boundary" => t.Boundary, "clear" => !t.Boundary, _ => true }).ToList();
Console.WriteLine($"Real model {model} via {(cli ? "Claude Code CLI" : "the Anthropic API")}, {repeat} run(s) per ticket, "
    + $"{tickets.Count} tickets ({only ?? "all"}), policy {Environment.GetEnvironmentVariable("ROUTING_POLICY") ?? "original"}:");
Console.WriteLine(Routers.Policy(Enum.GetNames<TeamWithRefunds>()));
if (cli) Console.WriteLine("Note: each CLI call carries Claude Code's own context, so this is close to, not the same as, a plain API call.");
Console.WriteLine();

var rows = new List<(Ticket T, List<string> Three1, List<string> Four1, List<string> Three2, List<string> Four2)>();
foreach (var t in tickets)
{
    var three1 = new List<string>(); var four1 = new List<string>(); var three2 = new List<string>(); var four2 = new List<string>();
    rows.Add((t, three1, four1, three2, four2));
    for (var i = 0; i < repeat; i++)
    {
        three1.Add(await Try(() => Routers.ModelNamesTheRoute(client, Enum.GetNames<Team>(), t.Text)));
        four1.Add(await Try(() => Routers.ModelNamesTheRoute(client, Enum.GetNames<TeamWithRefunds>(), t.Text)));
        three2.Add((await Routers.ModelWritesTheField(client, t.Text, Team.Other)).ToString());
        four2.Add((await Routers.ModelWritesTheField(client, t.Text, TeamWithRefunds.Other)).ToString());
    }
    // A ticket whose right team did not change when Refunds was added, but which the model sent to Refunds.
    var unchanged = t.Expected.ToString() == t.ExpectedWithRefunds.ToString();
    string Pulled(List<string> four) => unchanged && four.Contains(nameof(TeamWithRefunds.Refunds)) ? "  PULLED INTO REFUNDS" : "";
    string Varied(params List<string>[] runs) => runs.Any(r => r.Distinct().Count() > 1) ? "  varies between identical runs" : "";
    Console.WriteLine($"{t.Text}");
    Console.WriteLine($"  expected {t.Expected} / {t.ExpectedWithRefunds}");
    Console.WriteLine($"  shape 1: {string.Join(",", three1)} / {string.Join(",", four1)}{Pulled(four1)}{Varied(three1, four1)}");
    Console.WriteLine($"  shape 2: {string.Join(",", three2)} / {string.Join(",", four2)}{Pulled(four2)}{Varied(three2, four2)}");
}

// Summary: right answers (clear / boundary tickets), answers pulled into the new Refunds team on tickets whose
// right team did not change ("pulled"), tickets whose answers varied across identical runs, crashes.
// Not a "moved" count: answers already vary between identical runs, so a difference between the two configurations
// is not by itself an effect of adding the route.
Console.WriteLine("\nSummary                      right (clear)  right (boundary)  pulled  varied  crashes");
foreach (var (name, pick, expected) in new (string, Func<int, List<string>>, Func<Ticket, string>)[]
{
    ("shape 1, three teams", i => rows[i].Three1, t => t.Expected.ToString()),
    ("shape 1, with Refunds", i => rows[i].Four1, t => t.ExpectedWithRefunds.ToString()),
    ("shape 2, three teams", i => rows[i].Three2, t => t.Expected.ToString()),
    ("shape 2, with Refunds", i => rows[i].Four2, t => t.ExpectedWithRefunds.ToString()),
})
{
    int Right(bool boundary) => Enumerable.Range(0, rows.Count).Where(i => rows[i].T.Boundary == boundary)
        .Sum(i => pick(i).Count(r => r == expected(rows[i].T)));
    int Total(bool boundary) => rows.Count(r => r.T.Boundary == boundary) * repeat;
    var pulled = Enumerable.Range(0, rows.Count)
        .Where(i => rows[i].T.Expected.ToString() == rows[i].T.ExpectedWithRefunds.ToString())
        .Sum(i => pick(i).Count(r => r == nameof(TeamWithRefunds.Refunds)));
    var varied = Enumerable.Range(0, rows.Count).Count(i => pick(i).Distinct().Count() > 1);
    var crashes = Enumerable.Range(0, rows.Count).Sum(i => pick(i).Count(r => r == "CRASH"));
    Console.WriteLine($"{name,-28} {Right(false),3}/{Total(false),-10} {Right(true),3}/{Total(true),-13} {pulled,6}  {varied,6}  {crashes,7}");
}

static async Task<string> Try(Func<Task<string>> route)
{
    try { return await route(); }
    catch (KeyNotFoundException) { return "CRASH"; }
}

static Ticket Find(string prompt) => Tickets.All.Single(t => prompt.Contains(t.Text));

static string Show(string reply) => $"'{reply}'";
