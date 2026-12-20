// Example: System.Collections.Concurrent — ConcurrentDictionary, ConcurrentQueue, ConcurrentBag, BlockingCollection.
// Module: csharp/06a-collections-catalog (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Concurrent"
using System.Collections.Concurrent;

namespace Examples;

public static class Concurrent
{
    #region getoradd-race
    // GetOrAdd is atomic for the dictionary, not for the factory: under a race the factory runs several times.
    public static int FactoryCalls(int threads)
    {
        var cache = new ConcurrentDictionary<int, int>();
        var calls = 0;
        RunTogether(threads, () =>
            cache.GetOrAdd(1, k => { Interlocked.Increment(ref calls); Thread.Sleep(50); return k; }));
        return calls;
    }

    // Lazy<T> inside the value: many Lazy objects may be created, but only the stored one runs.
    public static int FactoryCallsWithLazy(int threads)
    {
        var cache = new ConcurrentDictionary<int, Lazy<int>>();
        var calls = 0;
        RunTogether(threads, () =>
            _ = cache.GetOrAdd(1, k => new Lazy<int>(() => { Interlocked.Increment(ref calls); Thread.Sleep(50); return k; })).Value);
        return calls;
    }

    // Dedicated threads released by one barrier: they hit GetOrAdd at the same moment.
    private static void RunTogether(int count, Action action)
    {
        using var start = new Barrier(count);
        var threads = Enumerable.Range(0, count)
            .Select(_ => new Thread(() => { start.SignalAndWait(); action(); }))
            .ToList();
        threads.ForEach(t => t.Start());
        threads.ForEach(t => t.Join());
    }
    #endregion

    #region counters
    // AddOrUpdate retries the update delegate on contention, so it must have no side effects.
    public static long CountParallel(IEnumerable<string> words)
    {
        var counts = new ConcurrentDictionary<string, long>();
        Parallel.ForEach(words, w => counts.AddOrUpdate(w, 1, (_, old) => old + 1));
        return counts.Values.Sum();
    }
    #endregion

    #region producer-consumer
    // BlockingCollection: a bounded producer/consumer buffer over ConcurrentQueue (FIFO by default).
    public static List<int> Pipeline(int items, int capacity)
    {
        using var buffer = new BlockingCollection<int>(boundedCapacity: capacity);
        var consumed = new List<int>();
        var consumer = Task.Run(() =>
        {
            foreach (var item in buffer.GetConsumingEnumerable()) consumed.Add(item);
        });
        for (var i = 0; i < items; i++) buffer.Add(i); // blocks while the buffer is full
        buffer.CompleteAdding();                         // ends GetConsumingEnumerable
        consumer.Wait();
        return consumed;
    }
    #endregion
}
