// Example: an async lock and a lock per key, both built on SemaphoreSlim.
// Module: csharp/18a-synchronization-primitives (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Lock"
namespace Examples;

#region asynclock
public sealed class AsyncLock
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    // using (await asyncLock.LockAsync()) { ... }
    public async Task<Releaser> LockAsync(CancellationToken token = default)
    {
        await _semaphore.WaitAsync(token);
        return new Releaser(_semaphore);
    }

    public sealed class Releaser(SemaphoreSlim semaphore) : IDisposable
    {
        private SemaphoreSlim? _semaphore = semaphore;

        // A second Dispose must not release a permit that is not held.
        public void Dispose() => Interlocked.Exchange(ref _semaphore, null)?.Release();
    }
}
#endregion

#region keyed
public sealed class KeyedLock<TKey> where TKey : notnull
{
    private sealed class Entry
    {
        public readonly SemaphoreSlim Semaphore = new(1, 1);
        public int Users;
    }

    private readonly Dictionary<TKey, Entry> _entries = [];

    public int Count
    {
        get { lock (_entries) return _entries.Count; }
    }

    // Work for different keys runs in parallel, work for one key runs one at a time.
    public async Task<TResult> RunAsync<TResult>(TKey key, Func<Task<TResult>> action, CancellationToken token = default)
    {
        Entry entry;
        lock (_entries)
        {
            if (!_entries.TryGetValue(key, out entry!)) _entries[key] = entry = new Entry();
            entry.Users++;
        }

        var held = false;
        try
        {
            await entry.Semaphore.WaitAsync(token);
            held = true;
            return await action();
        }
        finally
        {
            if (held) entry.Semaphore.Release();
            lock (_entries)
            {
                // The last user removes the entry, so the dictionary does not grow for ever.
                if (--entry.Users == 0) _entries.Remove(key);
            }
        }
    }
}
#endregion
