using Routing;

namespace Routing.Tests;

// The held-out run's pieces that need no model: the keyword baseline, the call order, the CLI model id.
public class HeldOutTests
{
    [Theory]
    [InlineData("I was charged twice for my March invoice.", Team.Billing)]
    [InlineData("The export to CSV fails with error 500.", Team.Technical)]
    [InlineData("Please change the email address on my profile.", Team.Account)]
    [InlineData("Do you have an office in Valencia?", Team.Other)]
    public void Keyword_router_picks_the_team_of_the_earliest_keyword(string ticket, Team expected) =>
        Assert.Equal(expected, KeywordRouter.Route(ticket));

    [Fact]
    public void Keyword_router_breaks_ties_by_position_not_by_team_order()
    {
        // "crashed" comes before "charged": the tie-break rule, first thing named.
        Assert.Equal(Team.Technical, KeywordRouter.Route("The app crashed during checkout and charged me twice."));
    }

    [Fact]
    public void Same_seed_gives_the_same_call_order_and_every_call_once()
    {
        var calls = Enumerable.Range(0, 240).ToList();
        var a = HeldOut.Shuffle(calls, 20261111);
        Assert.Equal(a, HeldOut.Shuffle(calls, 20261111));
        Assert.NotEqual(calls, a);
        Assert.Equal(calls, a.Order());
    }

    [Fact]
    public void Model_id_is_read_from_the_cli_json()
    {
        const string json = """{"result":"Billing","modelUsage":{"claude-haiku-5-5":{"inputTokens":10}}}""";
        Assert.Equal("claude-haiku-5-5", Shared.ClaudeCliChatClient.ModelIdFrom(json));
        Assert.Null(Shared.ClaudeCliChatClient.ModelIdFrom("""{"result":"x"}"""));
    }
}
