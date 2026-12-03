using Fanout;
using Microsoft.Extensions.AI;
using Shared;

namespace Fanout.Tests;

// One test for each seam a fake chat client can show (1 and 3; it can't write a file), one for a part
// that doesn't parse, one for a part that throws, and two for the vote, on the scripted fake model. They
// show what each merge does with such answers, not how often a real model gives them.
public class FanoutTests
{
    static readonly string[] Parts = ["licences", "new models"];

    static ScriptedChatClient Model(string licences, string newModels) =>
        new(prompt => prompt.Contains("Your part: licences") ? licences : newModels);

    const string Empty = """{"findings":[],"forOtherParts":[]}""";

    [Fact]
    public async Task A_note_for_another_part_is_lost_in_concatenation_and_kept_by_the_aggregator()
    {
        var model = Model(Empty, """{"findings":[],"forOtherParts":["the encoder has a research licence"]}""");
        var reports = await Sectioning.FanOutAsync(model, "Survey.", Parts);

        Assert.Empty(Sectioning.Concatenate(reports));
        Assert.Equal(["the encoder has a research licence"], Sectioning.Aggregate(Parts, reports).NeedsAnOwner);
    }

    [Fact]
    public async Task A_part_that_does_not_parse_vanishes_from_concatenation_and_is_reported_missing()
    {
        var model = Model("I could not finish.", """{"findings":[{"item":"m","claim":"MIT","verified":true}],"forOtherParts":[]}""");
        var reports = await Sectioning.FanOutAsync(model, "Survey.", Parts);

        Assert.Single(Sectioning.Concatenate(reports));
        Assert.Equal(["licences: did not parse"], Sectioning.Aggregate(Parts, reports).MissingParts);
    }

    [Fact]
    public async Task A_part_that_throws_is_reported_missing_with_its_reason_and_the_other_part_still_counts()
    {
        var model = new ScriptedChatClient(prompt => prompt.Contains("Your part: licences")
            ? throw new HttpRequestException("429 Too Many Requests")
            : """{"findings":[{"item":"m","claim":"MIT","verified":true}],"forOtherParts":[]}""");
        var reports = await Sectioning.FanOutAsync(model, "Survey.", Parts);

        var merged = Sectioning.Aggregate(Parts, reports);
        Assert.Equal(["licences: 429 Too Many Requests"], merged.MissingParts);
        Assert.Single(merged.Findings);
    }

    [Fact]
    public async Task An_item_covered_twice_is_kept_twice_by_concatenation_and_correlated_by_the_aggregator()
    {
        var model = Model(
            """{"findings":[{"item":"paper-7","claim":"holds","verified":true}],"forOtherParts":[]}""",
            """{"findings":[{"item":"paper-7","claim":"holds","verified":false}],"forOtherParts":[]}""");
        var reports = await Sectioning.FanOutAsync(model, "Survey.", Parts);

        Assert.Equal(2, Sectioning.Concatenate(reports).Count);
        var merged = Sectioning.Aggregate(Parts, reports);
        Assert.True(Assert.Single(merged.Findings).Verified);
        Assert.Equal(["paper-7"], merged.Disagreements);
    }

    [Fact]
    public async Task Five_copies_of_a_reviewer_that_is_always_wrong_outvote_nobody()
    {
        var copy = new ScriptedChatClient(_ => "NO_BUG");
        Assert.Equal("NO_BUG", await Voting.MajorityAsync(Enumerable.Repeat<IChatClient>(copy, 5).ToList(), "Bug in M13?"));
    }

    [Fact]
    public async Task Different_reviewers_can_outvote_the_one_that_is_wrong()
    {
        IChatClient[] reviewers = [new ScriptedChatClient(_ => "NO_BUG"), new ScriptedChatClient(_ => "BUG"), new ScriptedChatClient(_ => "BUG")];
        Assert.Equal("BUG", await Voting.MajorityAsync(reviewers, "Bug in M13?"));
    }
}
