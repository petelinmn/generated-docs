---
title: ".NET async catalog: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, task-combinators, synchronization-context, cancellation-token, timers, periodic-timer, time-provider, async-streams, iasyncenumerable, async-disposable]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET async catalog: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [10 · Async/await](../10-async-await/basics.en.md) — `Task`, `await`, exceptions, cancellation · **Time:** ~2 h

[Module 10](../10-async-await/overview.en.md) explains how `async`/`await` works. This module collects **all** the .NET 11 async tools: task types, ways to start work, combinators, contexts, cancellation, five timers and `TimeProvider`, async streams, async disposal and bounded parallelism. For each one: what it is, when to use it and a minimal example. Subtleties and scenarios are in the [advanced level](advanced.en.md), internals and measurements in the [expert level](expert.en.md). Coordination primitives (`TaskCompletionSource`, `Channel<T>`, `SemaphoreSlim`) are covered in the [synchronization catalog](../18b-synchronization-catalog/basics.en.md). The examples live in [code/Examples](code/Examples/Ex01_TaskTypes.cs) and are checked by tests (`dotnet test` in `code/`).

## Tools map

| Task | Tools |
|---|---|
| Represent an async operation | `Task`, `Task<T>`, `ValueTask`, `ValueTask<T>` |
| A ready-made task with no work | `Task.CompletedTask`, `Task.FromResult`, `Task.FromException`, `Task.FromCanceled` |
| Run computation in the background | `Task.Run`, `Task.Factory.StartNew` with `LongRunning` |
| Wait for several tasks | `Task.WhenAll`, `Task.WhenAny`, `Task.WhenEach`, `WaitAsync` |
| Control the continuation | `ConfigureAwait(false)`, `ConfigureAwaitOptions`, `Task.Yield`, `SynchronizationContext`, `TaskScheduler` |
| Cancel | `CancellationToken`, `CancellationTokenSource`, `CreateLinkedTokenSource`, `Register` |
| Wait for time | `Task.Delay`, `PeriodicTimer`, `System.Threading.Timer`, `System.Timers.Timer`, `TimeProvider` and `ITimer` |
| A stream of data | `IAsyncEnumerable<T>`, `await foreach`, `System.Linq.AsyncEnumerable` |
| Release a resource asynchronously | `IAsyncDisposable`, `await using` |
| Bound parallelism | `Parallel.ForEachAsync`, `SemaphoreSlim` |

## Task types

`Task` is an async operation without a result, `Task<T>` one with a result. They are classes: every task is a heap object. `ValueTask` and `ValueTask<T>` are structs that either hold a ready result or wrap a `Task`. They are for methods that often complete synchronously, for example on a cache hit (details in the [advanced level](advanced.en.md#valuetask-when-and-by-which-rules)).

For cases where the result is already known there are ready-made tasks:

```csharp
public static TaskStatus[] ReadyMade() => [
    Task.CompletedTask.Status,
    Task.FromResult(42).Status,
    Task.FromException(new InvalidOperationException()).Status,
    Task.FromCanceled(new CancellationToken(canceled: true)).Status];
```

The result is `[RanToCompletion, RanToCompletion, Faulted, Canceled]`.

| Status | Meaning |
|---|---|
| `Created` | the task was created by a constructor and not started ("cold") |
| `WaitingForActivation` | the task of an async method or a promise: waits for an event, nobody "starts" it |
| `WaitingToRun`, `Running` | the delegate is queued in the scheduler or running |
| `WaitingForChildrenToComplete` | the delegate finished and waits for attached child tasks |
| `RanToCompletion` | success |
| `Faulted` | an exception, stored in `task.Exception` |
| `Canceled` | canceled |

```csharp
public static async Task<TaskStatus[]> Lifecycle()
{
    var gate = new TaskCompletionSource();
    Task running = Task.Run(async () => await gate.Task);
    TaskStatus before = running.Status;    // WaitingForActivation or Running
    gate.SetResult();
    await running;
    Task cold = new(() => { });            // a cold task: nobody started it
    return [before, running.Status, cold.Status];
}
```

The result is `[WaitingForActivation, RanToCompletion, Created]`. Tasks returned by async methods and `Task.Run` are already "hot": the work is under way. The `new Task(...)` constructor creates a cold task that must be started with `Start()`. Application code almost never needs it.

## Starting work

An async method starts running synchronously on the calling thread and returns a task at the first `await` of an incomplete operation. I/O (network, files, database) needs no separate thread: while the operation is in progress, no thread is busy.

`Task.Run` sends computation to the thread pool. Use it for CPU-bound work so as not to block the UI or the request thread:

```csharp
// CPU-bound work off the caller's thread; Task.Run unwraps async lambdas.
public static Task<long> SumAsync(int n) => Task.Run(() =>
{
    long sum = 0;
    for (int i = 1; i <= n; i++) sum += i;
    return sum;
});
```

`SumAsync(100)` returns `5050`. Do not wrap asynchronous I/O in `Task.Run` (`Task.Run(() => httpClient.GetAsync(url))`): a pool thread will only start the operation. Better not to occupy a thread at all: the method is already asynchronous.

## Waiting for several tasks

`Task.WhenAll` waits for all tasks and returns the results in the order the tasks were passed:

```csharp
public static async Task<int[]> LoadAll(IEnumerable<int> ids) =>
    await Task.WhenAll(ids.Select(async id => { await Task.Yield(); return id * 10; }));
```

`LoadAll([1, 2, 3])` returns `[10, 20, 30]`. All three operations run at the same time, and the total time is that of the slowest.

`Task.WhenEach` (.NET 9) hands out tasks as they complete — handy for showing results without waiting for the slowest one:

```csharp
// .NET 9: handle tasks in completion order, not in start order.
public static async Task<List<string>> InCompletionOrder(params Task<string>[] tasks)
{
    var order = new List<string>();
    await foreach (Task<string> t in Task.WhenEach(tasks))
        order.Add(await t);
    return order;
}
```

If the second task completed before the first, the list starts with the second. `Task.WhenAny` returns the first task to complete; races and timeouts are built on it ([advanced level](advanced.en.md#combinators-errors-races-timeouts)).

| Combinator | Returns | When |
|---|---|---|
| `WhenAll` | a task that completes after all of them | independent operations: load everything in parallel |
| `WhenAny` | the first task to complete | replica race, timeout, "whoever is faster" |
| `WhenEach` | `IAsyncEnumerable<Task<T>>` in completion order | handle results as they become ready |
| `task.WaitAsync(timeout)` | a task that throws `TimeoutException` | bound the waiting for someone else's task |

## Cancellation

Cancellation in .NET is cooperative: the caller asks to stop through a `CancellationToken`, and the operation itself checks the token and stops. The token comes from a `CancellationTokenSource`:

```csharp
public static int CountUntilCanceled(CancellationToken token, int max)
{
    int i = 0;
    for (; i < max; i++)
    {
        if (token.IsCancellationRequested) break;   // polling: no exception
    }
    return i;
}
```

With a canceled token the loop exits at once, and `CountUntilCanceled(canceled, 100)` returns `0`. Polling `IsCancellationRequested` suits cases where you need to stop without an exception. Usually, though, you call `token.ThrowIfCancellationRequested()` or pass the token on — to `Task.Delay`, `HttpClient`, `DbCommand` — and they throw `OperationCanceledException`.

Rules:

- accept a `CancellationToken` as the last parameter of every async method that can run for long;
- pass it to every call below;
- a `CancellationTokenSource` is `IDisposable`, create it in `using`;
- a timeout is the constructor `new CancellationTokenSource(TimeSpan)` or `CancelAfter`.

## Timers

.NET has five timers. New code needs two: `Task.Delay` for a single pause and `PeriodicTimer` for recurring work.

| Timer | How it works | When to use |
|---|---|---|
| `Task.Delay` | a task that completes after the given time | a single pause in async code: retries, waiting |
| `PeriodicTimer` (.NET 6) | `await timer.WaitForNextTickAsync()` in a loop | periodic work in async code; the body never overlaps itself |
| `System.Threading.Timer` | a callback on the thread pool on a schedule | a low-level timer without async; callbacks can overlap |
| `System.Timers.Timer` | an `Elapsed` event, `AutoReset`, `SynchronizingObject` | legacy code, components; swallows handler exceptions |
| UI timers (`DispatcherTimer`, `System.Windows.Forms.Timer`) | an event on the UI thread | updating the interface in WPF and WinForms |

`PeriodicTimer` waits for the next tick in a loop, and the body runs between the waits:

```csharp
// One tick at a time: a slow body never runs concurrently with itself.
public static async Task<int> PollUntil(Func<bool> done, TimeSpan period, TimeProvider time, CancellationToken ct = default)
{
    using var timer = new PeriodicTimer(period, time);
    int ticks = 0;
    while (await timer.WaitForNextTickAsync(ct))
    {
        ticks++;
        if (done()) break;
    }
    return ticks;
}
```

The `TimeProvider` parameter (.NET 8) is an abstraction of time. Production code passes `TimeProvider.System`, and tests pass a `FakeTimeProvider`, whose time moves by hand. The module's test runs three ticks in a fraction of a second, without real waiting ([advanced level](advanced.en.md#timers-and-timeprovider)).

## Async streams

`IAsyncEnumerable<T>` is a sequence whose elements arrive asynchronously: API pages, database rows, queue messages. It is produced by a method with `yield return` and `await`, and consumed with `await foreach`:

```csharp
// Pages are fetched lazily: nothing runs until someone enumerates.
public static async IAsyncEnumerable<int> Pages(int count, Action<int>? onFetch = null,
    [EnumeratorCancellation] CancellationToken ct = default)
{
    for (int page = 1; page <= count; page++)
    {
        ct.ThrowIfCancellationRequested();
        await Task.Yield();                // pretend I/O
        onFetch?.Invoke(page);
        yield return page;
    }
}
```

```csharp
public static async Task<int> SumFirst(int take)
{
    int sum = 0, n = 0;
    await foreach (int page in Pages(100))
    {
        sum += page;
        if (++n == take) break;            // break disposes the enumerator: no more fetches
    }
    return sum;
}
```

`SumFirst(3)` returns `6`: after the third page `break` stops the enumeration, and the fourth page is not loaded. The stream is lazy: until someone starts enumerating, the method does not run at all.

## Async disposal

If releasing a resource requires I/O (flush a buffer, close a connection), the type implements `IAsyncDisposable`, and the caller writes `await using`:

```csharp
public sealed class Connection(string name, List<string> log) : IAsyncDisposable, IDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Yield();                    // flush buffers, send "goodbye"
        log.Add($"{name}: async dispose");
    }

    public void Dispose() => log.Add($"{name}: sync dispose");
}
```

```csharp
public static async Task<List<string>> Order()
{
    var log = new List<string>();
    await using (var a = new Connection("a", log))
    await using (var b = new Connection("b", log))
    {
        log.Add("work");
    }                                      // disposed in reverse order: b, then a
    using (var c = new Connection("c", log)) { }   // plain using calls Dispose()
    return log;
}
```

The result is `[work, b: async dispose, a: async dispose, c: sync dispose]`: resources are released in reverse order, and a plain `using` calls the synchronous `Dispose`. If a type implements both interfaces, async code needs `await using`.

## Bounding parallelism

Starting a thousand requests with `WhenAll` at once means overloading the server or running out of connections. `Parallel.ForEachAsync` (.NET 6) processes a collection asynchronously, but no more than the given number of items at a time:

```csharp
public static async Task<int> PeakWithForEachAsync(int items, int degree)
{
    int current = 0, peak = 0;
    await Parallel.ForEachAsync(Enumerable.Range(0, items),
        new ParallelOptions { MaxDegreeOfParallelism = degree },
        async (_, ct) =>
        {
            int now = Interlocked.Increment(ref current);
            InterlockedMax(ref peak, now);
            await Task.Delay(5, ct);
            Interlocked.Decrement(ref current);
        });
    return peak;
}
```

For 40 items and `MaxDegreeOfParallelism = 4`, at most 4 run at the same time. Without the parameter the degree of parallelism equals the number of processor cores.

## Which tool to choose

| Need | Use | Avoid |
|---|---|---|
| computation that does not block the UI or the request | `Task.Run` | `Task.Factory.StartNew` without a reason |
| asynchronous I/O | the library's async method (`GetAsync`, `ReadAsync`) | `Task.Run` over a synchronous call |
| several independent operations | `Task.WhenAll` | `await` one after another |
| results as they become ready | `Task.WhenEach` | a loop with `WhenAny` and removal from a list |
| a pause | `await Task.Delay(t, ct)` | `Thread.Sleep` in async code |
| periodic work | `PeriodicTimer` | `System.Threading.Timer` with an async lambda |
| bound the time | `CancellationTokenSource(timeout)` or `WaitAsync` | `Task.WhenAny` with `Task.Delay` by hand |
| a stream of data from an API or a database | `IAsyncEnumerable<T>` | `Task<List<T>>` for large volumes |
| N operations, at most K at a time | `Parallel.ForEachAsync` | `WhenAll` over the whole collection |
| testable time | `TimeProvider` | `DateTime.UtcNow` and `Task.Delay` without a provider |

## Beginner mistakes

- **`.Result` and `.Wait()` in async code.** They block the thread, and in a UI context or legacy ASP.NET they cause a deadlock. Only `await`.
- **`async void`.** An exception from such a method cannot be caught outside, and it terminates the process. `async void` is acceptable only for event handlers.
- **Sequential `await`s for independent operations.** Three 100 ms requests take 300 ms instead of 100. Start them all, then `WhenAll`.
- **No `CancellationToken`.** The operation cannot be stopped when the user leaves or the request is canceled.
- **`Thread.Sleep` instead of `Task.Delay`.** It blocks a pool thread for the whole pause.
- **A timer with no reference.** The garbage collector destroys a `new Timer(...)` held in a local variable, and the timer stops ([gotcha](expert.en.md#a-timer-with-no-reference-stops)).

## Related materials

- Prerequisites: [10 · Async/await](../10-async-await/basics.en.md)
- Next: [advanced level](advanced.en.md)
- Nearby: [18b · Synchronization catalog](../18b-synchronization-catalog/basics.en.md) — `TaskCompletionSource`, `Channel<T>`, `AsyncLocal<T>`, [18a · Synchronization primitives](../18a-synchronization-primitives/basics.en.md) — `SemaphoreSlim`, [09a · Date and time](../09a-date-and-time/basics.en.md) — `TimeProvider`
- Counterparts: [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md), [JavaScript: promises and async/await](../../../javascript/modules/12-promises-and-async-await/overview.en.md), [Rust: async and Tokio](../../../rust/modules/13-async-and-tokio/overview.en.md), [Go: goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)

## Sources

- [Task-based asynchronous pattern (TAP)](https://learn.microsoft.com/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap)
- [Task.WhenEach method](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task.wheneach)
- [Timers in .NET](https://learn.microsoft.com/dotnet/standard/threading/timers)
- [PeriodicTimer class](https://learn.microsoft.com/dotnet/api/system.threading.periodictimer)
- [TimeProvider class](https://learn.microsoft.com/dotnet/api/system.timeprovider)
- [Generate and consume async streams](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/generate-consume-asynchronous-stream)
- [Implement a DisposeAsync method](https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-disposeasync)
- [Parallel.ForEachAsync method](https://learn.microsoft.com/dotnet/api/system.threading.tasks.parallel.foreachasync)
