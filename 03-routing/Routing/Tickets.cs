namespace Routing;

/// <param name="Expected">The right team with three teams.</param>
/// <param name="ExpectedWithRefunds">The right team once a Refunds team exists.</param>
/// <param name="ScriptedLabel">What the scripted model answers in shape 1 (fake runs only).</param>
/// <param name="ScriptedJson">What the scripted model answers in shape 2 (fake runs only).</param>
public sealed record Ticket(
    string Text, Team Expected, TeamWithRefunds ExpectedWithRefunds, string ScriptedLabel, string ScriptedJson);

public static class Tickets
{
    // The labeled test set. The Expected columns are the evaluation; the Scripted columns only drive the fake.
    // Most scripted answers are right. Three are not, on purpose, one per way a model's answer can go wrong.
    public static readonly Ticket[] All =
    [
        new("I was charged twice for my March invoice.", Team.Billing, TeamWithRefunds.Billing, "Billing", """{"data":"Billing"}"""),
        new("Can I pay by bank transfer instead of card?", Team.Billing, TeamWithRefunds.Billing, "billing", """{"data":"Billing"}"""),
        new("The export to CSV fails with error 500.", Team.Technical, TeamWithRefunds.Technical, "Technical", """{"data":"Technical"}"""),
        new("The mobile app crashes when I open settings.", Team.Technical, TeamWithRefunds.Technical, " technical ", """{"data":"Technical"}"""),
        new("Please change the email address on my profile.", Team.Account, TeamWithRefunds.Account, "Account", """{"data":"Account"}"""),
        new("How do I add a second user to my workspace?", Team.Account, TeamWithRefunds.Account, "Account", """{"data":"Account"}"""),
        new("Do you have an office in Valencia?", Team.Other, TeamWithRefunds.Other, "Other", """{"data":"Other"}"""),
        new("I cancelled last week, where is my money back?", Team.Billing, TeamWithRefunds.Refunds, "Billing", """{"data":"Billing"}"""),

        // Wrong but inside the set: a refund question sent to Technical. Every check passes; only this table catches it.
        new("Your outage cost us a day, we want a refund for October.", Team.Billing, TeamWithRefunds.Refunds, "Technical", """{"data":"Technical"}"""),

        // Outside the set: the model invents a team that does not exist.
        new("I need a refund for a duplicate order.", Team.Billing, TeamWithRefunds.Refunds, "Billing team", """{"data":"Refunds"}"""),

        // No usable answer at all.
        new("asdf ??? help", Team.Other, TeamWithRefunds.Other, "I'm not sure what this ticket is about.", "I'm not sure what this ticket is about."),
    ];
}
