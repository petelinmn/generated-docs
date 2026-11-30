// Example: the server orders messages of one conversation and makes sending idempotent.
//
// Module: system-design/recipes/chat-messenger (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Conversation"
namespace Chat.Examples;

public sealed record Message(long Seq, Guid ClientId, string Sender, string Text);

#region conversation
public sealed class Conversation
{
    private readonly Lock _gate = new();
    private readonly List<Message> _log = [];
    private readonly Dictionary<Guid, Message> _byClientId = [];

    // The sequence number is assigned by the server: client clocks cannot be trusted.
    public Message Append(Guid clientId, string sender, string text)
    {
        lock (_gate)
        {
            if (_byClientId.TryGetValue(clientId, out var existing)) return existing;   // a resend
            var message = new Message(_log.Count + 1, clientId, sender, text);
            _log.Add(message);
            _byClientId[clientId] = message;
            return message;
        }
    }

    // A reconnecting client asks only for what it has not seen.
    public IReadOnlyList<Message> After(long seq, int limit = 100)
    {
        lock (_gate) return _log.Skip((int)seq).Take(limit).ToList();
    }
}
#endregion
