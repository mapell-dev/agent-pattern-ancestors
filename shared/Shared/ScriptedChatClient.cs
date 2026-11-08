using Microsoft.Extensions.AI;

namespace Shared;

/// <summary>
/// A chat client that answers from a script instead of a model: deterministic, free, no API key.
/// It shows the mechanics of a pattern. It says nothing about how often a real model gives each answer.
/// </summary>
public sealed class ScriptedChatClient(Func<string, string> reply) : IChatClient
{
    /// <summary>The options of the last call, so a demo can show what was sent (for example the JSON schema).</summary>
    public ChatOptions? LastOptions { get; private set; }

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        LastOptions = options;
        var prompt = messages.Last(m => m.Role == ChatRole.User).Text;
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, reply(prompt))));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("The demos do not stream.");

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose() { }
}
