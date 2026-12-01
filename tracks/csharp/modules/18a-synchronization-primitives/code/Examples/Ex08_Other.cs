// Example: lower-level and specialised synchronization tools.
// Module: csharp/18a-synchronization-primitives (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Other"
using System.Collections.Concurrent;

namespace Examples;

#region spin
public sealed class SpinCounter
{
    // SpinLock is a mutable struct: never mark the field readonly and never copy it.
    private SpinLock _lock = new(enableThreadOwnerTracking: false);
    private long _value;

    public long Value => Interlocked.Read(ref _value);

    public void Increment()
    {
        var taken = false;
        try
        {
            _lock.Enter(ref taken);
            _value++;
        }
        finally
        {
            if (taken) _lock.Exit();
        }
    }

    // SpinWait yields progressively instead of burning a core in a tight loop.
    public static void Until(ref int flag)
    {
        var spinner = new SpinWait();
        while (Volatile.Read(ref flag) == 0) spinner.SpinOnce();
    }
}
#endregion

#region cas
public static class Atomic
{
    // Compare-and-swap loop: retry if another thread changed the value in between.
    public static void Max(ref int target, int candidate)
    {
        var seen = Volatile.Read(ref target);
        while (candidate > seen)
        {
            var previous = Interlocked.CompareExchange(ref target, candidate, seen);
            if (previous == seen) return;
            seen = previous;
        }
    }
}
#endregion

#region lazyinit
public sealed class Cache
{
    private Dictionary<string, int>? _map;

    // Under a race the factory may run more than once; only one result is published.
    public Dictionary<string, int> Map => LazyInitializer.EnsureInitialized(ref _map, () => []);
}
#endregion

#region threadlocal
public static class PerThread
{
    public static int Sum(int[] values)
    {
        using var partial = new ThreadLocal<int>(() => 0, trackAllValues: true);
        Parallel.ForEach(values, value => partial.Value += value);
        return partial.Values.Sum();
    }
}
#endregion

#region blocking
public static class Pipeline
{
    public static int Run(int items, int capacity)
    {
        using var queue = new BlockingCollection<int>(capacity);
        var consumer = Task.Run(() => queue.GetConsumingEnumerable().Sum());

        for (var i = 1; i <= items; i++) queue.Add(i);   // blocks while the queue is full
        queue.CompleteAdding();                          // lets the consumer finish

        return consumer.GetAwaiter().GetResult();
    }
}
#endregion

#region foreachasync
public static class Bounded
{
    public static async Task<int> SumAsync(IEnumerable<int> source, int degree, CancellationToken token = default)
    {
        var sum = 0;
        var options = new ParallelOptions { MaxDegreeOfParallelism = degree, CancellationToken = token };
        await Parallel.ForEachAsync(source, options, async (item, itemToken) =>
        {
            await Task.Yield();
            Interlocked.Add(ref sum, item);
        });
        return sum;
    }
}
#endregion
