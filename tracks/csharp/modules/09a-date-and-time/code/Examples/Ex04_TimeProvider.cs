// Example: depend on TimeProvider so that time can be controlled in tests.
// Module: csharp/09a-date-and-time (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Clock"
namespace Examples;

#region provider
public sealed class Subscription(TimeProvider clock, TimeSpan length)
{
    private readonly DateTimeOffset _expires = clock.GetUtcNow() + length;

    public bool IsActive => clock.GetUtcNow() < _expires;
}

public static class Elapsed
{
    // Timestamps measure intervals; unlike subtracting UtcNow they do not read the wall clock.
    public static TimeSpan Measure(TimeProvider clock, Action action)
    {
        var start = clock.GetTimestamp();
        action();
        return clock.GetElapsedTime(start);
    }
}
#endregion
