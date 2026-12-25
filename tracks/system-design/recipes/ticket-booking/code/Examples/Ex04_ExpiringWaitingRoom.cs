// Example: a waiting room that evicts buyers who stopped sending heartbeats.
//
// Module: system-design/recipes/ticket-booking (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Heartbeat"
namespace Booking.Examples;

#region heartbeat
public sealed class ExpiringWaitingRoom(TimeProvider clock, int capacity, TimeSpan silence)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, DateTimeOffset> _inside = [];
    private readonly List<(string User, DateTimeOffset Seen)> _queue = [];

    // The page calls this periodically. Returns 0 when admitted, otherwise the position.
    public int Heartbeat(string user)
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            foreach (var gone in _inside.Where(p => now - p.Value >= silence).Select(p => p.Key).ToList())
                _inside.Remove(gone);
            _queue.RemoveAll(q => now - q.Seen >= silence);

            var position = _queue.FindIndex(q => q.User == user);
            if (_inside.ContainsKey(user)) _inside[user] = now;
            else if (position >= 0) _queue[position] = (user, now);
            else _queue.Add((user, now));

            while (_inside.Count < capacity && _queue.Count > 0)
            {
                _inside[_queue[0].User] = _queue[0].Seen;
                _queue.RemoveAt(0);
            }

            return _inside.ContainsKey(user) ? 0 : _queue.FindIndex(q => q.User == user) + 1;
        }
    }
}
#endregion
