// Solution: let an action through at most once per interval.
// Module: blazor/recipes/realtime-dashboard (exercise 1)
namespace Solutions;

public sealed class S01_Throttle(TimeProvider time, TimeSpan interval)
{
    private long? last;

    public bool TryEnter()
    {
        var now = time.GetTimestamp();
        if (last is { } previous && time.GetElapsedTime(previous, now) < interval)
        {
            return false;
        }

        last = now;
        return true;
    }
}
