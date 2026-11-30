// Example: a virtual waiting room lets only a limited number of buyers in at once.
//
// Module: system-design/recipes/ticket-booking (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~WaitingRoom"
namespace Booking.Examples;

#region room
public sealed class WaitingRoom(int capacity)
{
    private readonly Lock _gate = new();
    private readonly HashSet<string> _inside = [];
    private readonly List<string> _queue = [];

    // Returns 0 when admitted, otherwise the position in the queue.
    public int Enter(string user)
    {
        lock (_gate)
        {
            if (_inside.Contains(user)) return 0;
            if (!_queue.Contains(user))               // refreshing the page keeps your place
            {
                if (_inside.Count < capacity && _queue.Count == 0)
                {
                    _inside.Add(user);
                    return 0;
                }
                _queue.Add(user);
            }
            return _queue.IndexOf(user) + 1;
        }
    }

    public void Leave(string user)
    {
        lock (_gate)
        {
            _queue.Remove(user);
            if (!_inside.Remove(user)) return;
            if (_queue.Count == 0) return;
            _inside.Add(_queue[0]);
            _queue.RemoveAt(0);
        }
    }
}
#endregion
