---
title: "Synchronization primitives: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Synchronization primitives: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## An async lock

To avoid repeating `try/finally`, wrap the semaphore in an `IDisposable` type:

```csharp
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
```

[Ex02_AsyncLock.cs](code/Examples/Ex02_AsyncLock.cs)

Unlike `lock`, it is **not reentrant**.

## A lock per key

One global lock queues everybody although only operations on one object conflict:

```csharp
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
```

[Ex02_AsyncLock.cs](code/Examples/Ex02_AsyncLock.cs)

The subtlety is removing the entry: without a user count the dictionary grows, and removing "when the semaphore is free" can hand two callers different semaphores for one key. The lock works within one process only; several instances need a distributed one, see [consensus and coordination](../../../system-design/modules/12-consensus-and-coordination/overview.en.md).

## Async lazy initialization

`Lazy<Task<T>>` remembers a failed task for ever too. If a failure should be retried:

```csharp
public sealed class AsyncLazy<T>(Func<Task<T>> factory)
{
    private readonly Lock _gate = new();
    private Task<T>? _task;

    public Task<T> Value
    {
        get
        {
            lock (_gate)
            {
                // Lazy<Task<T>> would keep a failed task for ever; here the next caller tries again.
                if (_task is null || _task.IsFaulted || _task.IsCanceled)
                    _task = Run();
                return _task;
            }
        }
    }

    // Task.Run keeps the factory's synchronous part out of the lock.
    private Task<T> Run() => Task.Run(factory);
}
```

[Ex03_AsyncLazy.cs](code/Examples/Ex03_AsyncLazy.cs)

## Signals

The async counterpart of `ManualResetEventSlim` is built on `TaskCompletionSource`:

```csharp
// The asynchronous counterpart of ManualResetEventSlim.
public sealed class AsyncManualResetEvent
{
    private volatile TaskCompletionSource _source = Create();

    // Without this option Set() could run the waiting code on the setting thread.
    private static TaskCompletionSource Create() => new(TaskCreationOptions.RunContinuationsAsynchronously);

    public Task WaitAsync(CancellationToken token = default) => _source.Task.WaitAsync(token);

    public void Set() => _source.TrySetResult();

    public void Reset()
    {
        var current = _source;
        if (current.Task.IsCompleted)
            Interlocked.CompareExchange(ref _source, Create(), current);
    }
}
```

[Ex04_Signals.cs](code/Examples/Ex04_Signals.cs)

After `Set`, `ManualResetEventSlim` lets everyone through until `Reset`. `AutoResetEvent` releases one and resets itself; there is no guarantee that every `Set` call releases its own thread.

```csharp
// Wait until a known number of operations has reported completion.
public static int Countdown(int workers)
{
    using var done = new CountdownEvent(workers);
    var completed = 0;
    for (var i = 0; i < workers; i++)
    {
        new Thread(() =>
        {
            Interlocked.Increment(ref completed);
            done.Signal();
        }).Start();
    }
    done.Wait();
    return completed;
}
```

[Ex04_Signals.cs](code/Examples/Ex04_Signals.cs)

```csharp
// No participant starts the next phase until all have finished the current one.
public static List<string> Phases(int participants, int phases)
{
    var log = new List<string>();
    using var barrier = new Barrier(participants, b => log.Add($"phase {b.CurrentPhaseNumber} done"));
    var threads = Enumerable.Range(0, participants).Select(_ => new Thread(() =>
    {
        for (var phase = 0; phase < phases; phase++)
            barrier.SignalAndWait();
    })).ToList();
    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());
    return log;
}
```

[Ex04_Signals.cs](code/Examples/Ex04_Signals.cs)

## Mutex

A `Mutex` belongs to a **thread**: only the acquirer may release it, so it cannot be held across `await`. A named mutex is visible to other processes.

```csharp
// Returns false when another owner (for example another process) already holds the name.
public static bool TryRunExclusively(string name, Action action)
{
    using var mutex = new Mutex(initiallyOwned: false, name);
    bool owned;
    try
    {
        owned = mutex.WaitOne(TimeSpan.Zero);
    }
    catch (AbandonedMutexException)
    {
        owned = true;   // the previous owner died while holding it; we own it now
    }
    if (!owned) return false;
    try
    {
        action();
        return true;
    }
    finally
    {
        mutex.ReleaseMutex();   // on the same thread that acquired it
    }
}
```

[Ex05_Kernel.cs](code/Examples/Ex05_Kernel.cs)

If the owner died without releasing, the next one gets `AbandonedMutexException` while already owning it. It signals that the protected data may be half-updated.

## ReaderWriterLockSlim

```csharp
public sealed class Registry : IDisposable
{
    private readonly ReaderWriterLockSlim _lock = new();
    private readonly Dictionary<string, int> _ids = [];

    public int GetOrAdd(string name)
    {
        _lock.EnterUpgradeableReadLock();     // readers continue; only one upgradeable holder
        try
        {
            if (_ids.TryGetValue(name, out var id)) return id;
            _lock.EnterWriteLock();
            try
            {
                return _ids[name] = _ids.Count + 1;
            }
            finally { _lock.ExitWriteLock(); }
        }
        finally { _lock.ExitUpgradeableReadLock(); }
    }

    public int Count
    {
        get
        {
            _lock.EnterReadLock();
            try { return _ids.Count; }
            finally { _lock.ExitReadLock(); }
        }
    }

    public void Dispose() => _lock.Dispose();
}
```

[Ex06_ReadWrite.cs](code/Examples/Ex06_ReadWrite.cs)

Only one thread at a time holds the upgradeable read. Recursion is off by default and a read cannot be upgraded to a write. The lock is thread-affine too: do not use it across `await`. It pays off only with long, frequent reads, so measure; for a dictionary [`ConcurrentDictionary`](../18-concurrency/advanced.en.md) is usually simpler.

## Best practices

- Take the simplest primitive that fits.
- Hold a lock briefly and never call foreign code under it.
- Always pass a `CancellationToken`, and a timeout where possible.
- Acquire several locks in one order.

## Common mistakes

- ❌ A `Mutex` or `ReaderWriterLockSlim` across `await`.
- ❌ A kernel `Semaphore` where `SemaphoreSlim` suffices.
- ❌ Disposing a semaphore while someone waits on or releases it.

## Related materials

- [Concurrency: deadlocks](../18-concurrency/advanced.en.md)
- Every synchronization mechanism — purpose, internals, cost: [18b · .NET synchronization catalog](../18b-synchronization-catalog/overview.en.md)

## Sources

- [Mutex](https://learn.microsoft.com/dotnet/api/system.threading.mutex)
- [ReaderWriterLockSlim](https://learn.microsoft.com/dotnet/api/system.threading.readerwriterlockslim)
- [ManualResetEventSlim](https://learn.microsoft.com/dotnet/api/system.threading.manualreseteventslim)
- [AutoResetEvent](https://learn.microsoft.com/dotnet/api/system.threading.autoresetevent)
