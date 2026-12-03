using Microsoft.Extensions.AI;

namespace Fanout;

/// <summary>One claim a worker found, about one item (a model, a paper, a file).</summary>
public sealed record Finding(string Item, string Claim, bool Verified);

/// <summary>A worker's answer for its part: its own findings, and notes it thinks belong to another part.</summary>
public sealed record PartReport(List<Finding> Findings, List<string> ForOtherParts);

/// <summary>What one part sent back: its report, or why there isn't one.</summary>
public sealed record PartResult(PartReport? Report, string? Why);

/// <summary>What the master gets back from a merge.</summary>
public sealed record Merged(
    List<Finding> Findings,           // one per item
    List<string> MissingParts,        // parts that sent nothing usable, each with the reason
    List<string> NeedsAnOwner,        // notes a worker wrote for another part
    List<string> Disagreements);      // items two parts reported differently

public static class Sectioning
{
    /// <summary>
    /// The master's split: one call per part, all at once, each with its own prompt.
    /// A part that fails, misses the deadline or doesn't parse comes back with no report and the reason,
    /// so the merge can see it's missing and why, and the other parts still count.
    /// </summary>
    public static async Task<PartResult[]> FanOutAsync(
        IChatClient model, string task, IReadOnlyList<string> parts, CancellationToken deadline = default) =>
        await Task.WhenAll(parts.Select(async part =>
        {
            try
            {
                var reply = await model.GetResponseAsync<PartReport>(
                    $"{task}\nYour part: {part}. Report findings for your part only. "
                    + "If you find something that belongs to another part, put it in ForOtherParts.",
                    cancellationToken: deadline);
                return reply.TryGetResult(out var report) ? new PartResult(report, null) : new PartResult(null, "did not parse");
            }
            catch (Exception e) // a 429, a timeout, the deadline, a bad key: this part is missing, with its reason
            {
                // one token is both the deadline and the caller's cancel: a cancelled fan-out comes back with every unfinished part missing
                // ponytail: no retry; add one with backoff per part, and CancellationTokenSource.CreateLinkedTokenSource to tell cancel from deadline
                return new PartResult(null, e.Message);
            }
        }));

    /// <summary>The merge agent code often writes: concatenate whatever came back.</summary>
    public static List<Finding> Concatenate(IEnumerable<PartResult> results) =>
        results.Select(r => r.Report).OfType<PartReport>().SelectMany(r => r.Findings).ToList();

    /// <summary>
    /// The merge as EIP's Aggregator writes it down: which answers belong together (one item),
    /// when the set is complete (every part answered), and how to combine them (a verified claim wins,
    /// and a disagreement is reported, not settled by whoever answered last).
    /// </summary>
    public static Merged Aggregate(IReadOnlyList<string> parts, IReadOnlyList<PartResult> results)
    {
        // ponytail: Zip stops at the shorter list; FanOutAsync returns one result per part, check lengths if callers vary
        var missing = parts.Zip(results).Where(p => p.Second.Report is null).Select(p => $"{p.First}: {p.Second.Why}").ToList();
        var answered = results.Select(r => r.Report).OfType<PartReport>().ToList();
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
        // no catch: one voter that fails fails the whole vote; a real vote counts the voters that answered
        var answers = await Task.WhenAll(voters.Select(v => v.GetResponseAsync(question)));
        return answers.Select(a => a.Text.Trim())
            .GroupBy(a => a)
            .OrderByDescending(g => g.Count())
            .First().Key; // exact text only; a tie goes to the answer seen first, and a real vote needs a tie rule of its own
    }
}
