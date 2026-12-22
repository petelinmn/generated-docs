---
title: ".NET synchronization catalog: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 18b-synchronization-catalog
part: 3
tags: [synchronization, lock, monitor, interlocked, semaphore, mutex, reader-writer-lock, manual-reset-event, countdown-event, barrier, thread-local, async-local, lazy-initialization, concurrency]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET synchronization catalog: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [18 · Concurrency](../18-concurrency/basics.en.md) — threads, data races, `lock`, `Interlocked` · **Time:** ~2 h

[Module 18](../18-concurrency/overview.en.md) explains why synchronization is needed, and [module 18a](../18a-synchronization-primitives/overview.en.md) covers `SemaphoreSlim` and async locks in detail. This module collects **all** synchronization mechanisms of .NET 11: for each one, what it is, when to use it and a minimal example. Scenarios are in the [advanced level](advanced.en.md), internals and costs in the [expert level](expert.en.md). The examples live in [code/Examples](code/Examples/Ex01_Locks.cs) and are checked by tests (`dotnet test` in `code/`).

## Mechanisms map

The mechanisms are grouped by the problem they solve:

| Problem | Mechanisms |
|---|---|
| Mutual exclusion: one thread in a section | `lock` with `Lock` or `object`, `Monitor`, `SpinLock`, `Mutex`, `SemaphoreSlim(1, 1)` for `async` |
| Many readers or one writer | `ReaderWriterLockSlim`, `ConcurrentExclusiveSchedulerPair` |
| Limit the number of participants | `SemaphoreSlim`, `Semaphore`, `RateLimiter` ([module 18a](../18a-synchronization-primitives/expert.en.md)) |
| A "go ahead" signal | `ManualResetEventSlim`, `AutoResetEvent`, `ManualResetEvent`, `Monitor.Wait`/`Pulse`, `TaskCompletionSource` |
| Wait for N participants | `CountdownEvent`, `Barrier`, `Task.WhenAll` |
| An atomic operation without a lock | `Interlocked`, `Volatile` |
| Separate data for each thread | `ThreadLocal<T>`, `[ThreadStatic]`, `AsyncLocal<T>` |
| One-time initialization | `Lazy<T>`, `LazyInitializer` |
| Passing data between threads | `Channel<T>`, `BlockingCollection<T>`, thread-safe collections ([06a](../06a-collections-catalog/basics.en.md#thread-safe-collections)) |
| Stopping work | `CancellationToken` |

The main distinction is **user space or the OS kernel**. `lock`, `SpinLock`, `SemaphoreSlim`, `ManualResetEventSlim`, `ReaderWriterLockSlim` (the *Slim* suffix) work inside the process and cost almost nothing without contention. `Mutex`, `Semaphore`, `AutoResetEvent`, `ManualResetEvent` are kernel objects: every operation is a system call, about 20 times more expensive ([measurement](expert.en.md#cost)), but other processes can see them.

## Mutual exclusion: `lock`

`lock` lets only one thread into the block; the others wait. Since .NET 9 there is a dedicated type for locking, `System.Threading.Lock` — it is faster than `lock (object)`, and the compiler calls its methods itself:

```csharp
// The lock guards an invariant: balance never goes below zero, even with many threads.
public sealed class Account(decimal balance)
{
    private readonly Lock _lock = new(); // .NET 9+: a dedicated lock type, faster than lock(object)
    private decimal _balance = balance;

    public decimal Balance
    {
        get { lock (_lock) return _balance; }
    }

    public bool TryWithdraw(decimal amount)
    {
        lock (_lock)
        {
            if (_balance < amount) return false; // check and act under the same lock
            _balance -= amount;
            return true;
        }
    }

    public void Deposit(decimal amount)
    {
        lock (_lock) _balance += amount;
    }
}
```

The check and the change are under **one** lock: otherwise two threads could both see a sufficient balance and both withdraw. The test withdraws 1 in 2000 parallel calls from an account with 1000: exactly 1000 withdrawals succeed, the balance is 0.

Rules of `lock`:

- lock a private object (`private readonly Lock _lock = new()`), not `this`, a type or a string: foreign code may lock them too;
- `await` is not allowed inside `lock` — compiler error CS1996; for async code use `SemaphoreSlim` ([below](#limit-the-number-of-participants-semaphoreslim));
- `Lock` is reentrant: a thread that already holds the lock may enter again.

`Lock` also has explicit methods: `EnterScope()` for `using` and `TryEnter(timeout)` when waiting forever is not an option:

```csharp
// EnterScope returns a ref struct; `using` releases the lock even on exceptions.
public static int Reentrant()
{
    var gate = new Lock();
    using (gate.EnterScope())
    using (gate.EnterScope()) // Lock is reentrant for the owning thread
        return gate.IsHeldByCurrentThread ? 2 : 0;
}
```

```csharp
// TryEnter with a timeout: give up instead of waiting forever.
public static bool TryWhileHeldElsewhere(TimeSpan timeout)
{
    var gate = new Lock();
    using var held = new ManualResetEventSlim();
    using var release = new ManualResetEventSlim();
    var owner = new Thread(() =>
    {
        using (gate.EnterScope())
        {
            held.Set();
            release.Wait();
        }
    });
    owner.Start();
    held.Wait();
    var acquired = gate.TryEnter(timeout);
    if (acquired) gate.Exit();
    release.Set();
    owner.Join();
    return acquired;
}
```

The compiler turns `lock (object)` into `Monitor.Enter` and `Monitor.Exit` calls inside `try`/`finally`:

```csharp
// The classic pattern the compiler generates for lock(object).
public static int MonitorPattern(object gate, Func<int> body)
{
    var lockTaken = false;
    try
    {
        Monitor.Enter(gate, ref lockTaken);
        return body();
    }
    finally
    {
        if (lockTaken) Monitor.Exit(gate);
    }
}
```

## Atomic operations: `Interlocked`

A single variable does not need a lock. `Interlocked` performs an operation on an `int`, a `long` or a reference atomically: `Increment`, `Decrement`, `Add`, `Exchange`, `CompareExchange`, `And`, `Or`.

```csharp
// volatile does not make ++ atomic: read, add and write are three steps.
private static volatile int s_volatile;
private static int s_interlocked;

public static (int Volatile, int Interlocked) Count(int threads, int perThread)
{
    s_volatile = 0;
    s_interlocked = 0;
    var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
    {
        for (var i = 0; i < perThread; i++)
        {
            s_volatile++;                                // lost updates
            Interlocked.Increment(ref s_interlocked);
        }
    })).ToList();
    workers.ForEach(t => t.Start());
    workers.ForEach(t => t.Join());
    return (s_volatile, s_interlocked);
}
```

In the experiment with 4 threads making 1,000,000 increments each, the `volatile` counter gave `2 098 912`, and `Interlocked` exactly `4 000 000`. The `volatile` keyword does not make `++` atomic: read, add and write are three steps, and threads overwrite each other's results.

## Limit the number of participants: `SemaphoreSlim`

A semaphore is a counter of permits. `Wait`/`WaitAsync` takes a permit (or waits), `Release` returns it. With `WaitAsync` it is the main tool of async code: limit parallel requests or protect a section with `await`.

```csharp
// At most `limit` operations run at once; returns the peak concurrency actually observed.
public static async Task<int> PeakConcurrency(int jobs, int limit)
{
    using var semaphore = new SemaphoreSlim(limit, limit);
    int running = 0, peak = 0;

    async Task Job()
    {
        await semaphore.WaitAsync(); // before try: if the wait throws, there is nothing to release
        try
        {
            var now = Interlocked.Increment(ref running);
            Atomics.AtomicMax(ref peak, now);
            await Task.Delay(10);
            Interlocked.Decrement(ref running);
        }
        finally
        {
            semaphore.Release();
        }
    }

    await Task.WhenAll(Enumerable.Range(0, jobs).Select(_ => Job()));
    return peak;
}
```

`PeakConcurrency(30, 3)` never returns more than 3. The order is fixed: `WaitAsync` **before** `try`, `Release` in `finally`. In detail, with gotchas, — in [module 18a](../18a-synchronization-primitives/basics.en.md).

`SemaphoreSlim(1, 1)` is the async counterpart of `lock`:

```csharp
// SemaphoreSlim(1, 1) is the standard async mutex: lock cannot contain await.
private static readonly SemaphoreSlim s_fileGate = new(1, 1);

public static async Task AppendAsync(List<string> log, string line)
{
    await s_fileGate.WaitAsync();
    try
    {
        await Task.Yield(); // simulated I/O while the "lock" is held
        log.Add(line);
    }
    finally
    {
        s_fileGate.Release();
    }
}
```

## Signals: events

An event here is a flag that threads wait for. Do not confuse it with C# events (`event`).

| Type | How it works |
|---|---|
| `ManualResetEventSlim` | a gate: `Set` opens it for everyone until `Reset` is called |
| `AutoResetEvent` | a turnstile: `Set` lets exactly one waiter through and closes by itself |
| `ManualResetEvent` | like `ManualResetEventSlim`, but a kernel object |
| `CountdownEvent` | opens when its counter reaches zero |
| `Barrier` | N participants wait for each other at the end of each phase |

A gate — start threads at the same time:

```csharp
// ManualResetEventSlim is a gate: once set, it lets everyone through until Reset.
public static int StartTogether(int workers)
{
    using var start = new ManualResetEventSlim(false);
    var passed = 0;
    var threads = Enumerable.Range(0, workers).Select(_ => new Thread(() =>
    {
        start.Wait();
        Interlocked.Increment(ref passed);
    })).ToList();
    threads.ForEach(t => t.Start());
    start.Set(); // releases all waiters at once
    threads.ForEach(t => t.Join());
    return passed;
}
```

Wait for N workers:

```csharp
// CountdownEvent: wait until N workers have reported.
public static int[] FanOut(int workers)
{
    var results = new int[workers];
    using var done = new CountdownEvent(workers);
    for (var i = 0; i < workers; i++)
    {
        var index = i;
        ThreadPool.QueueUserWorkItem(_ =>
        {
            results[index] = index * index;
            done.Signal();
        });
    }
    done.Wait();
    return results;
}
```

`AutoResetEvent` does not count signals: two `Set` calls in a row with no waiter leave one signal.

```csharp
// AutoResetEvent lets exactly one waiter through per Set, then closes itself.
// It does not count: two Sets with no waiter leave a single signal.
public static (bool First, bool Second) AutoDoesNotCount()
{
    using var signal = new AutoResetEvent(false);
    signal.Set();
    signal.Set();
    return (signal.WaitOne(0), signal.WaitOne(0));
}
```

Result: `(True, False)`. If signals must be counted, use a semaphore.

## Thread data: `ThreadLocal<T>` and `AsyncLocal<T>`

Sometimes no synchronization is needed at all: each thread has its own copy of the data.

- **`ThreadLocal<T>`** — a value per thread; with `trackAllValues: true` you can collect all values at the end.
- **`[ThreadStatic]`** — a static field that each thread has its own copy of; the initializer runs on one thread only ([gotcha](expert.en.md#the-threadstatic-initializer)).
- **`AsyncLocal<T>`** — a value per logical flow of execution: it passes through `await` even if the continuation runs on another thread. `Activity.Current` and logging scopes work this way.

```csharp
// Each thread counts into its own slot without locks; Values combines them at the end.
public static (int Total, int Slots) LocalCounters(int threads, int perThread)
{
    using var local = new ThreadLocal<int>(() => 0, trackAllValues: true);
    var workers = Enumerable.Range(0, threads).Select(_ => new Thread(() =>
    {
        for (var i = 0; i < perThread; i++) local.Value++;
    })).ToList();
    workers.ForEach(t => t.Start());
    workers.ForEach(t => t.Join());
    return (local.Values.Sum(), local.Values.Count);
}
```

`LocalCounters(4, 10_000)` returns `(40000, 4)`: four threads, four slots, no locks.

## One-time initialization: `Lazy<T>`

`Lazy<T>` computes the value on the first access to `Value`. The default mode (`ExecutionAndPublication`) guarantees that the factory runs once, even if 8 threads request `Value` at the same time:

```csharp
private static readonly Lazy<Settings> s_settings = new(() => Settings.Load());
public static Settings Current => s_settings.Value;
```

The modes and the cached-exception gotcha are in the [advanced level](advanced.en.md#one-time-initialization).

## Async coordination

Async code does not block threads — it waits for tasks:

| Problem | Mechanism |
|---|---|
| Protect a section with `await` | `SemaphoreSlim(1, 1)` + `WaitAsync` |
| Turn a callback into a `Task` | `TaskCompletionSource` |
| Producer–consumer | `Channel<T>` |
| Stop many operations | `CancellationTokenSource.Cancel` |
| Wait for all | `Task.WhenAll` |

```csharp
// CancellationToken is a one-way broadcast signal: many listeners, one Cancel.
public static async Task<int> StopWorkers(int workers)
{
    using var cts = new CancellationTokenSource();
    var stopped = 0;
    var tasks = Enumerable.Range(0, workers).Select(_ => Task.Run(async () =>
    {
        try { await Task.Delay(Timeout.Infinite, cts.Token); }
        catch (OperationCanceledException) { Interlocked.Increment(ref stopped); }
    })).ToArray();
    await cts.CancelAsync();
    await Task.WhenAll(tasks);
    return stopped;
}
```

## Cross-process synchronization: `Mutex`

A named `Mutex` is visible to all processes on the machine. The classic case is "only one copy of the program runs":

```csharp
// The classic "only one copy of the app" check. createdNew is false if the name already exists.
public static (bool FirstCreated, bool SecondCreated) SingleInstance(string name)
{
    using var first = new Mutex(initiallyOwned: false, name, out var firstCreated);
    using var second = new Mutex(initiallyOwned: false, name, out var secondCreated);
    return (firstCreated, secondCreated);
}
```

A second `Mutex` with the same name opens the existing object: `createdNew == false`. Only the thread that acquired a mutex may release it.

## Choosing a mechanism

```mermaid
flowchart TD
    A[Data shared between threads] --> B{Can it stay unshared?}
    B -- yes --> C[ThreadLocal / AsyncLocal / a copy]
    B -- no --> D{A single variable?}
    D -- yes --> E[Interlocked]
    D -- no --> F{Is there await inside?}
    F -- yes --> G[SemaphoreSlim 1,1 + WaitAsync]
    F -- no --> H{Other processes?}
    H -- yes --> I[Named Mutex]
    H -- no --> J{Reads far more often than writes?}
    J -- yes --> K[ReaderWriterLockSlim or immutable data]
    J -- no --> L[lock with Lock]
```

For queues and dictionaries shared between threads, a ready [thread-safe collection](../06a-collections-catalog/advanced.en.md#thread-safe-collections-atomic-but-not-everything) or `Channel<T>` is better: no locks of your own are needed.

## Beginner mistakes

- ❌ `lock (this)` or `lock (typeof(X))` → ✅ a private field `private readonly Lock _lock = new()`.
- ❌ `volatile` for a counter → ✅ `Interlocked.Increment`.
- ❌ A check outside the lock, the change inside → ✅ the check and the change under one lock.
- ❌ `await` inside `lock` (does not compile) or `.Wait()` instead of `await` → ✅ `SemaphoreSlim.WaitAsync`.
- ❌ `Release` outside `finally` → ✅ `try`/`finally`: an exception must not leave the lock taken.
- ❌ `Mutex` or `Semaphore` inside one process → ✅ `lock` or `SemaphoreSlim`: they are dozens of times cheaper.
- ❌ `AutoResetEvent` for counting signals → ✅ `SemaphoreSlim`.

## Related materials

- Next: [advanced level](advanced.en.md) — scenarios for each mechanism
- Basics: [18 · Concurrency](../18-concurrency/overview.en.md), [10 · Async/await](../10-async-await/overview.en.md)
- `SemaphoreSlim`, async locks, `RateLimiter`: [18a · Synchronization primitives](../18a-synchronization-primitives/overview.en.md)
- Thread-safe collections: [06a · .NET collections catalog](../06a-collections-catalog/overview.en.md)
- Language-agnostic: [OS synchronization](../../../operating-systems/modules/04-synchronization/overview.en.md), [deadlocks](../../../operating-systems/modules/05-deadlocks/overview.en.md)

## Sources

- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
- [The lock statement](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/lock)
- [`System.Threading.Lock` class](https://learn.microsoft.com/dotnet/api/system.threading.lock)
- [`Interlocked` class](https://learn.microsoft.com/dotnet/api/system.threading.interlocked)
- [`SemaphoreSlim` class](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
- [EventWaitHandle, AutoResetEvent, CountdownEvent, ManualResetEvent](https://learn.microsoft.com/dotnet/standard/threading/eventwaithandle-autoresetevent-countdownevent-manualresetevent)
- [Lazy initialization](https://learn.microsoft.com/dotnet/framework/performance/lazy-initialization)
