// Example: delivery and read receipts as watermarks, one number per member.
//
// Module: system-design/recipes/chat-messenger (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Receipts"
namespace Chat.Examples;

#region receipts
public sealed class Receipts
{
    private readonly Dictionary<string, long> _delivered = [];
    private readonly Dictionary<string, long> _read = [];

    public long DeliveredUpTo(string member) => _delivered.GetValueOrDefault(member);

    public void Delivered(string member, long upTo) => Raise(_delivered, member, upTo);

    public void Read(string member, long upTo)
    {
        Raise(_read, member, upTo);
        Raise(_delivered, member, upTo);   // what was read has been delivered
    }

    public bool IsReadByAll(long seq, IEnumerable<string> members) =>
        members.All(m => _read.GetValueOrDefault(m) >= seq);

    public long Unread(string member, long lastSeq) => Math.Max(0, lastSeq - _read.GetValueOrDefault(member));

    // Receipts may arrive late or twice: a watermark only moves forward.
    private static void Raise(Dictionary<string, long> map, string member, long value) =>
        map[member] = Math.Max(map.GetValueOrDefault(member), value);
}
#endregion
