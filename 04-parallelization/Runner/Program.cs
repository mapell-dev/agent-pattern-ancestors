// Review run for part 4 (parallelization): 800 calls, resumable.
//   dotnet run --project 04-parallelization/Runner -- plan            writes runs/review/plan.jsonl and a sample request
//   dotnet run --project 04-parallelization/Runner -- run [--parallel 4] [--limit N] [--dry]
//   dotnet run --project 04-parallelization/Runner -- selftest        no network: checks the request on the wire and the parsing
// Run from the repository root. `run` needs ANTHROPIC_API_KEY in the environment; the key is never written anywhere.
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Anthropic;
using Anthropic.Models.Messages;

const int OrderSeed = 20261206;
const int MaxTokens = 16_000;
string[] models = ["claude-haiku-5-5", "claude-sonnet-5-5", "claude-opus-5-5"];
const string Haiku = "claude-haiku-5-5";

var root = Path.Combine("04-parallelization", "runs", "review");
if (!Directory.Exists(root))
{
    Console.Error.WriteLine("Run from the repository root.");
    return 2;
}

var methods = JsonNode.Parse(File.ReadAllText(Path.Combine("04-parallelization", "set", "manifest.json")))!.AsArray()
    .Select(m => (Id: (string)m!["id"]!, Text: (string)m["text"]!))
    .ToList();
string Prompt(string name) => File.ReadAllText(Path.Combine(root, "prompts", name + ".txt")).Trim();
string Schema(string name) => File.ReadAllText(Path.Combine(root, "schemas", name + ".json"));
var planPath = Path.Combine(root, "plan.jsonl");
var callsPath = Path.Combine(root, "calls.jsonl");
var transportPath = Path.Combine(root, "transport.jsonl");
var json = new JsonSerializerOptions { WriteIndented = false };

switch (args.FirstOrDefault())
{
    case "plan":
        return WritePlan();
    case "selftest":
        return await SelfTest();
    case "run":
        return await Run(
            IntArg("--parallel") ?? 4,
            IntArg("--limit") ?? int.MaxValue,
            args.Contains("--dry"));
    default:
        Console.Error.WriteLine("Usage: plan | selftest | run [--parallel N] [--limit N] [--dry]");
        return 2;
}

int? IntArg(string name)
{
    int i = Array.IndexOf(args, name);
    return i >= 0 && i + 1 < args.Length ? int.Parse(args[i + 1], CultureInfo.InvariantCulture) : null;
}

int WritePlan()
{
    if (File.Exists(callsPath))
    {
        Console.Error.WriteLine("calls.jsonl exists: the plan is frozen once any call was made.");
        return 1;
    }

    var units = new List<(string Arm, string Model, string Prompt, string Method)>();
    foreach (var model in models)
    {
        foreach (var (id, _) in methods)
        {
            for (int k = 0; k < 5; k++)
            {
                units.Add(("B", model, "P0", id));
            }
        }
    }

    foreach (var (id, _) in methods)
    {
        for (int p = 1; p <= 5; p++)
        {
            units.Add(("F", Haiku, $"P{p}", id));
        }

        for (int k = 0; k < 5; k++)
        {
            units.Add(("E", Haiku, "P0", id));
        }
    }

    var rng = new Random(OrderSeed);
    var order = units.OrderBy(_ => rng.Next()).ToList();
    var slots = new Dictionary<string, int>();
    using var writer = new StreamWriter(planPath);
    for (int i = 0; i < order.Count; i++)
    {
        var u = order[i];
        string key = $"{u.Arm}|{u.Model}|{u.Method}";
        int slot = slots[key] = slots.GetValueOrDefault(key) + 1;
        string id = $"{i + 1:D3}-{u.Arm}-{u.Model}-{u.Prompt}-{u.Method}-{slot}";
        writer.WriteLine(JsonSerializer.Serialize(new { id, order = i + 1, arm = u.Arm, model = u.Model, prompt = u.Prompt, method = u.Method, slot }, json));
    }

    writer.Flush();
    var sample = Build(new Call("sample", 0, "E", Haiku, "P0", methods[0].Id, 1));
    File.WriteAllText(Path.Combine(root, "request-sample.json"), JsonSerializer.Serialize(new
    {
        model = sample.Model.Raw(),
        max_tokens = sample.MaxTokens,
        system = Prompt("P0") + "\n\n" + Prompt("answer") + "\n\n" + Prompt("E"),
        user = UserText(methods[0].Text),
        effort = "medium",
        schema = JsonNode.Parse(Schema("answer-evidence")),
        thinking = "omitted (adaptive)",
    }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"{order.Count} calls planned (seed {OrderSeed}): {planPath}");
    return 0;
}

async Task<int> Run(int parallel, int limit, bool dry)
{
    var plan = File.ReadAllLines(planPath).Select(l => JsonSerializer.Deserialize<Call>(l, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!).ToList();
    var answered = File.Exists(callsPath)
        ? File.ReadAllLines(callsPath).Select(l => JsonNode.Parse(l)!).Where(n => n["response"] is not null).Select(n => (string)n["id"]!).ToHashSet()
        : [];
    var pending = plan.Where(c => !answered.Contains(c.Id)).OrderBy(c => c.Order).Take(limit).ToList();
    Console.WriteLine($"{plan.Count} planned, {answered.Count} answered, running {pending.Count} with {parallel} in parallel.");
    if (dry)
    {
        Console.WriteLine($"Dry run: next would be {pending.FirstOrDefault()?.Id ?? "none"}.");
        return 0;
    }

    // The SDK sends no key header when the variable is unset, and every call fails with 401 (2026-12-03).
    if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")))
    {
        Console.Error.WriteLine("ANTHROPIC_API_KEY is not set in this shell. No call was made.");
        return 2;
    }

    var currentCall = new AsyncLocal<string?>();
    var fileLock = new object();
    var client = new AnthropicClient
    {
        MaxRetries = 6,
        Handlers = [new TransportLog(transportPath, currentCall, fileLock)],
    };
    var environment = new
    {
        sdk = typeof(AnthropicClient).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
        dotnet = RuntimeInformation.FrameworkDescription,
        os = RuntimeInformation.OSDescription,
        arch = RuntimeInformation.ProcessArchitecture.ToString(),
    };

    int done = 0;
    using var authFailed = new CancellationTokenSource();
    await Parallel.ForEachAsync(pending, new ParallelOptions { MaxDegreeOfParallelism = parallel }, async (call, ct) =>
    {
        if (authFailed.IsCancellationRequested)
        {
            return;  // a rejected key fails every call: stop issuing them, leave the rest pending
        }

        currentCall.Value = call.Id;
        var started = DateTimeOffset.UtcNow;
        object record;
        try
        {
            var message = await client.Messages.Create(Build(call), ct);
            string text = string.Concat(message.Content.Select(b => b.Value).OfType<TextBlock>().Select(t => t.Text));
            record = new
            {
                id = call.Id,
                order = call.Order,
                arm = call.Arm,
                model = call.Model,
                prompt = call.Prompt,
                method = call.Method,
                slot = call.Slot,
                started = started.ToString("O"),
                finished = DateTimeOffset.UtcNow.ToString("O"),
                response = new
                {
                    model = message.Model.Raw(),
                    stop_reason = message.StopReason?.Raw(),
                    refusal_category = message.StopDetails?.Category?.Raw(),
                    input_tokens = message.Usage.InputTokens,
                    output_tokens = message.Usage.OutputTokens,
                    thinking_tokens = message.Usage.OutputTokensDetails?.ThinkingTokens,
                    cache_read_input_tokens = message.Usage.CacheReadInputTokens,
                    cache_creation_input_tokens = message.Usage.CacheCreationInputTokens,
                    text,
                },
                environment,
            };
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            if (e is Anthropic.Exceptions.AnthropicUnauthorizedException)
            {
                authFailed.Cancel();
            }

            record = new
            {
                id = call.Id,
                order = call.Order,
                arm = call.Arm,
                model = call.Model,
                prompt = call.Prompt,
                method = call.Method,
                slot = call.Slot,
                started = started.ToString("O"),
                finished = DateTimeOffset.UtcNow.ToString("O"),
                error = $"{e.GetType().Name}: {e.Message}",
                environment,
            };
        }

        lock (fileLock)
        {
            File.AppendAllText(callsPath, JsonSerializer.Serialize(record, json) + "\n");
            done++;
            if (done % 20 == 0 || done == pending.Count)
            {
                Console.WriteLine($"{done}/{pending.Count}");
            }
        }
    });

    var answeredNow = File.ReadAllLines(callsPath).Select(l => JsonNode.Parse(l)!).Where(n => n["response"] is not null).Select(n => (string)n["id"]!).ToHashSet();
    int open = plan.Count(c => !answeredNow.Contains(c.Id));
    if (authFailed.IsCancellationRequested)
    {
        Console.Error.WriteLine("Stopped: the API rejected the key (401). Check ANTHROPIC_API_KEY and run again.");
        return 3;
    }

    Console.WriteLine($"Done. Planned calls without a response (re-run to retry them): {open} of {plan.Count}.");
    return 0;
}

async Task<int> SelfTest()
{
    var canned = """
        {"id":"msg_test","type":"message","role":"assistant","model":"claude-haiku-5-5-test",
         "content":[{"type":"text","text":"{\"evidence\":\"a\",\"verdict\":\"BUG\",\"line\":7,\"reason\":\"r\"}"}],
         "stop_reason":"end_turn","stop_sequence":null,
         "usage":{"input_tokens":11,"output_tokens":22,"cache_read_input_tokens":3,"cache_creation_input_tokens":0,"output_tokens_details":{"thinking_tokens":15}}}
        """;
    var capture = new Capture(canned);
    var client = new AnthropicClient { ApiKey = "selftest-not-a-key", MaxRetries = 0, Handlers = [capture] };
    var message = await client.Messages.Create(Build(new Call("selftest", 0, "E", Haiku, "P0", methods[0].Id, 1)));
    var body = JsonNode.Parse(capture.Body!)!;
    Console.WriteLine(body.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
    string text = string.Concat(message.Content.Select(b => b.Value).OfType<TextBlock>().Select(t => t.Text));
    var checks = new (string Name, bool Ok)[]
    {
        ("model", (string?)body["model"] == Haiku),
        ("max_tokens", (int?)body["max_tokens"] == MaxTokens),
        ("effort medium", (string?)body["output_config"]?["effort"] == "medium"),
        ("format json_schema", (string?)body["output_config"]?["format"]?["type"] == "json_schema"),
        ("schema evidence first", body["output_config"]?["format"]?["schema"]?["required"]?[0]?.ToString() == "evidence"),
        // reasoning_extraction refusals (sources/anthropic-refusals-and-fallback-2026-12-03.md): E must not ask for reasoning.
        ("E asks for no reasoning", !System.Text.RegularExpressions.Regex.IsMatch(Prompt("E"), "reason|think|step|work through|scratchpad", System.Text.RegularExpressions.RegexOptions.IgnoreCase)),
        ("no thinking field", body["thinking"] is null),
        ("no sampling fields", body["temperature"] is null && body["top_p"] is null && body["top_k"] is null),
        ("system has answer rules", body["system"]?.ToString().Contains("Answer BUG") == true),
        ("user is numbered", body["messages"]?[0]?["content"]?.ToString().Contains(" 1  ") == true),
        ("parsed text", text.Contains("\"line\":7")),
        ("parsed stop_reason", message.StopReason?.Raw() == "end_turn"),
        ("parsed usage", message.Usage.OutputTokens == 22 && message.Usage.CacheReadInputTokens == 3),
        ("parsed thinking_tokens", message.Usage.OutputTokensDetails?.ThinkingTokens == 15),
        ("parsed model", message.Model.Raw() == "claude-haiku-5-5-test"),
    };
    var unauthorized = new AnthropicClient
    {
        ApiKey = "selftest-not-a-key",
        MaxRetries = 0,
        Handlers = [new Capture(
        """{"type":"error","error":{"type":"authentication_error","message":"x-api-key header is required"}}""", System.Net.HttpStatusCode.Unauthorized)]
    };
    Exception? caught = null;
    try { await unauthorized.Messages.Create(Build(new Call("selftest-401", 0, "B", Haiku, "P0", methods[0].Id, 1))); }
    catch (Exception e) { caught = e; }
    checks = [.. checks, ("401 is AnthropicUnauthorizedException", caught is Anthropic.Exceptions.AnthropicUnauthorizedException)];
    foreach (var (name, ok) in checks)
    {
        Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {name}");
    }

    return checks.All(c => c.Ok) ? 0 : 1;
}

MessageCreateParams Build(Call call)
{
    bool evidence = call.Arm == "E";
    string system = Prompt(call.Prompt) + "\n\n" + Prompt("answer") + (evidence ? "\n\n" + Prompt("E") : "");
    var schema = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(Schema(evidence ? "answer-evidence" : "answer"))!;
    return new MessageCreateParams
    {
        Model = call.Model,
        MaxTokens = MaxTokens,
        System = system,
        Messages = [new UserMessageParam { Content = UserText(methods.Single(m => m.Id == call.Method).Text) }],
        OutputConfig = new OutputConfig { Effort = Effort.Medium, Format = new JsonOutputFormat { Schema = schema } },
    };
}

static string UserText(string method)
{
    var numbered = method.Split('\n').Select((line, i) => $"{i + 1,2}  {line}".TrimEnd());
    return "```csharp\n" + string.Join("\n", numbered) + "\n```";
}

internal sealed record Call(string Id, int Order, string Arm, string Model, string Prompt, string Method, int Slot);

/// <summary>Self-test only: records the request body and answers with a canned response, no network.</summary>
internal sealed class Capture(string response, System.Net.HttpStatusCode status = System.Net.HttpStatusCode.OK) : DelegatingHandler
{
    public string? Body { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Body = await request.Content!.ReadAsStringAsync(cancellationToken);
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(response, Encoding.UTF8, "application/json"),
        };
    }
}

/// <summary>Logs every HTTP attempt that fails or is retried, so transport retries are kept apart from answers.</summary>
internal sealed class TransportLog(string path, AsyncLocal<string?> currentCall, object fileLock) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var started = DateTimeOffset.UtcNow;
        try
        {
            var response = await base.SendAsync(request, cancellationToken);
            if ((int)response.StatusCode >= 400)
            {
                Write(new { call = currentCall.Value, started = started.ToString("O"), status = (int)response.StatusCode });
            }

            return response;
        }
        catch (Exception e)
        {
            Write(new { call = currentCall.Value, started = started.ToString("O"), exception = $"{e.GetType().Name}: {e.Message}" });
            throw;
        }
    }

    private void Write(object entry)
    {
        lock (fileLock)
        {
            File.AppendAllText(path, JsonSerializer.Serialize(entry) + "\n");
        }
    }
}
