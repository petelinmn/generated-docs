// Example: ReaderWriterLockSlim with an upgradeable read lock; ConcurrentExclusiveSchedulerPair for async code.
// Module: csharp/18b-synchronization-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~ReaderWriter"
namespace Examples;

#region upgradeable
// Many readers at once, one writer. The upgradeable read lock lets "check, then maybe write"
// happen without releasing the lock in between. Only one thread may hold it at a time.
public sealed class ReadMostlyCache<TKey, TValue>(Func<TKey, TValue> load) where TKey : notnull
{
    private readonly ReaderWriterLockSlim _lock = new(); // NoRecursion by default
    private readonly Dictionary<TKey, TValue> _items = new();
    public int Loads { get; private set; }

    public TValue Get(TKey key)
    {
        _lock.EnterReadLock();
        try
        {
            if (_items.TryGetValue(key, out var value)) return value; // the fast path: shared
        }
        finally
        {
            _lock.ExitReadLock();
        }

        _lock.EnterUpgradeableReadLock();
        try
        {
            if (_items.TryGetValue(key, out var value)) return value; // another thread loaded it
            value = load(key);
            _lock.EnterWriteLock();
            try
            {
                _items[key] = value;
                Loads++;
            }
            finally
            {
                _lock.ExitWriteLock();
            }
            return value;
        }
        finally
        {
            _lock.ExitUpgradeableReadLock();
        }
    }
}
#endregion

public static class ReaderWriterAsync
{
    #region scheduler-pair
    // Async-friendly reader/writer: tasks on ConcurrentScheduler run in parallel,
    // a task on ExclusiveScheduler runs alone. Returns the peak number of tasks seen together.
    public static async Task<(int ReadersPeak, int DuringWrite)> Run()
    {
        var pair = new ConcurrentExclusiveSchedulerPair();
        var readers = new TaskFactory(pair.ConcurrentScheduler);
        var writers = new TaskFactory(pair.ExclusiveScheduler);
        int active = 0, peak = 0, duringWrite = -1;
        using var allStarted = new CountdownEvent(3);

        var reads = Enumerable.Range(0, 3).Select(_ => readers.StartNew(() =>
        {
            Atomics.AtomicMax(ref peak, Interlocked.Increment(ref active));
            allStarted.Signal();
            allStarted.Wait(TimeSpan.FromSeconds(5)); // all three readers are inside together
            Interlocked.Decrement(ref active);
        })).ToArray();
        await Task.WhenAll(reads);

        await writers.StartNew(() => duringWrite = Volatile.Read(ref active));
        pair.Complete();
        await pair.Completion;
        return (peak, duringWrite);
    }
    #endregion
}
