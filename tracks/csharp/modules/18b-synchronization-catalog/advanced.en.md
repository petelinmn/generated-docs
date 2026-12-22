---
title: ".NET synchronization catalog: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, monitor, condition-variable, reader-writer-lock, barrier, countdown-event, mutex, compare-and-swap, task-completion-source, async-local, lazy-initialization]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET synchronization catalog: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). This level compares the mechanisms by their properties and covers the scenarios each of them is for. The async lock, the keyed lock and `RateLimiter` are covered in [module 18a](../18a-synchronization-primitives/advanced.en.md), deadlocks in [module 18](../18-concurrency/advanced.en.md#deadlocks).

## Properties of the mechanisms

| Mechanism | Thread-affine | `await` | Cross-process | Reentrant | Timeout | `CancellationToken` | Uncontended, ns |
|---|---|---|---|---|---|---|---|
| `Interlocked.Increment` | — | — | — | — | — | — | 7 |
| `lock` with `Lock` | yes | no | no | yes | `TryEnter` | no | 27 |
| `lock (object)`, `Monitor` | yes | no | no | yes | `TryEnter` | no | 31 |
| `SpinLock` | only with `enableThreadOwnerTracking` | no | no | no: an exception or a hang | `TryEnter` | no | 27 |
| `ReaderWriterLockSlim` | yes | no | no | only with `SupportsRecursion` | `TryEnter*Lock` | no | 25 |
| `SemaphoreSlim` | no | `WaitAsync` | no | no | yes | yes | 58 |
| `ManualResetEventSlim` | no | no | no | — | yes | yes | 27 (`Set` + `Reset`) |
| `CountdownEvent`, `Barrier` | no | no | no | — | yes | yes | — |
| `Mutex` | yes | no | yes, when named | yes | yes | no | 660 |
| `Semaphore` | no | no | yes, when named | no | yes | no | 600 |
| `AutoResetEvent`, `ManualResetEvent` | no | no | yes, when named | — | yes | no | 580 (`Set` + `WaitOne`) |

The numbers are an "acquire and release" pair on one thread, Release build, .NET 11, our machine (20 logical processors); the method is in the [expert level](expert.en.md#cost). "Thread-affine" means only the acquiring thread may release it — which is why such a mechanism cannot be held across `await`: the continuation may run on another thread.

On Linux only `Mutex` supports a name. A named `Semaphore` or `EventWaitHandle` throws `PlatformNotSupportedException: The named version of this synchronization primitive is not supported on this platform.`, while the same objects without a name are created normally, and a named `Mutex` (including one with the `Global\` prefix) works (verified on Ubuntu 24.04 in WSL, .NET 11). The documentation states the same restriction for macOS.

## A condition variable: `Monitor.Wait` and `PulseAll`

`Monitor.Wait` atomically releases the lock and goes to sleep; `Pulse` wakes one waiter, `PulseAll` wakes all of them. A woken thread re-acquires the lock and **re-checks the condition in a loop**: while it was waiting for the lock, the state may have changed.

```csharp
// A one-shot gate: threads wait until Open() is called. Wait() re-checks the condition in a loop,
// because a waiter may wake up spuriously or after another thread changed the state.
public sealed class Latch
{
    private readonly object _gate = new();
    private bool _open;

    public void Open()
    {
        lock (_gate)
        {
            _open = true;
            Monitor.PulseAll(_gate); // wake every waiter; they re-acquire the lock one by one
        }
    }

    public bool Wait(TimeSpan timeout)
    {
        lock (_gate)
        {
            var deadline = Environment.TickCount64 + (long)timeout.TotalMilliseconds;
            while (!_open)
            {
                var left = deadline - Environment.TickCount64;
                if (left <= 0 || !Monitor.Wait(_gate, (int)left)) return _open;
            }
            return true;
        }
    }
}
```

`Monitor` has no memory: a `Pulse` with nobody waiting is lost.

```csharp
// A Pulse with no waiter is lost: Monitor has no memory, unlike an event or a semaphore.
public static bool PulseBeforeWait()
{
    var gate = new object();
    lock (gate) Monitor.Pulse(gate);
    lock (gate) return Monitor.Wait(gate, 50); // false: nobody pulses again
}
```

`PulseBeforeWait()` returns `false`: `Wait` slept through its 50 ms. That is why a signal always comes with a flag (`_open`), and the wait checks the flag. If you need a signal "with memory", take `ManualResetEventSlim` or `SemaphoreSlim`.

`Wait` and `Pulse` outside a `lock` on the same object throw `SynchronizationLockException`. `System.Threading.Lock` has no condition variable — use `lock (object)`.

## Many readers, one writer

`ReaderWriterLockSlim` lets any number of readers in parallel, and one writer. The third mode is the **upgradeable read**: one thread may hold it together with readers, and only that thread may move to writing without releasing the lock.

```csharp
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
```

The test: 1000 parallel `Get` calls over 10 keys loaded each key exactly once. Requesting a write while holding a plain read lock is not allowed: `LockRecursionException` with the hint "use an upgrade lock in place of the read lock".

`ReaderWriterLockSlim` pays off only if reading under the lock takes long or there are very many readers: a read acquisition costs as much as `lock`. For data that rarely changes an [immutable snapshot with a swapped reference](../06a-collections-catalog/advanced.en.md#immutable-collections-working-fast) is usually better — readers take no locks at all.

In async code `ConcurrentExclusiveSchedulerPair` gives the same: tasks on `ConcurrentScheduler` run in parallel, a task on `ExclusiveScheduler` runs alone, when no concurrent ones run.

```csharp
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
```

The test: three readers were inside at the same time, none during the write. A limitation: exclusivity holds only for synchronous stretches of code. While an exclusive task waits on `await`, it is not running, and the scheduler may start other tasks.

## Signals between threads

| Problem | Mechanism |
|---|---|
| start everyone at once | `ManualResetEventSlim` |
| wait for N workers | `CountdownEvent` |
| N participants go through phases together | `Barrier` |
| hand the turn to exactly one | `AutoResetEvent` or `SemaphoreSlim(0)` |
| wait for a condition over shared state | `Monitor.Wait`/`PulseAll` |

`Barrier` runs an action after each phase — exactly once, when the last participant arrives:

```csharp
// Barrier: N participants meet after each phase; the post-phase action runs once per phase.
public static IReadOnlyList<string> Phases(int participants, int phases)
{
    var log = new List<string>();
    using var barrier = new Barrier(participants, b => log.Add($"phase {b.CurrentPhaseNumber} done"));
    var threads = Enumerable.Range(0, participants).Select(_ => new Thread(() =>
    {
        for (var p = 0; p < phases; p++) barrier.SignalAndWait(); // work for phase p, then wait for the others
    })).ToList();
    threads.ForEach(t => t.Start());
    threads.ForEach(t => t.Join());
    return log;
}
```

`Phases(3, 3)` returns `phase 0 done`, `phase 1 done`, `phase 2 done`. If the action throws, all participants get `BarrierPostPhaseException`. The number of participants can change on the fly: `AddParticipant`, `RemoveParticipant`.

`CountdownEvent.Signal()` beyond the counter throws `InvalidOperationException` ("decrement the event's count below zero"); to add work on the fly use `AddCount`, `TryAddCount`.

## `Mutex`: the owner and the abandoned mutex

A mutex has an owner — the thread that acquired it. Only it may release the mutex, otherwise `ApplicationException`:

```csharp
// Only the owner thread may release a mutex.
public static string ReleaseFromOtherThread()
{
    using var mutex = new Mutex();
    mutex.WaitOne();
    string result = "";
    var other = new Thread(() =>
    {
        try { mutex.ReleaseMutex(); result = "released"; }
        catch (ApplicationException e) { result = e.GetType().Name; }
    });
    other.Start();
    other.Join();
    mutex.ReleaseMutex();
    return result;
}
```

If a thread exits without releasing a mutex, the mutex is **abandoned**: the next waiter gets it together with `AbandonedMutexException`. It is a warning: the data the mutex protected may have been left inconsistent.

```csharp
// A thread that exits while owning a mutex abandons it: the next waiter gets the mutex
// together with AbandonedMutexException — a signal that the protected state may be broken.
public static string Abandoned()
{
    using var mutex = new Mutex();
    var owner = new Thread(() => mutex.WaitOne()); // never released
    owner.Start();
    owner.Join();
    try
    {
        mutex.WaitOne();
        return "acquired";
    }
    catch (AbandonedMutexException)
    {
        mutex.ReleaseMutex(); // we own it now
        return "abandoned";
    }
}
```

`Mutex` is reentrant: the owner may acquire it again and must call `ReleaseMutex` as many times. Inside one process `Mutex` is not needed: `lock` is 25 times cheaper.

## Atomic operations: the CAS loop and publication

`Interlocked.CompareExchange(ref x, new, expected)` writes `new` only if `x` still holds `expected`, and returns what was there. A loop around it makes any "read — compute — write" atomic:

```csharp
// A compare-and-swap loop: any "read, compute, write" can be made atomic this way.
public static int AtomicMax(ref int target, int value)
{
    var current = Volatile.Read(ref target);
    while (value > current)
    {
        var seen = Interlocked.CompareExchange(ref target, value, current);
        if (seen == current) return value; // our write won
        current = seen;                    // someone else changed it: retry with the new value
    }
    return current;
}
```

The test: `Parallel.For` over 10,000 values left the maximum at `9999`. The function in the loop may run several times, so it must be pure. The same technique for references to immutable objects is in [exercise 5](exercises.en.md).

Bit flags — `Interlocked.Or` and `Interlocked.And` (.NET 5+): they return the **previous** value, which tells who set the flag first.

```csharp
// Interlocked.Or / And (.NET 5+) set and clear bits atomically and return the old value.
public static (int Before, int After) SetFlag(ref int flags, int flag)
{
    var before = Interlocked.Or(ref flags, flag);
    return (before, Volatile.Read(ref flags));
}
```

**Safe publication.** The compiler and the processor may reorder reads and writes. If one thread fills data and raises a flag, and another checks the flag and reads the data, order is needed: `Volatile.Write` for the flag (a write with release semantics: earlier writes do not move after it) and `Volatile.Read` (a read with acquire semantics: later reads do not move before it).

```csharp
// Safe publication: the writer fills the data, then sets the flag with release semantics;
// the reader checks the flag with acquire semantics and only then reads the data.
public sealed class Publication
{
    private int[] _data = [];
    private bool _ready;

    public void Publish(int[] data)
    {
        _data = data;
        Volatile.Write(ref _ready, true); // earlier writes cannot move after this one
    }

    public int[]? TryRead() =>
        Volatile.Read(ref _ready) ? _data : null; // later reads cannot move before this one
}
```

`lock`, `Interlocked` and all synchronization primitives emit full barriers themselves; `Volatile` is needed only when you do without them. More on the memory model in [module 18](../18-concurrency/expert.en.md#the-memory-model-volatile-volatile-and-barriers).

## Async coordination

**`TaskCompletionSource`** turns a callback, an event or a signal into a `Task`. By default the continuations of awaiting code run **synchronously on the thread that called `SetResult`**: that thread may get stuck in foreign code for a long time or hit a deadlock if it holds a lock. The `RunContinuationsAsynchronously` flag sends continuations to the thread pool:

```csharp
// TaskCompletionSource turns a callback or an event into a Task.
// RunContinuationsAsynchronously keeps the awaiting code off the thread that calls SetResult.
public static bool ContinuationRunsOnSetter(TaskCreationOptions options)
{
    var tcs = new TaskCompletionSource(options);
    var continuationThread = 0;
    var continuation = tcs.Task.ContinueWith(
        _ => continuationThread = Environment.CurrentManagedThreadId,
        TaskContinuationOptions.ExecuteSynchronously);
    var setter = new Thread(() => tcs.SetResult());
    setter.Start();
    setter.Join();
    continuation.Wait();
    return continuationThread == setter.ManagedThreadId;
}
```

`ContinuationRunsOnSetter(None)` returns `true`, with the flag — `false`. Create a `TaskCompletionSource` with this flag unless you are sure a synchronous continuation is safe.

**`Channel<T>`** is an async producer–consumer queue. A bounded channel (`CreateBounded`) makes the producer wait when the buffer is full — natural backpressure:

```csharp
// A bounded channel: the producer waits (asynchronously) when the buffer is full.
public static async Task<int> SumThroughChannel(int count, int capacity)
{
    var channel = Channel.CreateBounded<int>(new BoundedChannelOptions(capacity)
    {
        SingleReader = true,
        FullMode = BoundedChannelFullMode.Wait,
    });

    var producer = Task.Run(async () =>
    {
        for (var i = 1; i <= count; i++) await channel.Writer.WriteAsync(i);
        channel.Writer.Complete();
    });

    var sum = 0;
    await foreach (var item in channel.Reader.ReadAllAsync()) sum += item;
    await producer;
    return sum;
}
```

`SingleReader = true` and `SingleWriter = true` let the channel use a faster implementation if you guarantee a single reader or writer. More in [module 18](../18-concurrency/advanced.en.md#producer-and-consumer-channelt).

## Logical-flow data: `AsyncLocal<T>`

`AsyncLocal<T>` is stored in the execution context (`ExecutionContext`), which is copied on `await`, `Task.Run` and thread start. The value flows **down** — into called async methods, but a change inside them **does not flow back** to the caller:

```csharp
// AsyncLocal flows into awaited calls, but a change made inside them does not flow back.
private static readonly AsyncLocal<string?> s_requestId = new();

public static async Task<(string? Inside, string? After)> FlowDown()
{
    s_requestId.Value = "outer";
    var inside = await Inner();
    return (inside, s_requestId.Value);

    static async Task<string?> Inner()
    {
        await Task.Yield();
        var seen = s_requestId.Value;  // "outer": inherited
        s_requestId.Value = "inner";   // visible only here and below
        return seen;
    }
}
```

`FlowDown()` returns `("outer", "outer")`. This is by design: parallel branches do not see each other's changes. Do not store a mutable object shared between branches in an `AsyncLocal`: everyone sees changes to its contents.

## One-time initialization

| `Lazy<T>` mode | How many times the factory runs | Factory exception |
|---|---|---|
| `ExecutionAndPublication` (default) | once | cached: every `Value` rethrows it |
| `PublicationOnly` | by every thread that got there; the first result is kept | not cached: the next `Value` tries again |
| `None` | no synchronization; single thread only | cached |

```csharp
// ExecutionAndPublication runs the factory once; PublicationOnly lets every racing thread run it
// and keeps the first result. Returns how many times the factory ran with `threads` racing threads.
public static int FactoryRuns(LazyThreadSafetyMode mode, int threads)
{
    var runs = 0;
    using var start = new Barrier(threads);
    var lazy = new Lazy<int>(() =>
    {
        Interlocked.Increment(ref runs);
        Thread.Sleep(50); // wide window for the race
        return 1;
    }, mode);
    var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
    {
        start.SignalAndWait();
        _ = lazy.Value;
    })).ToList();
    workers.ForEach(t => t.Start());
    workers.ForEach(t => t.Join());
    return runs;
}
```

In the experiment with 8 threads the factory ran once with `ExecutionAndPublication` and 8 times with `PublicationOnly`. Caching the exception is a common trap: if the first configuration load failed because of the network, `Lazy` keeps throwing that error until the process restarts.

```csharp
// With ExecutionAndPublication an exception from the factory is cached: every later Value rethrows it.
public static (string First, string Second) CachedFailure()
{
    var attempts = 0;
    var lazy = new Lazy<int>(() => throw new InvalidOperationException($"attempt {++attempts}"));
    string Try() { try { return lazy.Value.ToString(); } catch (InvalidOperationException e) { return e.Message; } }
    return (Try(), Try());
}
```

Result: `("attempt 1", "attempt 1")` — the factory was not called again. If the failure should be retried, use `PublicationOnly` or your own code with `Interlocked.CompareExchange`. For async loading — `Lazy<Task<T>>` and its gotchas in [module 18a](../18a-synchronization-primitives/advanced.en.md#async-lazy-initialization).

`LazyInitializer.EnsureInitialized` does the same for a field without creating a `Lazy<T>` object:

```csharp
// LazyInitializer: lazy initialization of a field without allocating a Lazy<T> object.
private static Dictionary<string, int>? s_table;
private static object? s_tableLock;
private static bool s_tableReady;

public static int TableSize() =>
    LazyInitializer.EnsureInitialized<Dictionary<string, int>>(ref s_table, ref s_tableReady, ref s_tableLock,
        () => new Dictionary<string, int> { ["a"] = 1, ["b"] = 2 }).Count;
```

## Best practices

- First avoid shared mutable state: immutable data, a copy per thread, message passing through `Channel<T>`.
- A single variable — `Interlocked`; a section without `await` — `lock` with `Lock`; a section with `await` — `SemaphoreSlim(1, 1)`.
- Hold a lock as briefly as possible and do not call foreign code under it: event handlers, virtual methods, `SetResult` without `RunContinuationsAsynchronously`.
- Always acquire several locks in the same order ([exercise 4](exercises.en.md)).
- Waiting without a timeout or cancellation only where a hang is impossible; elsewhere `TryEnter(timeout)`, `Wait(timeout, token)`, `WaitAsync(token)`.
- Kernel objects (`Mutex`, `Semaphore`, `EventWaitHandle`) — only for cross-process synchronization or `WaitHandle.WaitAny`.

## Common mistakes

- ❌ `Monitor.Wait` without a loop re-checking the condition → ✅ `while (!condition) Monitor.Wait(gate)`.
- ❌ `Pulse` without a state flag → ✅ first change the flag under the lock, then `Pulse`.
- ❌ Requesting a write under a plain `ReaderWriterLockSlim` read lock → ✅ `EnterUpgradeableReadLock`.
- ❌ `TaskCompletionSource` without `RunContinuationsAsynchronously` and `SetResult` under a lock → ✅ the flag or `SetResult` after leaving the `lock`.
- ❌ `Lazy<T>` for a load that may fail temporarily → ✅ `PublicationOnly` or a retry.
- ❌ Expecting an `AsyncLocal` value set in a nested `await`ed method → ✅ return the value as a result.
- ❌ Ignoring `AbandonedMutexException` → ✅ check and restore the protected data.

## Comparison with other tracks

| .NET | Go | Python | Rust |
|---|---|---|---|
| `lock` / `Lock` | `sync.Mutex` | `threading.Lock`, `RLock` | `std::sync::Mutex` |
| `ReaderWriterLockSlim` | `sync.RWMutex` | — | `RwLock` |
| `Monitor.Wait`/`Pulse` | `sync.Cond` | `threading.Condition` | `Condvar` |
| `SemaphoreSlim` | a buffered channel | `threading.Semaphore`, `asyncio.Semaphore` | `tokio::sync::Semaphore` |
| `CountdownEvent` | `sync.WaitGroup` | — | — |
| `Barrier` | — | `threading.Barrier` | `Barrier` |
| `ManualResetEventSlim` | closing a channel | `threading.Event` | — |
| `Interlocked` | `sync/atomic` | — (GIL) | `AtomicUsize` and others |
| `Lazy<T>` | `sync.Once` | — | `OnceLock`, `LazyLock` |
| `ThreadLocal<T>` | — | `threading.local` | `thread_local!` |
| `AsyncLocal<T>` | `context.Context` | `contextvars` | — |
| `Channel<T>` | `chan` | `queue.Queue`, `asyncio.Queue` | `mpsc` |

More: [Go: synchronization and context](../../../golang/modules/10-synchronization-and-context/overview.en.md), [Python: threads and processes](../../../python/modules/15-concurrency/overview.en.md), [Rust: concurrency](../../../rust/modules/12-concurrency/overview.en.md).

## Related materials

- Next: [expert level](expert.en.md) — internals, cost, gotchas, interview questions
- Async locks, the keyed lock, `RateLimiter`: [18a · Synchronization primitives](../18a-synchronization-primitives/advanced.en.md)
- Deadlocks, `Parallel`, PLINQ: [18 · Concurrency](../18-concurrency/advanced.en.md)
- Immutable snapshots and thread-safe collections: [06a · .NET collections catalog](../06a-collections-catalog/advanced.en.md)
- Language-agnostic deadlocks: [OS: deadlocks](../../../operating-systems/modules/05-deadlocks/overview.en.md)
- Async: [10a · .NET async catalog](../10a-async-catalog/overview.en.md)

## Sources

- [`Monitor.Wait`](https://learn.microsoft.com/dotnet/api/system.threading.monitor.wait)
- [`ReaderWriterLockSlim` class](https://learn.microsoft.com/dotnet/api/system.threading.readerwriterlockslim)
- [`ConcurrentExclusiveSchedulerPair` class](https://learn.microsoft.com/dotnet/api/system.threading.tasks.concurrentexclusiveschedulerpair)
- [`Barrier` class](https://learn.microsoft.com/dotnet/api/system.threading.barrier)
- [`Mutex` class](https://learn.microsoft.com/dotnet/api/system.threading.mutex)
- [`TaskCreationOptions.RunContinuationsAsynchronously`](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcreationoptions)
- [`AsyncLocal<T>` class](https://learn.microsoft.com/dotnet/api/system.threading.asynclocal-1)
- [`LazyThreadSafetyMode` enum](https://learn.microsoft.com/dotnet/api/system.threading.lazythreadsafetymode)
- [Named synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives#waithandle-class-and-lightweight-synchronization-types)
