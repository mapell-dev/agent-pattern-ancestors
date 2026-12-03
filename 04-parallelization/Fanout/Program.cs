using Fanout;
using Shared;

// A model survey split in two parts, answered by a scripted fake model: deterministic, free, no key.
// The answers are the three seams from the article, written by hand. They show what each merge does
// with such answers, not how often a real model gives them.
string[] parts = ["licences", "new models"];
var model = new ScriptedChatClient(prompt => prompt.Contains("Your part: licences")
    ? """{"findings":[{"item":"model-a","claim":"MIT","verified":true},{"item":"model-b","claim":"Apache-2.0","verified":false}],"forOtherParts":[]}"""
    : """{"findings":[{"item":"model-c","claim":"new, MIT","verified":true},{"item":"model-b","claim":"Apache-2.0","verified":true}],"forOtherParts":["model-c's encoder has a research licence: this is for the licence part"]}""");

var reports = await Sectioning.FanOutAsync(model, "Survey open voice models and their licences.", parts);

Console.WriteLine("Concatenate:");
foreach (var f in Sectioning.Concatenate(reports))
    Console.WriteLine($"  {f.Item}: {f.Claim} ({(f.Verified ? "verified" : "unverified")})");

var merged = Sectioning.Aggregate(parts, reports);
Console.WriteLine("Aggregate:");
foreach (var f in merged.Findings)
    Console.WriteLine($"  {f.Item}: {f.Claim} ({(f.Verified ? "verified" : "unverified")})");
Console.WriteLine($"  missing parts: {string.Join(", ", merged.MissingParts)}");
Console.WriteLine($"  needs an owner: {string.Join(" | ", merged.NeedsAnOwner)}");
Console.WriteLine($"  disagreements: {string.Join(", ", merged.Disagreements)}");
