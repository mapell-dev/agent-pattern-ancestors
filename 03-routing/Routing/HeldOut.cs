using System.Text.Json;
using Microsoft.Extensions.AI;

namespace Routing;

/// <summary>
/// The held-out run (runs/HELDOUT-PLAN.md): new boundary tickets, both policies, both shapes, three teams,
/// every call in one seeded random order, one JSON line per call written as it happens so a stopped run resumes.
/// </summary>
public static class HeldOut
{
    public record HeldOutTicket(string Id, string Text, string Pair);
    public record Call(string Id, string Policy, int Shape, int Run);

    public static List<T> Shuffle<T>(IReadOnlyList<T> items, int seed)
    {
        var list = items.ToList();
        var random = new Random(seed);
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }

    public static async Task RunAsync(IChatClient client, string ticketsPath, string outPath, int runs, int seed)
    {
        var tickets = JsonSerializer.Deserialize<List<HeldOutTicket>>(File.ReadAllText(ticketsPath), Json)!;
        var calls = Shuffle(
            (from t in tickets from policy in new[] { "original", "disjoint" } from shape in new[] { 1, 2 }
             from run in Enumerable.Range(1, runs) select new Call(t.Id, policy, shape, run)).ToList(), seed);
        var done = File.Exists(outPath)
            ? File.ReadAllLines(outPath).Select(l => JsonSerializer.Deserialize<Call>(l, Json)!).ToHashSet()
            : [];
        var recorder = new ModelIdRecorder(client);
        var text = tickets.ToDictionary(t => t.Id, t => t.Text);
        var index = 0;
        foreach (var call in calls)
        {
            index++;
            if (done.Contains(call)) continue;
            Routers.Disjoint = call.Policy == "disjoint";
            string answer;
            try
            {
                answer = call.Shape == 1
                    ? await Routers.ModelNamesTheRoute(recorder, Enum.GetNames<Team>(), text[call.Id])
                    : (await Routers.ModelWritesTheField(recorder, text[call.Id], Team.Other)).ToString();
            }
            catch (KeyNotFoundException) { answer = "CRASH"; }
            var line = JsonSerializer.Serialize(new
            {
                call.Id, call.Policy, call.Shape, call.Run, Answer = answer, ModelId = recorder.LastModelId,
                Order = index, At = DateTimeOffset.UtcNow,
            }, Json);
            File.AppendAllText(outPath, line + "\n");
            Console.WriteLine($"{index,3}/{calls.Count} {call.Id} {call.Policy,-8} shape {call.Shape} run {call.Run}: {answer}");
        }
    }

    static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    sealed class ModelIdRecorder(IChatClient inner) : DelegatingChatClient(inner)
    {
        public string? LastModelId { get; private set; }

        public override async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        {
            var response = await base.GetResponseAsync(messages, options, cancellationToken);
            LastModelId = response.ModelId;
            return response;
        }
    }
}
