namespace Routing;

/// <summary>
/// The deterministic baseline: EIP's Content-Based Router with plain rules. The team of the earliest keyword
/// from the original policy wins (the policy's tie-break, "the first thing it asks for"), Other when nothing
/// matches. Same message, same route, every time. Written before the held-out tickets existed.
/// </summary>
public static class KeywordRouter
{
    static readonly (Team Team, string[] Words)[] Rules =
    [
        (Team.Billing, ["invoice", "charge", "payment", "pay ", "card", "plan", "price", "refund", "credit"]),
        (Team.Technical, ["error", "crash", "bug", "slow", "performance", "integration", "fails", "broken", "doesn't work"]),
        (Team.Account, ["profile", "log in", "login", "sign in", "user", "access", "workspace", "delete", "restore", "email address"]),
    ];

    public static Team Route(string ticket)
    {
        var text = ticket.ToLowerInvariant();
        var hits = Rules.SelectMany(r => r.Words.Select(w => (r.Team, At: text.IndexOf(w, StringComparison.Ordinal))))
            .Where(h => h.At >= 0);
        return hits.Any() ? hits.MinBy(h => h.At).Team : Team.Other;
    }
}
