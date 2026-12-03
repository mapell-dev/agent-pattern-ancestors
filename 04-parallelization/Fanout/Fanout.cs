using Microsoft.Extensions.AI;

namespace Fanout;

/// <summary>One claim a worker found, about one item (a model, a paper, a file).</summary>
public sealed record Finding(string Item, string Claim, bool Verified);

/// <summary>A worker's answer for its part: its own findings, and notes it thinks belong to another part.</summary>
public sealed record PartReport(List<Finding> Findings, List<string> ForOtherParts);

/// <summary>What the master gets back from a merge.</summary>
public sealed record Merged(
    List<Finding> Findings,           // one per item
    List<string> MissingParts,        // parts that sent nothing usable
    List<string> NeedsAnOwner,        // notes a worker wrote for another part
    List<string> Disagreements);      // items two parts reported differently

public static class Sectioning
{
    /// <summary>
    /// The master's split: one call per part, all at once, each with its own prompt.
    /// A part whose answer doesn't parse comes back as null, so the merge can see it's missing.
    /// </summary>
    public static async Task<PartReport?[]> FanOutAsync(IChatClient model, string task, IReadOnlyList<string> parts) =>
        await Task.WhenAll(parts.Select(async part =>
        {
            var reply = await model.GetResponseAsync<PartReport>(
                $"{task}\nYour part: {part}. Report findings for your part only. "
                + "If you find something that belongs to another part, put it in ForOtherParts.");
            return reply.TryGetResult(out var report) ? report : null;
        }));

    /// <summary>The merge agent code often writes: concatenate whatever came back.</summary>
    public static List<Finding> Concatenate(IEnumerable<PartReport?> reports) =>
        reports.OfType<PartReport>().SelectMany(r => r.Findings).ToList();

    /// <summary>
    /// The merge as EIP's Aggregator writes it down: which answers belong together (one item),
    /// when the set is complete (every part answered), and how to combine them (a verified claim wins,
    /// and a disagreement is reported, not settled by whoever answered last).
    /// </summary>
    public static Merged Aggregate(IReadOnlyList<string> parts, IReadOnlyList<PartReport?> reports)
    {
        var missing = parts.Where((_, i) => reports[i] is null).ToList();
        var answered = reports.OfType<PartReport>().ToList();
        var byItem = answered.SelectMany(r => r.Findings).GroupBy(f => f.Item).ToList();
        return new Merged(
            byItem.Select(g => g.OrderByDescending(f => f.Verified).First()).ToList(),
            missing,
            answered.SelectMany(r => r.ForOtherParts).ToList(),
            byItem.Where(g => g.Select(f => (f.Claim, f.Verified)).Distinct().Count() > 1).Select(g => g.Key).ToList());
    }
}

public static class Voting
{
    /// <summary>Ask every voter the same question at once and take the most common answer.</summary>
    public static async Task<string> MajorityAsync(IReadOnlyList<IChatClient> voters, string question)
    {
        var answers = await Task.WhenAll(voters.Select(v => v.GetResponseAsync(question)));
        return answers.Select(a => a.Text.Trim())
            .GroupBy(a => a)
            .OrderByDescending(g => g.Count())
            .First().Key; // exact text only; a tie goes to the answer seen first, and a real vote needs a tie rule of its own
    }
}
