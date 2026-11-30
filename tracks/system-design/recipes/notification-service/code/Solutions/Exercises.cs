// Solutions to the notification service exercises.
//
// Module: system-design/recipes/notification-service (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using Notify.Examples;

namespace Notify.Solutions;

public static class Exercises
{
    #region digest
    // Exercise 1: one digest per user instead of many separate messages.
    public static IReadOnlyDictionary<string, string> Digest(IEnumerable<Notification> pending) =>
        pending.GroupBy(n => n.User).ToDictionary(
            g => g.Key,
            g => g.Count() == 1 ? g.First().Text : $"{g.Count()} new notifications");
    #endregion

    #region jitter
    // Exercise 2: "full jitter" - a random delay between zero and the exponential ceiling.
    public static TimeSpan Jittered(int attempt, TimeSpan cap, Random random)
    {
        var ceiling = Math.Min(cap.TotalSeconds, Math.Pow(2, attempt - 1));
        return TimeSpan.FromSeconds(random.NextDouble() * ceiling);
    }
    #endregion

    #region workers
    // Exercise 3: Little's law - concurrent calls = arrival rate * latency.
    public static int WorkersNeeded(double messagesPerSecond, TimeSpan providerLatency, double headroom = 1.5) =>
        (int)Math.Ceiling(messagesPerSecond * providerLatency.TotalSeconds * headroom);
    #endregion
}
