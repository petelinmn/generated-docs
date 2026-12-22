---
title: ".NET async catalog: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, task-combinators, synchronization-context, configureawait, cancellation-token, timers, periodic-timer, time-provider, async-streams]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET async catalog: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [10 · Async/await: advanced](../10-async-await/advanced.en.md) · **Time:** ~3 h

This level covers what production code gets wrong: `ValueTask` rules, `StartNew` with an async lambda, `Task.Yield`, `WhenAll` errors, races and timeouts, the synchronization context and deadlock, `ConfigureAwaitOptions`, telling a timeout from cancellation, timers with `TimeProvider` and tests with fake time, LINQ for async streams. The examples are in [code/Examples](code/Examples/Ex01_TaskTypes.cs).

## `ValueTask`: when and by which rules

A method that mostly answers from a cache allocates a task object on every call with `Task<T>`, and does not with `ValueTask<T>`:

```csharp
private static readonly ConcurrentDictionary<int, string> Cache = new() { [1] = "one" };

// A cache hit completes synchronously: no Task object is allocated.
public static ValueTask<string> GetAsync(int id) =>
    Cache.TryGetValue(id, out var hit) ? new ValueTask<string>(hit) : new ValueTask<string>(LoadAsync(id));

private static async Task<string> LoadAsync(int id)
{
    await Task.Yield();                    // pretend I/O
    return Cache.GetOrAdd(id, i => $"item{i}");
}
```

```csharp
public static Task<string> GetAsTask(int id) =>
    Cache.TryGetValue(id, out var hit) ? Task.FromResult(hit) : LoadAsync(id);
```

On a cache hit `GetAsync` allocates 0 bytes and takes 44 ns, while `GetAsTask` allocates 72 bytes and takes 80 ns (test `ValueTask_hit_does_not_allocate_but_FromResult_does`). On a miss both create a task.

The price is strict rules. A `ValueTask` can wrap a pooled object (`IValueTaskSource`) that is reused for another operation after completion. Therefore:

| Allowed | Not allowed |
|---|---|
| one `await` | a second `await` of the same `ValueTask` — `InvalidOperationException` for a pooled object |
| `.AsTask()` once, if you need to await several times or store it | `.Result` and `.GetAwaiter().GetResult()` before completion — `InvalidOperationException` |
| check `IsCompletedSuccessfully` and take `Result` | await one `ValueTask` from several places at once |

**Rule:** return `Task` by default. `ValueTask` is for hot methods that often complete synchronously (a cache, buffered reading), when a measurement shows that allocations matter. The consumer of a `ValueTask` must `await` it right away.

## `Task.Factory.StartNew` and `LongRunning`

`StartNew` is a low-level version of `Task.Run` with scheduler settings. With an async lambda it returns `Task<Task<T>>`: the outer task completes at the first `await` inside the lambda, and the work continues in the inner one.

```csharp
public static async Task<(bool InnerPendingWhenOuterDone, int Result)> StartNewWithAsyncLambda()
{
    var gate = new TaskCompletionSource();
    Task<Task<int>> outer = Task.Factory.StartNew(async () => { await gate.Task; return 42; });
    Task<int> inner = await outer;   // outer finishes at the lambda's first await
    bool pending = !inner.IsCompleted;
    gate.SetResult();
    return (pending, await inner);   // fix: Task.Run(...) or outer.Unwrap()
}
```

The result is `(True, 42)`: when the outer task has already completed, the inner one is still waiting. The code `await Task.Factory.StartNew(async () => …)` waits only for the work to begin. The fix is `Task.Run` (it unwraps the task itself) or `.Unwrap()`.

`TaskCreationOptions.LongRunning` asks for a dedicated thread instead of a pool thread — for a multi-hour synchronous loop that would otherwise occupy a pool thread forever:

```csharp
// LongRunning asks for a dedicated thread instead of a pool thread.
public static Task<bool> RunsOnPoolThread(TaskCreationOptions options) =>
    Task.Factory.StartNew(() => Thread.CurrentThread.IsThreadPoolThread,
        CancellationToken.None, options, TaskScheduler.Default);
```

With `None` the delegate runs on a pool thread (`True`), with `LongRunning` on a dedicated thread (`False`). For an async delegate `LongRunning` is useless: the dedicated thread is busy only until the first `await`.

## `Task.Yield` and synchronous completion

`await` of an already completed task does not yield: the method keeps running synchronously. `Task.Yield()` always yields:

```csharp
// Awaiting a completed task does not yield; Task.Yield always does.
public static async Task<(bool PlainCompletedSync, bool YieldCompletedSync)> CompletedSynchronously()
{
    Task plain = Plain();
    using var release = new ManualResetEventSlim();
    Task yielded = WithYield(release);
    var result = (plain.IsCompleted, yielded.IsCompleted);
    release.Set();
    await yielded;
    return result;

    static async Task Plain() => await Task.CompletedTask;   // continues synchronously

    static async Task WithYield(ManualResetEventSlim release)
    {
        await Task.Yield();          // the caller gets control back here
        release.Wait();
    }
}
```

The result is `(True, False)`: the method with `await Task.CompletedTask` returned an already completed task, while the method with `Task.Yield` returned control to the caller before finishing. `Task.Yield` is for a method called from a loop that must not wait for its synchronous part. It does not help offload the UI thread: the continuation comes back to the same context.

## Combinators: errors, races, timeouts

### `WhenAll` errors

`await Task.WhenAll(…)` throws **one** exception, and all the others are in `task.Exception.InnerExceptions`:

```csharp
public static async Task<(string Caught, string[] All)> WhenAllErrors()
{
    var a = new TaskCompletionSource();
    var b = new TaskCompletionSource();
    Task all = Task.WhenAll(a.Task, b.Task);
    b.SetException(new InvalidOperationException("b"));   // fails first
    a.SetException(new InvalidOperationException("a"));
    try
    {
        await all;
        return ("none", []);
    }
    catch (InvalidOperationException e)                   // await rethrows only one exception
    {
        return (e.Message, all.Exception!.InnerExceptions.Select(x => x.Message).ToArray());
    }
}
```

The result is `("b", ["b", "a"])`. In .NET 11 exceptions are collected in the order the tasks completed, and `await` throws the exception of the task that failed first. The documentation does not guarantee the order. To log all errors, keep the `WhenAll` task in a variable and read `Exception.InnerExceptions` in the `catch`.

### A race with `WhenAny`

```csharp
// Race two sources, take the first, cancel the other.
public static async Task<string> Race(Func<CancellationToken, Task<string>> a, Func<CancellationToken, Task<string>> b)
{
    using var cts = new CancellationTokenSource();
    Task<string> ta = a(cts.Token), tb = b(cts.Token);
    Task<string> first = await Task.WhenAny(ta, tb);
    cts.Cancel();                        // the loser should stop
    return await first;                  // rethrows if the winner failed
}
```

`WhenAny` never throws: it returns the winning task, and `await first` then throws its error. The losing task must be canceled with a token, otherwise it keeps running and consuming resources. The test `Race_takes_first_and_cancels_loser` checks that the loser's token is canceled.

### `WaitAsync`: bound the waiting

```csharp
// WaitAsync stops waiting, not the work: the task keeps running.
public static async Task<string> WithTimeout(Task<string> work, TimeSpan timeout, TimeProvider time)
{
    try { return await work.WaitAsync(timeout, time); }
    catch (TimeoutException) { return "timeout"; }
}
```

`WaitAsync(timeout)` (.NET 6) returns a task that throws `TimeoutException` if the original did not make it in time. The original operation **keeps running**: `WaitAsync` only stops the waiting. To stop the work itself, pass it a token with a timeout. `WaitAsync` has overloads with a `CancellationToken` and with a `TimeProvider`.

## Synchronization context and `ConfigureAwait`

The `SynchronizationContext` decides where the code after `await` runs. In WPF, WinForms and MAUI the context brings the continuation back to the UI thread. ASP.NET Core and console apps have no context, and continuations go to the thread pool. To check the behavior without a UI, the module has a single-thread context — that is how a UI thread works:

```csharp
// A UI-like context: every continuation posted to it runs on one dedicated thread.
public sealed class SingleThreadContext : SynchronizationContext, IDisposable
{
    private readonly BlockingCollection<(SendOrPostCallback Callback, object? State)> _queue = new();
    private readonly Thread _thread;

    public SingleThreadContext()
    {
        _thread = new Thread(Pump) { IsBackground = true, Name = "single-thread-context" };
        _thread.Start();
    }

    public int ThreadId => _thread.ManagedThreadId;

    public override void Post(SendOrPostCallback d, object? state) => _queue.Add((d, state));

    public Task<T> Run<T>(Func<Task<T>> func)
    {
        var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        Post(async _ =>
        {
            try { tcs.SetResult(await func()); }
            catch (Exception e) { tcs.SetException(e); }
        }, null);
        return tcs.Task;
    }

    public void Dispose() => _queue.CompleteAdding();

    private void Pump()
    {
        SetSynchronizationContext(this);
        foreach (var (callback, state) in _queue.GetConsumingEnumerable()) callback(state);
    }
}
```

```csharp
// Where does the code after await run: on the context thread or on the pool?
public static Task<bool> ContinuesOnContextThread(SingleThreadContext ctx, bool continueOnCapturedContext) =>
    ctx.Run(async () =>
    {
        await Task.Delay(10).ConfigureAwait(continueOnCapturedContext);
        return Environment.CurrentManagedThreadId == ctx.ThreadId;
    });
```

With `ConfigureAwait(true)` (the default) the continuation ran on the context thread, with `ConfigureAwait(false)` on the pool. Library code that does not need the UI thread writes `ConfigureAwait(false)`: the continuation does not wait for a busy UI thread, and the caller does not end up in a deadlock.

### The sync-over-async deadlock

```csharp
// .Result blocks the only context thread; the continuation of GetAsync needs that same thread.
public static async Task<string> SyncOverAsync(SingleThreadContext ctx, bool libraryUsesConfigureAwaitFalse, TimeSpan wait)
{
    Task<int> call = ctx.Run(() => Task.FromResult(GetAsync(libraryUsesConfigureAwaitFalse).Result));
    try { return (await call.WaitAsync(wait)).ToString(); }
    catch (TimeoutException) { return "deadlock"; }
}

private static async Task<int> GetAsync(bool configureAwaitFalse)
{
    await Task.Delay(10).ConfigureAwait(!configureAwaitFalse);
    return 42;
}
```

If `.Result` blocks the only thread of the context and the continuation of `GetAsync` must run on that same thread, both wait for each other forever: the result is `"deadlock"`. With `ConfigureAwait(false)` in the library the continuation goes to the pool, and the call returns `"42"`. The real fix is not to block: `await` along the whole chain ("async all the way"). The mechanism is covered in detail in [module 10](../10-async-await/advanced.en.md#sync-over-async-and-deadlock).

### `ConfigureAwaitOptions` (.NET 8)

```csharp
// .NET 8: ConfigureAwaitOptions.
public static async Task<(bool Faulted, bool ForcedCompletedSync)> AwaitOptions()
{
    Task failing = Task.FromException(new InvalidOperationException("ignored"));
    await failing.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing); // no exception here

    using var release = new ManualResetEventSlim();
    Task forced = Forced(release);
    bool sync = forced.IsCompleted;
    release.Set();
    await forced;
    return (failing.IsFaulted, sync);

    static async Task Forced(ManualResetEventSlim release)
    {
        await Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding); // yields anyway
        release.Wait();
    }
}
```

The result is `(True, False)`: the task's error was ignored without a `try`, and `ForceYielding` yielded even though the task was already complete.

| Flag | What it does |
|---|---|
| `None` | the same as `ConfigureAwait(false)` |
| `ContinueOnCapturedContext` | the same as `ConfigureAwait(true)` |
| `SuppressThrowing` | do not throw the task's exception; only for `Task` without a result |
| `ForceYielding` | yield even if the task is already complete; like `Task.Yield`, but with a choice of context |

## Cancellation: timeout, caller, callbacks

### Telling a timeout from caller cancellation

```csharp
// Caller token + own timeout; tell the two apart afterwards.
public static async Task<string> Fetch(Func<CancellationToken, Task<string>> op, TimeSpan timeout,
    TimeProvider time, CancellationToken callerToken)
{
    using var timeoutCts = new CancellationTokenSource(timeout, time);
    using var linked = CancellationTokenSource.CreateLinkedTokenSource(callerToken, timeoutCts.Token);
    try
    {
        return await op(linked.Token);
    }
    catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested && !callerToken.IsCancellationRequested)
    {
        return "timeout";
    }
}
```

A linked source from `CreateLinkedTokenSource` is canceled when any of the source tokens is canceled. After `OperationCanceledException` the `when` filter looks at which source fired: our own timeout becomes the answer `"timeout"`, and caller cancellation propagates (`TaskCanceledException`). The `CancellationTokenSource(TimeSpan, TimeProvider)` constructor lets a test check the timeout without waiting.

### `Register`

```csharp
// Register runs the callback on Cancel (or immediately, if already canceled).
public static List<string> RegisterOrder()
{
    var log = new List<string>();
    using var cts = new CancellationTokenSource();
    using CancellationTokenRegistration r1 = cts.Token.Register(() => log.Add("first"));
    using CancellationTokenRegistration r2 = cts.Token.Register(() => log.Add("second"));
    cts.Cancel();                                       // callbacks run in reverse order
    cts.Token.Register(() => log.Add("late"));          // already canceled: runs now
    return log;
}
```

The result is `[second, first, late]`: callbacks run in reverse registration order, synchronously on the thread that called `Cancel()`. A registration on an already canceled token runs immediately. Registrations must be released (`using`), otherwise the callback and everything it captured live as long as the token source.

### Exception types

```csharp
public static async Task<string[]> ExceptionTypes()
{
    var canceled = new CancellationToken(canceled: true);
    var names = new List<string>();
    try { await Task.Delay(1000, canceled); } catch (Exception e) { names.Add(e.GetType().Name); }
    try { canceled.ThrowIfCancellationRequested(); } catch (Exception e) { names.Add(e.GetType().Name); }
    Task notStarted = Task.Run(() => { }, canceled);   // the delegate never runs
    try { await notStarted; } catch (Exception e) { names.Add(e.GetType().Name); }
    names.Add(notStarted.Status.ToString());
    return names.ToArray();
}
```

The result is `[TaskCanceledException, OperationCanceledException, TaskCanceledException, Canceled]`. `TaskCanceledException` derives from `OperationCanceledException`, so catch the base type. `Task.Run` with an already canceled token does not start the delegate at all, and the task gets the `Canceled` status right away.

## Timers and `TimeProvider`

### `ITimer` instead of `System.Threading.Timer`

`TimeProvider.CreateTimer` (.NET 8) returns an `ITimer` — a timer with the same behavior as `System.Threading.Timer`, but replaceable in tests:

```csharp
// TimeProvider.CreateTimer: the testable version of System.Threading.Timer.
public sealed class Heartbeat : IDisposable
{
    private readonly ITimer _timer;
    private int _beats;

    public Heartbeat(TimeProvider time, TimeSpan period) =>
        _timer = time.CreateTimer(_ => Interlocked.Increment(ref _beats), null, period, period);

    public int Beats => Volatile.Read(ref _beats);

    public void Pause() => _timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);

    public void Dispose() => _timer.Dispose();
}
```

The test moves fake time and checks the number of ticks without real waiting:

```csharp
[Fact]
public void Itimer_ticks_and_pauses()
{
    var time = new FakeTimeProvider();
    using var hb = new Timers.Heartbeat(time, TimeSpan.FromSeconds(1));
    time.Advance(TimeSpan.FromSeconds(3));
    Assert.Equal(3, hb.Beats);
    hb.Pause();
    time.Advance(TimeSpan.FromSeconds(3));
    Assert.Equal(3, hb.Beats);
}
```

`FakeTimeProvider` from the `Microsoft.Extensions.TimeProvider.Testing` package runs timer callbacks synchronously inside `Advance`. For async code continuations may need several steps — the module's tests have a helper `Fake.Drive` that moves time in small steps until the task completes.

### `Task.Delay` and `CancellationTokenSource` with `TimeProvider`

```csharp
// Task.Delay and CancellationTokenSource accept a TimeProvider since .NET 8.
public static async Task<DateTimeOffset> RemindAt(TimeProvider time, TimeSpan after)
{
    await Task.Delay(after, time);
    return time.GetUtcNow();
}
```

With a `FakeTimeProvider` set to January 1, 2026, `RemindAt(time, 1 hour)` completes exactly after `Advance(1 hour)` and returns `01:00`. Since .NET 8, `Task.Delay`, `WaitAsync`, `CancellationTokenSource` and `PeriodicTimer` accept a time provider.

### `System.Timers.Timer`

```csharp
// System.Timers.Timer: an event-based wrapper; AutoReset=false fires once.
public static async Task<int> SystemTimersOnce()
{
    int fired = 0;
    var done = new TaskCompletionSource();
    using var timer = new System.Timers.Timer(TimeSpan.FromMilliseconds(20)) { AutoReset = false };
    timer.Elapsed += (_, _) => { Interlocked.Increment(ref fired); done.TrySetResult(); };
    timer.Start();
    await done.Task.WaitAsync(TimeSpan.FromSeconds(5));
    await Task.Delay(100);                 // would a second tick come? With AutoReset=false, no
    return fired;
}
```

With `AutoReset = false` the event fires once (`1`). Particulars: the `Elapsed` handler runs on the thread pool and can overlap the previous call; an exception in the handler is **swallowed** — verified in the [expert level](expert.en.md#systemtimerstimer-swallows-exceptions); `SynchronizingObject` moves the call to the UI thread. In new code use `PeriodicTimer`.

### How to choose a timer

| Property | `PeriodicTimer` | `System.Threading.Timer` / `ITimer` | `System.Timers.Timer` |
|---|---|---|---|
| model | `await` in a loop | callback | event |
| overlapping bodies | no: the next tick is awaited after the body | yes, if the callback is longer than the period | yes |
| missed ticks | do not accumulate: at most one is pending | a callback for every tick | an event for every tick |
| exception in the body | in your `async` method | unhandled: terminates the process | swallowed |
| stopping | `Dispose()` or token cancellation | `Change(Infinite, Infinite)`, `Dispose()` | `Stop()`, `Dispose()` |
| `TimeProvider` | yes | `TimeProvider.CreateTimer` | no |

## Async streams in depth

### LINQ

Since .NET 10 LINQ operators for `IAsyncEnumerable<T>` are part of the platform (`System.Linq.AsyncEnumerable`), and the separate `System.Linq.Async` package is no longer needed:

```csharp
// .NET 10: LINQ over IAsyncEnumerable is part of the framework.
public static ValueTask<List<int>> EvenSquares(int count) =>
    Pages(count).Where(p => p % 2 == 0).Select(p => p * p).ToListAsync();
```

`EvenSquares(6)` returns `[4, 16, 36]`. There are `Where`, `Select`, `Take`, `ToListAsync`, `FirstAsync`, `CountAsync` and the other operators, including async versions with `ValueTask` delegates.

### Cancelling a stream

```csharp
// WithCancellation passes a token to a stream obtained elsewhere.
public static async Task<int> CountUntilCanceled(IAsyncEnumerable<int> source, CancellationTokenSource cts, int cancelAfter)
{
    int n = 0;
    try
    {
        await foreach (int _ in source.WithCancellation(cts.Token))
            if (++n == cancelAfter) cts.Cancel();
    }
    catch (OperationCanceledException) { }
    return n;
}
```

A parameter with the `[EnumeratorCancellation]` attribute receives the token passed through `WithCancellation` — even if the stream was created without a token. `CountUntilCanceled` cancels the enumeration after three elements and returns `3`. `ConfigureAwait(false)` exists for streams too: `await foreach (var x in source.ConfigureAwait(false))`.

`ToBlockingEnumerable()` turns an async stream into a regular `IEnumerable<T>`, blocking the thread on every element. It is the same blocking as `.Result` — only for crossing into synchronous code that cannot be rewritten.

## Bounding parallelism by hand

`Parallel.ForEachAsync` does not always fit: sometimes you need the result of every operation or a shared limit for different places in the code. Then `SemaphoreSlim` helps:

```csharp
// The same limit by hand: start everything, let a semaphore admit `degree` at a time.
public static async Task<int> PeakWithSemaphore(int items, int degree)
{
    using var gate = new SemaphoreSlim(degree);
    int current = 0, peak = 0;
    await Task.WhenAll(Enumerable.Range(0, items).Select(async _ =>
    {
        await gate.WaitAsync();
        try
        {
            InterlockedMax(ref peak, Interlocked.Increment(ref current));
            await Task.Delay(5);
            Interlocked.Decrement(ref current);
        }
        finally { gate.Release(); }
    }));
    return peak;
}
```

The peak parallelism is at most 4, as with `ForEachAsync`. The difference: here all tasks are created at once and wait on the semaphore, while `ForEachAsync` creates at most `degree` worker tasks and hands items to them. For a million items this matters: a million waiting tasks is memory. More on `SemaphoreSlim` in [module 18a](../18a-synchronization-primitives/basics.en.md).

## Best practices

- `async` along the whole chain: no `.Result`, `.Wait()`, `GetAwaiter().GetResult()` in code that can be asynchronous.
- A `CancellationToken` as the last parameter of every long method, passed down.
- `ConfigureAwait(false)` in libraries; ASP.NET Core applications do not need it.
- `Task` by default, `ValueTask` by measurement; a `ValueTask` is awaited right away and once.
- `PeriodicTimer` for periodic work; the timer lives in a field, not in a local variable.
- `TimeProvider` instead of `DateTime.UtcNow` and a bare `Task.Delay` — time can be replaced in a test.
- Bounded parallelism for external calls: `Parallel.ForEachAsync` or `SemaphoreSlim`.
- No fire-and-forget tasks: store them, await them or log their error explicitly.

## Common mistakes

| Mistake | Consequence | Fix |
|---|---|---|
| `Task.Factory.StartNew(async () => …)` | we wait only for the work to begin | `Task.Run(async () => …)` or `.Unwrap()` |
| two `await`s of one `ValueTask` | `InvalidOperationException` or someone else's result | one `await` or `.AsTask()` |
| `WhenAny` without canceling the losers | extra work keeps running | a shared `CancellationTokenSource`, `Cancel()` after the win |
| `WaitAsync(timeout)` instead of cancellation | the operation keeps running | a token with a timeout for the operation itself |
| `catch (TaskCanceledException)` | `OperationCanceledException` is missed | `catch (OperationCanceledException)` |
| `new Timer(async _ => …)` | `async void`: an exception terminates the process, calls overlap | `PeriodicTimer` in an async loop |
| `await foreach` over a stream without a token | the enumeration cannot be stopped | `[EnumeratorCancellation]` and `WithCancellation` |
| `Task.WhenAll` over a million items | a million tasks in memory, an overloaded service | `Parallel.ForEachAsync` with a limit |

## Comparison with other tracks

| Question | C# / .NET | JavaScript | Python asyncio | Rust (Tokio) | Go |
|---|---|---|---|---|---|
| Unit of asynchrony | `Task` (hot) | `Promise` (hot) | coroutine (cold) + `Task` | `Future` (cold, lazy) | goroutine |
| Where the continuation runs | thread pool or context | one thread, the event loop | one thread, the event loop | runtime worker threads | the Go scheduler |
| Wait for all | `Task.WhenAll` | `Promise.all` | `asyncio.gather`, `TaskGroup` | `join!`, `JoinSet` | `sync.WaitGroup`, `errgroup` |
| Cancellation | `CancellationToken` | `AbortController` | `task.cancel()` | `drop` the future, `CancellationToken` | `context.Context` |
| Periodic timer | `PeriodicTimer` | `setInterval` | a loop with `asyncio.sleep` | `tokio::time::interval` | `time.Ticker` |

More: [JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md), [Python](../../../python/modules/14-asyncio/overview.en.md), [Rust](../../../rust/modules/13-async-and-tokio/overview.en.md), [Go](../../../golang/modules/09-goroutines-and-channels/overview.en.md).

## Related materials

- Back: [basics](basics.en.md)
- Next: [expert level](expert.en.md)
- Nearby: [10 · Async/await](../10-async-await/advanced.en.md), [18b · Synchronization catalog](../18b-synchronization-catalog/advanced.en.md), [16 · Unit testing](../16-testing-unit/overview.en.md)

## Sources

- [Understanding the whys, whats, and whens of ValueTask](https://devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/)
- [ConfigureAwait FAQ](https://devblogs.microsoft.com/dotnet/configureawait-faq/)
- [ConfigureAwaitOptions enum](https://learn.microsoft.com/dotnet/api/system.threading.tasks.configureawaitoptions)
- [Cancellation in managed threads](https://learn.microsoft.com/dotnet/standard/threading/cancellation-in-managed-threads)
- [FakeTimeProvider class](https://learn.microsoft.com/dotnet/api/microsoft.extensions.time.testing.faketimeprovider)
- [System.Timers.Timer class](https://learn.microsoft.com/dotnet/api/system.timers.timer)
- [System.Linq.AsyncEnumerable class](https://learn.microsoft.com/dotnet/api/system.linq.asyncenumerable)
