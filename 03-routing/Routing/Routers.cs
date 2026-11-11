using Microsoft.Extensions.AI;

namespace Routing;

public enum Team { Billing, Technical, Account, Other }

// The same teams plus one. Adding a route is a code change in shape 2 and a prompt change in both shapes.
public enum TeamWithRefunds { Billing, Refunds, Technical, Account, Other }

public static class Routers
{
    // ROUTING_POLICY=disjoint: the same policy with the overlaps written out, each description saying where its
    // neighbour's share starts. Every ticket keeps its label; only the wording at the borders changes. Written after
    // the 2026-11-08 run to test whether the misses came from overlapping descriptions.
    // Settable so the held-out run can interleave both policies in one random call order.
    public static bool Disjoint { get; set; } = Environment.GetEnvironmentVariable("ROUTING_POLICY") == "disjoint";

    // The routing policy. A boundary ticket has a right answer only because this is written down.
    public static string Policy(IEnumerable<string> teams)
    {
        var refunds = teams.Contains("Refunds");
        var owns = Disjoint ? new Dictionary<string, string>
        {
            ["Billing"] = "what an invoice says and what we charge: invoices and copies of them, charges, payment methods, "
                          + "plans, plan limits, prices and upgrades" + (refunds ? "" : ", refunds and credits")
                          + ". An invoice or payment page that fails to load or shows an error is Technical",
            ["Refunds"] = "any request to get money back or to be credited, including after a cancellation or an outage",
            ["Technical"] = "anything that does not work as it should: errors, crashes, bugs, blank or broken pages and "
                            + "downloads (invoice downloads included), performance, and integrations with other systems, "
                            + "SSO included. Login problems are Account",
            ["Account"] = "who can use the product: profile, login and sign-in problems (login errors included), users and "
                          + "their access, the workspace's name and members, deleting or restoring an account. "
                          + "Integrations are Technical, even when a workspace change broke them",
            ["Other"] = "anything no team above owns, including questions about the company, legal or compliance",
        } : new Dictionary<string, string>
        {
            ["Billing"] = "invoices, charges, payment methods, plans and prices"
                          + (refunds ? "" : ", refunds and credits"),
            ["Refunds"] = "any request to get money back or to be credited, including after a cancellation or an outage",
            ["Technical"] = "errors, crashes, bugs, performance, integrations",
            ["Account"] = "profile, login, users and their access, workspace settings, deleting or restoring an account",
            ["Other"] = "anything no team above owns",
        };
        return string.Join("\n", teams.Select(t => $"- {t}: {owns[t]}"));
    }

    static string Prompt(IEnumerable<string> teams, string ticket) =>
        $"""
        Which support team should handle this ticket?

        {Policy(teams)}

        If a ticket asks for more than one thing, pick the team that owns the first thing it asks for.

        Ticket: {ticket}
        """;

    /// <summary>
    /// Shape 1: the model names the route, and the code trusts the name.
    /// The C# twin of the Anthropic cookbook's route(): the label is looked up with no check,
    /// so a label outside the set throws, and a wrong label inside the set passes silently.
    /// </summary>
    public static async Task<string> ModelNamesTheRoute(IChatClient model, IReadOnlyList<string> teams, string ticket)
    {
        var reply = await model.GetResponseAsync(Prompt(teams, ticket) + "\nReply with the team name only.");
        var label = reply.Text.Trim().ToLowerInvariant();
        var routes = teams.ToDictionary(t => t.ToLowerInvariant(), t => t);
        return routes[label]; // KeyNotFoundException when the model's label is not a route
    }

    /// <summary>
    /// Shape 2: the model writes one typed field, and ordinary code routes on it.
    /// EIP's Content-Based Router (2003) with the content written by a model: the set of routes is closed
    /// by the enum, and anything the model writes outside it, or not at all, lands on the default.
    /// </summary>
    public static async Task<TTeam> ModelWritesTheField<TTeam>(IChatClient model, string ticket, TTeam fallback)
        where TTeam : struct, Enum
    {
        var reply = await model.GetResponseAsync<TTeam>(Prompt(Enum.GetNames<TTeam>(), ticket));
        return reply.TryGetResult(out var team) ? team : fallback;
    }

    /// <summary>The router itself: plain code, first match wins, and a default arm for everything else.</summary>
    public static string Handle(Team team) => team switch
    {
        Team.Billing => "billing prompt + invoice tools",
        Team.Technical => "technical prompt + diagnostics tools",
        Team.Account => "account prompt + identity tools",
        _ => "no specialist: a person triages it",
    };
}
