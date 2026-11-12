using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.AI;

namespace Shared;

/// <summary>
/// An <see cref="IChatClient"/> that runs the Claude Code CLI (<c>claude -p</c>) on your Claude subscription,
/// so the demos can call a real model without an API key.
/// Not the same as a plain API call: Claude Code adds its own context to every request
/// even with the system prompt replaced and every tool turned off: about 43,000 tokens in a 2026-11-08 check, about 900
/// on 2026-11-11 (CLI 2.1.321), and it includes a per-session path that differs on every call, so two "identical"
/// calls are not byte-identical model inputs.
/// </summary>
public sealed class ClaudeCliChatClient(string model = "haiku") : IChatClient
{
    public async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages.ToList();
        var system = string.Join("\n", list.Where(m => m.Role == ChatRole.System).Select(m => m.Text));

        var psi = new ProcessStartInfo("claude")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = Path.GetTempPath(), // no project CLAUDE.md on the way up
        };
        foreach (var a in new[] { "-p", "--model", model, "--tools", "", "--setting-sources", "",
                     "--no-session-persistence", "--output-format", "json",
                     "--system-prompt", system.Length > 0 ? system : "You are a helpful assistant." })
            psi.ArgumentList.Add(a);
        if (options?.ResponseFormat is ChatResponseFormatJson { Schema: { } schema })
        {
            // The CLI's validator rejects the "$schema" draft marker that Microsoft.Extensions.AI adds, so drop it.
            var node = JsonNode.Parse(schema.GetRawText())!;
            StripDraftMarker(node);
            psi.ArgumentList.Add("--json-schema");
            psi.ArgumentList.Add(node.ToJsonString());
        }
        psi.ArgumentList.Add(list.Last(m => m.Role == ChatRole.User).Text);

        using var process = Process.Start(psi)!;
        var stdout = await process.StandardOutput.ReadToEndAsync(cancellationToken);
        var stderr = await process.StandardError.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        if (process.ExitCode != 0)
            throw new InvalidOperationException($"claude -p exited {process.ExitCode}: {stderr}");

        var result = JsonDocument.Parse(stdout).RootElement.GetProperty("result").GetString() ?? "";
        return new ChatResponse(new ChatMessage(ChatRole.Assistant, result)) { ModelId = ModelIdFrom(stdout) };
    }

    /// <summary>The model the CLI actually used (an alias like "haiku" resolves to a dated id), from its JSON output.</summary>
    public static string? ModelIdFrom(string cliJson) =>
        JsonDocument.Parse(cliJson).RootElement.TryGetProperty("modelUsage", out var usage)
            ? usage.EnumerateObject().Select(p => p.Name).FirstOrDefault()
            : null;

    static void StripDraftMarker(JsonNode? node)
    {
        if (node is JsonObject obj)
        {
            obj.Remove("$schema");
            foreach (var (_, child) in obj.ToList()) StripDraftMarker(child);
        }
        else if (node is JsonArray arr)
            foreach (var child in arr) StripDraftMarker(child);
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("The demos do not stream.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose() { }
}
