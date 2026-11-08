namespace Routing;

/// <param name="Expected">The right team with three teams.</param>
/// <param name="ExpectedWithRefunds">The right team once a Refunds team exists.</param>
/// <param name="ScriptedLabel">What the scripted model answers in shape 1 (fake runs only).</param>
/// <param name="ScriptedJson">What the scripted model answers in shape 2 (fake runs only).</param>
/// <param name="Boundary">The ticket sits between two teams; its label follows the written policy in Routers.</param>
public sealed record Ticket(
    string Text, Team Expected, TeamWithRefunds ExpectedWithRefunds, string ScriptedLabel, string ScriptedJson,
    bool Boundary = false);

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

        // Boundary tickets: each sits between two teams. Labels follow the policy in Routers.Policy,
        // written and committed before any model saw these tickets. Scripted answers are simply right.
        B("I can't log in since your last update; the login page shows error 403.", Team.Account, TeamWithRefunds.Account),
        B("Downloading an invoice PDF gives me a blank page.", Team.Technical, TeamWithRefunds.Technical),
        B("My card was declined but the money still left my bank account.", Team.Billing, TeamWithRefunds.Billing),
        B("Please remove my colleague's access and stop charging us for her seat.", Team.Account, TeamWithRefunds.Account),
        B("Our API rate limit is too low for our plan; can we upgrade?", Team.Billing, TeamWithRefunds.Billing),
        B("You charged us after we cancelled, and we want that money back.", Team.Billing, TeamWithRefunds.Refunds),
        B("Our SSO integration stopped working after we renamed the workspace.", Team.Technical, TeamWithRefunds.Technical),
        B("Can you send our auditor copies of last year's invoices?", Team.Billing, TeamWithRefunds.Billing),
        B("Is our data stored in the EU? Legal needs to know before we pay the next invoice.", Team.Other, TeamWithRefunds.Other),
        B("The app crashed during checkout and charged me twice.", Team.Technical, TeamWithRefunds.Technical),
        B("I deleted my account by mistake. Can you restore it with all its projects?", Team.Account, TeamWithRefunds.Account),
        B("Your outage last week broke our exports; please credit our account for those days.", Team.Billing, TeamWithRefunds.Refunds),
    ];

    static Ticket B(string text, Team expected, TeamWithRefunds expectedWithRefunds) =>
        new(text, expected, expectedWithRefunds, expected.ToString(), $$"""{"data":"{{expected}}"}""", Boundary: true);
}
