// Solution: exercise 2 - a per-user limit on an expensive action.
// Module: blazor/18-security (exercises)
namespace Solutions;

// Register as scoped: one counter per circuit.
public sealed class S02_ActionLimit(TimeProvider time, int limit, TimeSpan window)
{
    private readonly Queue<DateTimeOffset> calls = new();

    public bool TryAcquire()
    {
        var now = time.GetUtcNow();
        while (calls.TryPeek(out var first) && now - first >= window)
        {
            calls.Dequeue();
        }
        if (calls.Count >= limit)
        {
            return false;
        }
        calls.Enqueue(now);
        return true;
    }
}
