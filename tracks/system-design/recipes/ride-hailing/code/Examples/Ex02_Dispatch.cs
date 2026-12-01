// Example: offer a ride to one driver at a time; an unanswered offer expires.
//
// Module: system-design/recipes/ride-hailing (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Dispatch"
namespace Rides.Examples;

#region dispatch
public sealed class Dispatcher(TimeProvider clock, TimeSpan offerTime)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, (string Ride, DateTimeOffset Expires)> _offers = [];
    private readonly Dictionary<string, string> _assigned = [];   // ride -> driver

    // Returns the driver who now holds the offer, or null when nobody is free.
    public string? Offer(string ride, IEnumerable<string> candidatesByDistance)
    {
        lock (_gate)
        {
            if (_assigned.ContainsKey(ride)) return null;
            foreach (var driver in candidatesByDistance)
            {
                if (IsBusy(driver)) continue;
                _offers[driver] = (ride, clock.GetUtcNow() + offerTime);
                return driver;
            }
            return null;
        }
    }

    public bool Accept(string driver, string ride)
    {
        lock (_gate)
        {
            if (!_offers.TryGetValue(driver, out var offer) || offer.Ride != ride
                || offer.Expires <= clock.GetUtcNow() || _assigned.ContainsKey(ride))
                return false;
            _assigned[ride] = driver;
            _offers.Remove(driver);
            return true;
        }
    }

    private bool IsBusy(string driver) =>
        _assigned.ContainsValue(driver)
        || (_offers.TryGetValue(driver, out var offer) && offer.Expires > clock.GetUtcNow());
}
#endregion
