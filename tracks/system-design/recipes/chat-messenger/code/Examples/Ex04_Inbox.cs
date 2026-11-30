// Example: the client side - apply messages in order and detect gaps.
//
// Module: system-design/recipes/chat-messenger (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Inbox"
namespace Chat.Examples;

#region inbox
public sealed class ClientInbox
{
    private readonly SortedDictionary<long, Message> _pending = [];
    private readonly List<Message> _shown = [];

    public IReadOnlyList<Message> Shown => _shown;
    public long LastSeq => _shown.Count == 0 ? 0 : _shown[^1].Seq;

    // A non-null result means "ask the server for everything after this number".
    public long? Receive(Message message)
    {
        if (message.Seq > LastSeq) _pending[message.Seq] = message;   // else: a duplicate delivery
        while (_pending.Remove(LastSeq + 1, out var next)) _shown.Add(next);
        return _pending.Count > 0 ? LastSeq : null;
    }
}
#endregion
