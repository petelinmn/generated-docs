// Solutions to the exercises.
// Module: csharp/18a-synchronization-primitives (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
namespace Solutions;

public static class Exercises
{
    #region peak
    // Exercise 1: run jobs with a limit and report the highest concurrency seen.
    public static async Task<int> PeakAsync(int jobs, int limit)
    {
        using var semaphore = new SemaphoreSlim(limit);
        int running = 0, peak = 0;
        var gate = new Lock();

        async Task Job()
        {
            await semaphore.WaitAsync();
            try
            {
                lock (gate) peak = Math.Max(peak, ++running);
                await Task.Delay(20);
                lock (gate) running--;
            }
            finally { semaphore.Release(); }
        }

        await Task.WhenAll(Enumerable.Range(0, jobs).Select(_ => Job()));
        return peak;
    }
    #endregion
}

#region buffer
// Exercise 2: a bounded buffer from two semaphores - one counts free slots, one counts items.
public sealed class BoundedBuffer<T>(int capacity)
{
    private readonly Queue<T> _queue = new();
    private readonly SemaphoreSlim _slots = new(capacity);
    private readonly SemaphoreSlim _items = new(0);

    public async Task AddAsync(T item, CancellationToken token = default)
    {
        await _slots.WaitAsync(token);
        lock (_queue) _queue.Enqueue(item);
        _items.Release();
    }

    public async Task<T> TakeAsync(CancellationToken token = default)
    {
        await _items.WaitAsync(token);
        T item;
        lock (_queue) item = _queue.Dequeue();
        _slots.Release();
        return item;
    }
}
#endregion

#region once
// Exercise 3: an action that runs once however many callers there are.
public sealed class Once
{
    private int _done;

    public bool Run(Action action)
    {
        if (Interlocked.Exchange(ref _done, 1) != 0) return false;
        action();
        return true;   // note: other callers do not wait for the action to finish
    }
}
#endregion
