// Example: hold a seat for a limited time, then confirm it after payment.
//
// Module: system-design/recipes/ticket-booking (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Hold"
namespace Booking.Examples;

#region hold
public sealed class SeatMap(TimeProvider clock, TimeSpan holdTime)
{
    private sealed record Seat(string User, DateTimeOffset? Expires);   // Expires == null: sold

    private readonly Lock _gate = new();
    private readonly Dictionary<string, Seat> _taken = [];

    // All the requested seats or none of them.
    public bool TryHold(string user, params string[] seats)
    {
        lock (_gate)
        {
            if (seats.Any(s => !IsFree(s, user))) return false;
            var expires = clock.GetUtcNow() + holdTime;
            foreach (var seat in seats) _taken[seat] = new Seat(user, expires);
            return true;
        }
    }

    // Called after a successful payment. The hold may have expired meanwhile.
    public bool TryConfirm(string user, params string[] seats)
    {
        lock (_gate)
        {
            var now = clock.GetUtcNow();
            if (!seats.All(s => _taken.TryGetValue(s, out var t) && t.User == user && t.Expires > now))
                return false;
            foreach (var seat in seats) _taken[seat] = new Seat(user, null);
            return true;
        }
    }

    // Expired holds are simply treated as free: no cleanup job is needed for correctness.
    private bool IsFree(string seat, string user) =>
        !_taken.TryGetValue(seat, out var taken)
        || (taken.Expires is { } expires && (expires <= clock.GetUtcNow() || taken.User == user));
}
#endregion
