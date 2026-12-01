// Solutions to the ride hailing exercises.
//
// Module: system-design/recipes/ride-hailing (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using Rides.Examples;

namespace Rides.Solutions;

public static class Exercises
{
    #region rate
    // Exercise 1: location updates per second.
    public static int UpdatesPerSecond(int onlineDrivers, int intervalSeconds) =>
        onlineDrivers / intervalSeconds;
    #endregion

    #region throttle
    // Exercise 2: send an update only if the driver moved far enough or has been silent too long.
    public static bool ShouldSend(Point last, Point now, TimeSpan since, double minKm, TimeSpan maxSilence) =>
        last.DistanceTo(now) >= minKm || since >= maxSilence;
    #endregion

    #region fare
    // Exercise 3: fare in cents; decimal keeps the multiplication exact.
    public static long FareCents(decimal km, decimal minutes, long baseCents, long perKm, long perMinute, decimal surge) =>
        (long)Math.Round((baseCents + km * perKm + minutes * perMinute) * surge, MidpointRounding.AwayFromZero);
    #endregion
}
