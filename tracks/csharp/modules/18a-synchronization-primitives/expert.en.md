---
title: "Synchronization primitives: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Synchronization primitives: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

There are two families. **Kernel objects** (`Mutex`, `Semaphore`, `EventWaitHandle`, the `WaitHandle` descendants) are managed by the operating system, can be named and cost more. **Lightweight** ones (`SemaphoreSlim`, `ManualResetEventSlim`, `Lock`, `ReaderWriterLockSlim`) work within a process. Before blocking a thread, `SemaphoreSlim` may spin for a short while. Instead of blocking a thread, `SemaphoreSlim.WaitAsync` returns a task completed by `Release`.

## Reference

| Type | Async wait | Reentrant | Thread-affine | Cross-process |
|---|---|---|---|---|
| `Lock` / `Monitor` | no | yes | yes | no |
| `SemaphoreSlim` | `WaitAsync` | no | no | no |
| `Semaphore` | no | no | no | named, Windows only |
| `Mutex` | no | yes | yes | named |
| `ReaderWriterLockSlim` | no | by policy | yes | no |
| `ManualResetEventSlim` | no | — | no | no |
| `AutoResetEvent` | no | — | no | a named `EventWaitHandle`, Windows only |

| `SemaphoreSlim` | Behaviour |
|---|---|
| `new(initial)` / `new(initial, max)` | without or with a maximum |
| `Wait`, `WaitAsync` | overloads with timeout and token; with a timeout they return `bool` |
| `Release()`, `Release(n)` | return permits; beyond the maximum, `SemaphoreFullException` |
| `CurrentCount` | free permits |
| `AvailableWaitHandle` | a handle for combined waits; a successful wait on it does not decrement the count |
| thread safety | everything except `Dispose` |
| waiter order | **not guaranteed**: neither FIFO nor LIFO |

`System.Threading.Lock` is reentrant and has `EnterScope()` and `TryEnter(...)`. The `lock` statement treats it specially only when the expression type is exactly `Lock`; cast to `object`, it is used through `Monitor`, which is a different lock.

| Type | Main members |
|---|---|
| `Monitor` | `Enter`, `TryEnter`, `Exit`, `Wait`, `Pulse`, `PulseAll` |
| `Semaphore` | `WaitOne`, `Release(n)`; a constructor with a name |
| `Mutex` | `WaitOne(timeout)`, `ReleaseMutex`, `TryOpenExisting` |
| `ReaderWriterLockSlim` | `Enter/TryEnter/Exit` for `ReadLock`, `UpgradeableReadLock`, `WriteLock` |
| `ManualResetEventSlim` | `Set`, `Reset`, `Wait(timeout, token)`, `IsSet` |
| `CountdownEvent` | `Signal`, `AddCount`, `TryAddCount`, `Wait`, `Reset` |
| `Barrier` | `SignalAndWait`, `AddParticipant`, `RemoveParticipant`, a post-phase action |
| `WaitHandle` | `WaitOne`, static `WaitAny`, `WaitAll` |

## Named objects and the OS

- Named `Semaphore` and `EventWaitHandle` are a Windows feature.
- A named `Mutex` works on Unix too; by default it is restricted to the user who created it.
- On Windows the `Global\` prefix makes a mutex visible in all sessions, `Local\` (the default) only in its own.

## RateLimiter

The `System.Threading.RateLimiting` package offers `ConcurrencyLimiter`, `TokenBucketRateLimiter`, `FixedWindowRateLimiter` and `SlidingWindowRateLimiter`. The common interface is `AttemptAcquire` (no waiting) and `AcquireAsync`; the result is a lease with `IsAcquired`.

```csharp
public static class Limiters
{
    public static ConcurrencyLimiter Create(int permits, int queue) => new(new ConcurrencyLimiterOptions
    {
        PermitLimit = permits,
        QueueLimit = queue,
        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
    });

    // Unlike a semaphore, the limiter refuses when the queue is full instead of growing it.
    public static async Task<bool> TryRunAsync(RateLimiter limiter, Func<Task> action, CancellationToken token = default)
    {
        using var lease = await limiter.AcquireAsync(1, token);
        if (!lease.IsAcquired) return false;
        await action();
        return true;
    }
}
```

[Ex07_RateLimiting.cs](code/Examples/Ex07_RateLimiting.cs)

Unlike a semaphore, the queue is bounded: on overflow you get a refusal, not a growing crowd of waiters. ASP.NET Core [rate limiting](../../recipes/rate-limiting/overview.en.md) is built on this.

## Gotchas

### An extra Release without a maximum

After an extra `Release()`, `new SemaphoreSlim(1)` has `CurrentCount == 2`: the one-at-a-time protection is silently gone. With `new SemaphoreSlim(1, 1)` you get `SemaphoreFullException`.

### Not reentrant

A second `Wait(0)` on a held `SemaphoreSlim(1,1)` returns `false` even on the same thread. A `WaitAsync` without timeout there hangs for ever.

### Not FIFO

You cannot count on the earlier arrival passing first. For ordering use a queue ([`Channel<T>`](../18-concurrency/advanced.en.md)) or a limiter with `OldestFirst`.

### `Lazy<Task<T>>` caches the failure

The second access returns the same faulted task and the factory does not run (there is a test).

### Mutex and another thread

`ReleaseMutex` from a thread that does not own the mutex throws `ApplicationException`. After `await` the continuation may run on another thread.

### Upgrading a read to a write

`EnterWriteLock` while holding `EnterReadLock` throws `LockRecursionException`.

### Release returns the previous count, and lock on object is another lock

```csharp
var semaphore = new SemaphoreSlim(0, 5);
Console.WriteLine(semaphore.Release(3));     // 0
Console.WriteLine(semaphore.CurrentCount);   // 3

var gate = new Lock();
object boxed = gate;
lock (boxed)                                 // warning CS9216
    Console.WriteLine(gate.IsHeldByCurrentThread);   // False
```

`Release` reports the number of permits **before** the call. A `Lock` instance cast to `object` is locked through `Monitor`, so it does not exclude those using it as a `Lock`.

### Misuse throws

`CountdownEvent.Signal` after reaching zero gives `InvalidOperationException`; `Monitor.Exit` without ownership gives `SynchronizationLockException`. Verified by [ReferenceFactsTests](code/Tests/Tests.cs).

### Retrying after a limiter refusal

After a refusal do not retry at once: increase the delay and add random jitter, otherwise clients come back all together.

## SpinLock and SpinWait

`SpinLock` waits busily and suits only very short sections where sleeping costs more than the work. It is a mutable struct: do not keep it in a `readonly` field and do not copy it.

```csharp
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
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

Re-acquiring is not supported: with owner tracking on it throws `LockRecursionException`, without it the thread hangs. `SpinWait` yields progressively. Use these only after measuring: `lock` is usually better.

## Interlocked and Volatile

A single variable can be updated without a lock by a compare-and-swap loop:

```csharp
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
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

`CompareExchange` returns the previous value: if it is not what you saw, retry. Two related fields cannot be protected this way. More on the memory model in [module 18](../18-concurrency/expert.en.md).

## LazyInitializer

Lazy initialization of a field without a separate `Lazy<T>` object:

```csharp
public sealed class Cache
{
    private Dictionary<string, int>? _map;

    // Under a race the factory may run more than once; only one result is published.
    public Dictionary<string, int> Map => LazyInitializer.EnsureInitialized(ref _map, () => []);
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

With this overload a race may create several instances, but only one is stored. If the factory must run exactly once, use `Lazy<T>`. The dictionary in the example does not become thread-safe.

## ThreadLocal

Each thread accumulates its own result, so no lock is needed:

```csharp
public static class PerThread
{
    public static int Sum(int[] values)
    {
        using var partial = new ThreadLocal<int>(() => 0, trackAllValues: true);
        Parallel.ForEach(values, value => partial.Value += value);
        return partial.Values.Sum();
    }
}
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

`Values` is available only with `trackAllValues: true`. `ThreadLocal<T>` does not follow `await` to another thread; `AsyncLocal<T>` does.

## BlockingCollection

A blocking producer–consumer queue:

```csharp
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
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

Waiting here occupies a thread. In async code use [`Channel<T>`](../18-concurrency/advanced.en.md).

## Parallel.ForEachAsync

An async loop with bounded concurrency and no hand-written semaphore:

```csharp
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
```

[Ex08_Other.cs](code/Examples/Ex08_Other.cs)

Overloads without `ParallelOptions` run at most `ProcessorCount` operations at once. For I/O set the degree explicitly.

## Trade-offs and alternatives

Often the best synchronization is no shared state: immutable data, `Channel<T>` (one owner of the state), `Parallel.ForEachAsync` with `MaxDegreeOfParallelism`, `ConcurrentDictionary`, `Interlocked`. Across several machines the primitives of this module do not work.

## Interview questions

**1. `SemaphoreSlim` versus `lock`?**

<details><summary>Answer</summary>

It admits N, can wait asynchronously, is not thread-affine and not reentrant.

</details>

**2. `SemaphoreSlim` versus `Semaphore`?**

<details><summary>Answer</summary>

The first is lightweight and in-process with `WaitAsync`; the second is a kernel object that can be named.

</details>

**3. Why the second constructor argument?**

<details><summary>Answer</summary>

The maximum: an extra `Release` becomes an error.

</details>

**4. Why `WaitAsync` before `try`?**

<details><summary>Answer</summary>

If the wait is cancelled, `finally` must not release a permit never obtained.

</details>

**5. Trick: does a semaphore guarantee a queue?**

<details><summary>Answer</summary>

No.

</details>

**6. Why can a `Mutex` not be used with `await`?**

<details><summary>Answer</summary>

It is thread-affine, and the continuation may run elsewhere.

</details>

**7. What does `AbandonedMutexException` mean?**

<details><summary>Answer</summary>

The previous owner ended without releasing; the mutex is yours, but the data is suspect.

</details>

**8. How do you build a lock per key?**

<details><summary>Answer</summary>

A dictionary of semaphores with a user count; the last user removes the entry.

</details>

**9. Why `RunContinuationsAsynchronously`?**

<details><summary>Answer</summary>

So waiters' code does not run inside `TrySetResult` on the signalling thread.

</details>

**10. When is `ReaderWriterLockSlim` worse than `lock`?**

<details><summary>Answer</summary>

With short critical sections or frequent writes its overhead does not pay off.

</details>

**11. How do you limit concurrent HTTP calls and refuse under overload?**

<details><summary>Answer</summary>

A `ConcurrencyLimiter` with `QueueLimit`.

</details>

**12. Trick: may you call a semaphore's `Dispose` concurrently with other methods?**

<details><summary>Answer</summary>

No, `Dispose` is not thread-safe.

</details>

## Cheat sheet

- `await s.WaitAsync(ct); try { ... } finally { s.Release(); }`
- `new SemaphoreSlim(n, n)`.
- Thread-affine: `Lock`, `Mutex`, `ReaderWriterLockSlim`, never across `await`.
- Waiter order is not guaranteed.

## Related materials

- [Concurrency: memory model and lock-free](../18-concurrency/expert.en.md)
- [Distributed rate limiter](../../../system-design/recipes/distributed-rate-limiter/overview.en.md)
- Every synchronization mechanism — purpose, internals, cost: [18b · .NET synchronization catalog](../18b-synchronization-catalog/overview.en.md)

## Sources

- [SemaphoreSlim.Release](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim.release)
- [Lock](https://learn.microsoft.com/dotnet/api/system.threading.lock)
- [System.Threading.RateLimiting](https://learn.microsoft.com/dotnet/api/system.threading.ratelimiting)
- [Semaphore](https://learn.microsoft.com/dotnet/api/system.threading.semaphore)
- [Semaphore and SemaphoreSlim](https://learn.microsoft.com/dotnet/standard/threading/semaphore-and-semaphoreslim)
- [SpinLock](https://learn.microsoft.com/dotnet/api/system.threading.spinlock)
- [LazyInitializer.EnsureInitialized](https://learn.microsoft.com/dotnet/api/system.threading.lazyinitializer.ensureinitialized)
- [Parallel.ForEachAsync](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync)
