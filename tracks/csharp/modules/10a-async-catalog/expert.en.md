---
title: ".NET async catalog: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 10a-async-catalog
part: 2
tags: [async-await, task, valuetask, ivaluetasksource, async-state-machine, async-method-builder, synchronization-context, timers, periodic-timer, time-provider, async-streams]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-20
---

# .NET async catalog: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced level](advanced.en.md), [10 · Async/await: expert](../10-async-await/expert.en.md) · **Time:** ~4 h

How the state machine and its builder, cached tasks, the awaiter pattern, `IValueTaskSource` and the pooling builder, and timers work; what each operation costs; a reference of APIs, flags and exceptions; gotchas with verified output; code review; interview questions. The numbers were measured on .NET 11.0.1, x64, Windows 11, Release build.

## Under the hood

### The state machine

The compiler turns an async method into a nested type that implements `IAsyncStateMachine`, plus a stub method that creates it and calls `MoveNext()`. The general transformation is in [module 10](../10-async-await/expert.en.md#how-the-compiler-turns-an-async-method-into-code). Here is what reflection shows:

```csharp
public static async Task<int> TwoAwaits()
{
    await Task.Yield();
    await Task.Yield();
    return 1;
}

// The compiler emits a nested type implementing IAsyncStateMachine.
public static (bool IsValueType, string[] Fields) StateMachineOf(string method)
{
    Type sm = typeof(AsyncInternals).GetMethod(method)!.GetCustomAttribute<AsyncStateMachineAttribute>()!.StateMachineType;
    string[] fields = sm.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
        .Select(f => f.Name).Order(StringComparer.Ordinal).ToArray();
    return (sm.IsValueType, fields);
}
```

For `TwoAwaits` the result is the fields `<>1__state`, `<>t__builder`, `<>u__1`:

| Field | Purpose |
|---|---|
| `<>1__state` | where the method stopped: `-1` — running, `0`, `1`, … — the number of the `await` point, `-2` — completed |
| `<>t__builder` | the builder (`AsyncTaskMethodBuilder<int>`): creates the task and completes it |
| `<>u__1` | the awaiter of the incomplete operation; one slot per awaiter type in the method |
| `<>s__N`, `<x>5__N` | locals and temporaries that live across an `await` (this method has none) |

In a Release build the state machine is a **struct**, in Debug a **class** (for Edit and Continue): the test `State_machine_shape` checks both variants via `#if DEBUG`. That is why allocation measurements must be done only in Release.

### Builder and box

While the method runs synchronously, the state machine struct lives on the stack. At the first `await` of an incomplete operation the builder boxes it into an `AsyncStateMachineBox<TStateMachine>` object, which is also the `Task<T>` returned to the caller. This is one allocation for the whole call, however many `await`s follow: 96 bytes for `TwoAwaits`.

| How the async method completed | What is allocated (Release) |
|---|---|
| synchronously, `Task` without a result | nothing: `Task.CompletedTask` |
| synchronously, `Task<T>` with a cacheable result | nothing: a cached task |
| synchronously, `Task<int>` with the value 500 | a `Task<int>`, 72 bytes |
| asynchronously | the state machine box, 96 bytes for `TwoAwaits` |
| synchronously, `ValueTask<T>` | nothing: the result is inside the struct |

### Cached tasks

```csharp
// An async method that finishes synchronously returns a cached task for some values.
public static async Task<int> Sync(int value) { await Task.CompletedTask; return value; }

public static bool SameTaskTwice(int value) => ReferenceEquals(Sync(value), Sync(value));
```

| Result | The same task for two calls |
|---|---|
| `int` from `-1` to `8` | yes |
| `int` `-2`, `9`, `500` | no |
| `bool` (`true`, `false`) | yes |
| `null` for a reference type | yes |
| `Task` without a result | yes (`Task.CompletedTask`) |

The cache lives inside `AsyncTaskMethodBuilder<T>`. `Task.FromResult` uses it only for some types, so do not build logic on reference stability.

```csharp
public static long BytesPerCall(Func<Task> call, int iterations = 1000)
{
    call().GetAwaiter().GetResult();       // warm up
    long before = GC.GetAllocatedBytesForCurrentThread();
    for (int i = 0; i < iterations; i++) call().GetAwaiter().GetResult();
    return (GC.GetAllocatedBytesForCurrentThread() - before) / iterations;
}
```

### The awaiter pattern

`await x` is compiled not through an interface but by pattern: `x` needs a `GetAwaiter()` method (an extension method works), and the awaiter needs `IsCompleted`, `GetResult()` and `OnCompleted(Action)` from `INotifyCompletion`. If the awaiter implements `ICriticalNotifyCompletion`, the builder calls `UnsafeOnCompleted` without capturing the `ExecutionContext` a second time. So anything can be awaited:

```csharp
// Anything with GetAwaiter() can be awaited — even a TimeSpan.
public static class TimeSpanAwaiterExtensions
{
    public static TaskAwaiter GetAwaiter(this TimeSpan delay) => Task.Delay(delay).GetAwaiter();
}
```

```csharp
public static async Task<bool> AwaitTimeSpan()
{
    await TimeSpan.FromMilliseconds(1);
    return true;
}
```

`await TimeSpan.FromMilliseconds(1)` compiles and waits — on Windows about 10–15 ms because of the timer resolution. The logic of the generated code is: `IsCompleted` → if `true`, call `GetResult()` right away (the synchronous path); otherwise store the awaiter in a field, record the state number, call `AwaitUnsafeOnCompleted` and return.

### `IValueTaskSource`

A `ValueTask` can wrap not only a `Task` but any object implementing `IValueTaskSource`. Such an object is reused: one operation completes, and the same object serves the next one. That is how `Socket.ReceiveAsync`, `PipeReader.ReadAsync` and `Channel<T>.Reader.ReadAsync` work. The `ManualResetValueTaskSourceCore<T>` struct makes implementing it easier:

```csharp
// One reusable source: every WaitAsync returns a ValueTask over the same object, so a wait allocates nothing.
public sealed class ReusableSignal : IValueTaskSource
{
    private ManualResetValueTaskSourceCore<bool> _core = new() { RunContinuationsAsynchronously = true };

    public ValueTask WaitAsync() => new(this, _core.Version);

    public void Set() => _core.SetResult(true);

    void IValueTaskSource.GetResult(short token)
    {
        _core.GetResult(token);
        _core.Reset();                         // ready for the next WaitAsync
    }

    ValueTaskSourceStatus IValueTaskSource.GetStatus(short token) => _core.GetStatus(token);

    void IValueTaskSource.OnCompleted(Action<object?> continuation, object? state, short token,
        ValueTaskSourceOnCompletedFlags flags) => _core.OnCompleted(continuation, state, token, flags);
}
```

`Version` is the number of the current operation. The `ValueTask` stores it as its `token`, and if code accesses the source with an old number (a second `await`), the core throws `InvalidOperationException`. That is exactly why a `ValueTask` must not be awaited twice. Measurement: awaiting and setting a `ReusableSignal` takes 74 ns and 0 bytes, the same pair with `TaskCompletionSource` 75 ns and 88 bytes.

### The pooling builder

The `[AsyncMethodBuilder]` attribute replaces the method's builder. `PoolingAsyncValueTaskMethodBuilder<T>` (.NET 6) takes the state machine box from a pool instead of a new object:

```csharp
// The state machine box is taken from a pool instead of being allocated per call.
[AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
public static async ValueTask<int> PooledAsync(int x)
{
    await Task.Yield();
    return x + 1;
}

public static async ValueTask<int> RegularAsync(int x)
{
    await Task.Yield();
    return x + 1;
}
```

In a measurement with a lambda wrapper a regular `async ValueTask<int>` with `Task.Yield` allocated 205 bytes per call, the pooled one 101: the state machine box is not allocated. But the time grew from 1.7 to 2.7 µs: the pool has its own cost. The pooling builder pays off only if a measurement shows pressure on the garbage collector, and only for a `ValueTask` that is awaited exactly once.

### `ExecutionContext`

At every `await` the builder captures the `ExecutionContext` — the container for `AsyncLocal<T>`, culture and security context — and restores it in the continuation. If the `AsyncLocal` values did not change, capturing costs one reference check. How `AsyncLocal` values flow into called methods and why they do not flow back is covered in the [synchronization catalog](../18b-synchronization-catalog/advanced.en.md#logical-flow-data-asynclocalt). `ExecutionContext.SuppressFlow()` turns off the flow, for example for background timers that do not need request data.

### Timers inside

`Task.Delay`, `System.Threading.Timer`, `PeriodicTimer`, `System.Timers.Timer` and `CancellationTokenSource` with a timeout are built on one runtime timer queue (`TimerQueue`), served by a single native timer. Precision is limited by the system timer resolution: 15.6 ms on Windows by default. Measurement: `Task.Delay(1)`, `Delay(5)` and `Delay(15)` lasted 15.6–16.7 ms each, `Delay(16)` 30 ms, `Delay(50)` 62 ms.

> ⚠️ Verify: in .NET Core there are several timer queues (one per processor) to reduce lock contention; the description is based on the runtime source code and may change between versions.

The queue holds an internal timer object, not the `Timer` itself. When no references to the `Timer` remain, the garbage collector collects it, the finalizer stops the internal timer, and the ticks stop ([gotcha](#a-timer-with-no-reference-stops)).

### Cost

Measurements: from 40 to 1 million iterations after warm-up; memory — `GC.GetTotalAllocatedBytes(precise: true)` per iteration.

| Operation | Time | Allocated |
|---|---|---|
| `await` of an async method completed synchronously (`Task`) | 36 ns | 0 |
| the same, `Task<int>` with the value 500 | 46 ns | 72 B |
| an async method with two `Task.Yield` | 1.9 µs | 96 B |
| cache hit: `ValueTask<string>` / `Task.FromResult` | 44 / 80 ns | 0 / 72 B |
| `await Task.Run(() => {})` | 1.5 µs | 64 B |
| `await Task.Yield()` | 1.3 µs | 96 B |
| await + set: `ReusableSignal` / `TaskCompletionSource` | 74 / 75 ns | 0 / 88 B |
| `new CancellationTokenSource()` + `Dispose` | 23 ns | 48 B |
| the same with a timeout | 150 ns | 144 B |
| `CreateLinkedTokenSource` + `Dispose` | 77 ns | 64 B |
| `token.Register` + `Dispose` | 74 ns | 0 |
| `Task.WhenAll` over 100 completed tasks | 2.2 µs | 112 B |
| `new Timer` + `Dispose` / `new PeriodicTimer` + `Dispose` | 175 / 221 ns | 144 / 224 B |
| `Task.Delay(1)` in practice | 15.6 ms | 169 B |

Main takeaways: the synchronous path of an async method is almost free; the asynchronous one costs microseconds because of the hop to the thread pool; timers are precise only to 15.6 ms on Windows.

## Reference

### `Task`: static members

| Member | Purpose |
|---|---|
| `Run` | computation on the thread pool; unwraps an async delegate |
| `Delay` | a task that completes after a time; overloads with a token and `TimeProvider` |
| `WhenAll`, `WhenAny`, `WhenEach` (.NET 9) | combinators; overloads with `params ReadOnlySpan<Task>` (.NET 9) |
| `FromResult`, `FromException`, `FromCanceled`, `CompletedTask` | ready-made tasks |
| `Yield` | an awaitable that always yields |
| `Factory` | `TaskFactory`: `StartNew`, `FromAsync` (a wrapper for the old `Begin`/`End` pattern) |
| `WaitAll`, `WaitAny` | blocking wait — only in synchronous code |
| `CurrentId` | the id of the current task (debugging) |

### `Task`: instance members

| Member | Purpose |
|---|---|
| `Status`, `IsCompleted`, `IsCompletedSuccessfully`, `IsFaulted`, `IsCanceled` | state |
| `Exception` | an `AggregateException` with all errors, or `null` |
| `Result` (`Task<T>`) | the result, blocking; errors in an `AggregateException` |
| `GetAwaiter()` | the awaiter for `await`; `GetAwaiter().GetResult()` throws the original exception |
| `ConfigureAwait(bool)`, `ConfigureAwait(ConfigureAwaitOptions)` | where to continue, whether to throw |
| `WaitAsync(timeout / token / TimeProvider)` (.NET 6) | bound the waiting |
| `ContinueWith(…, TaskContinuationOptions)` | a continuation without `await`; rarely needed in application code |
| `Wait()` | blocking wait |
| `AsyncState`, `Id`, `CreationOptions` | service members |

### `TaskCreationOptions`

| Flag | What it does |
|---|---|
| `None` | the default |
| `LongRunning` | a dedicated thread instead of the pool |
| `PreferFairness` | FIFO order in the pool's global queue instead of the thread's local queue |
| `RunContinuationsAsynchronously` | continuations never run synchronously on the thread that completed the task |
| `AttachedToParent`, `DenyChildAttach` | child tasks (`Task.Run` denies attaching) |
| `HideScheduler` | inside the task `TaskScheduler.Current` looks like `Default` |

`TaskContinuationOptions` for `ContinueWith` adds conditions (`OnlyOnRanToCompletion`, `OnlyOnFaulted`, `OnlyOnCanceled`, `NotOn…`), `ExecuteSynchronously` and `LazyCancellation`.

### Exceptions and behavior

| Situation | What happens (.NET 11) |
|---|---|
| `await` of a faulted task | the original exception is thrown (the first of `InnerExceptions`) |
| `task.Wait()`, `task.Result` | an `AggregateException` with all errors |
| `task.GetAwaiter().GetResult()` | the original exception, unwrapped |
| `await` of a canceled task | `TaskCanceledException` (derives from `OperationCanceledException`) |
| `token.ThrowIfCancellationRequested()` | `OperationCanceledException` |
| `WaitAsync(timeout)` did not make it | `TimeoutException` |
| a second `await` of a pooled `ValueTask` | `InvalidOperationException: Operation is not valid due to the current state of the object.` |
| `GetAwaiter().GetResult()` on an incomplete pooled `ValueTask` | `InvalidOperationException` |
| an exception in `async void` | an unhandled exception on the pool: the process terminates |
| an exception in a `System.Threading.Timer` callback | the process terminates |
| an exception in `Elapsed` of `System.Timers.Timer` | swallowed, the timer keeps running |
| an error of a task nobody awaited | after a garbage collection — the `TaskScheduler.UnobservedTaskException` event; the process does not terminate |

### Versions

| Feature | Version |
|---|---|
| `ValueTask`, `IAsyncEnumerable`, `IAsyncDisposable`, `await foreach`, `await using` | .NET Core 3.0 / C# 8 |
| `PeriodicTimer`, `WaitAsync`, `Parallel.ForEachAsync`, `PoolingAsyncValueTaskMethodBuilder` | .NET 6 |
| `TimeProvider`, `ITimer`, `ConfigureAwaitOptions` | .NET 8 |
| `Task.WhenEach`, `params ReadOnlySpan<Task>` in combinators | .NET 9 |
| `System.Linq.AsyncEnumerable` in the platform | .NET 10 |

## Gotchas

### A timer with no reference stops

```csharp
int ticks = 0;
void StartUnrooted() { new Timer(_ => Interlocked.Increment(ref ticks), null, 0, 10); }
StartUnrooted(); await Task.Delay(100); int before = ticks; GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); await Task.Delay(300); Console.WriteLine($"unrooted timer ticks: before GC {before}, 300ms after GC {ticks - before}");
```

Output: `unrooted timer ticks: before GC 8, 300ms after GC 0` — in both Release and Debug. Nobody references the timer, the garbage collector collects it, and the ticks stop. Keep the timer in a field of an object that lives as long as the work.

### `System.Timers.Timer` swallows exceptions

```csharp
var st = new System.Timers.Timer(10) { AutoReset = false }; int afterThrow = 0; st.Elapsed += (_, _) => { afterThrow = 1; throw new InvalidOperationException("boom"); }; st.Start(); await Task.Delay(200); Console.WriteLine($"System.Timers.Timer threw in Elapsed, process alive: {afterThrow}");
```

Output: `System.Timers.Timer threw in Elapsed, process alive: 1`. The error vanishes without a trace. With `System.Threading.Timer` it is the opposite: an exception in the callback terminates the process (`Unhandled exception. System.InvalidOperationException: tick failed`).

### `async void` terminates the process

```csharp
async void Fire() { await Task.Yield(); throw new InvalidOperationException("boom"); }
Fire(); await Task.Delay(500); Console.WriteLine("still alive");
```

`still alive` is not printed: `Unhandled exception. System.InvalidOperationException: boom`, and the process terminates. An exception from `async void` after the first `await` is thrown to the `SynchronizationContext` or the thread pool, where nobody catches it. A lambda `async _ => …` passed to a `Timer` or an event is `async void` too.

### `Task.Delay(1)` is 15.6 ms

The minimal pause is limited by the system timer resolution. On Windows `Task.Delay(1)` lasts 15.6 ms, and `Task.Delay(16)` 30 ms. `Task.Delay` does not fit short precise intervals; for rate limiting use `PeriodicTimer` or `System.Threading.RateLimiting`.

### A `ValueTask` cannot be awaited twice or blocked on

```csharp
var vt = Awaitables.PooledAsync(1); await vt; try { await vt; Console.WriteLine("second await ok"); } catch (Exception e) { Console.WriteLine("second await: " + e.GetType().Name); }
var vt2 = Awaitables.PooledAsync(1); try { vt2.GetAwaiter().GetResult(); Console.WriteLine("blocking ok"); } catch (Exception e) { Console.WriteLine("blocking GetResult: " + e.GetType().Name); }
```

Output: `second await: InvalidOperationException` and `blocking GetResult: InvalidOperationException`. For a `ValueTask` wrapping a `Task` both calls would have worked — the error shows up only when the implementation switches to a pool.

### `.Result` throws `AggregateException`

```csharp
try { _ = Task.FromException<int>(new InvalidOperationException("z")).Result; } catch (Exception e) { Console.WriteLine($".Result: {e.GetType().Name}"); }
try { Task.FromException<int>(new InvalidOperationException("z")).GetAwaiter().GetResult(); } catch (Exception e) { Console.WriteLine($"GetAwaiter().GetResult(): {e.GetType().Name}"); }
```

Output: `.Result: AggregateException` and `GetAwaiter().GetResult(): InvalidOperationException`. A `catch (InvalidOperationException)` around `.Result` catches nothing.

### Debug allocates even on the synchronous path

In Debug the state machine is a class, and every call of an async method allocates it: `Sync(5)` takes 40 bytes in Debug, 0 in Release. The test `Sync_completion_allocates_only_for_uncached_results` accounts for this via `#if !DEBUG`. Profile allocations only in Release.

### An unobserved task error is invisible

```csharp
int unobserved = 0; TaskScheduler.UnobservedTaskException += (_, e) => { unobserved++; e.SetObserved(); };
void Fire() { _ = Task.Run(() => throw new InvalidOperationException("lost")); }
Fire(); await Task.Delay(100); GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); await Task.Delay(50); Console.WriteLine($"unobserved events: {unobserved}");
```

Output: `unobserved events: 1`. The event arrives only after a garbage collection, that is, after an unpredictable time, and the process keeps running. A fire-and-forget task (`_ = DoAsync()`) hides errors: such tasks are stored, awaited, or their exception is logged explicitly.

### The order of `WhenAll` exceptions

In .NET 11 `InnerExceptions` come in the order the tasks completed, not in argument order: verified over five runs ([advanced level](advanced.en.md#whenall-errors)). Do not rely on the first error belonging to the first task.

## Code review checklist

1. No `.Result`, `.Wait()`, `GetAwaiter().GetResult()` in code that can be asynchronous.
2. No `async void` except UI event handlers; async lambdas do not go into `Action`, `TimerCallback` or events.
3. Every long method accepts a `CancellationToken` and passes it down; `CancellationTokenSource` is disposed.
4. Timers are stored in fields and disposed; periodic async work goes through `PeriodicTimer`.
5. Independent operations run in parallel (`WhenAll`), and the number of concurrent external calls is bounded.
6. A `ValueTask` is awaited right away and once; `StartNew` is not used with an async delegate.
7. Time comes from a `TimeProvider`, so the code can be checked by a test.

### Review example

Task: a service fetches a price every 100 ms and keeps the history, and `Latest` returns the current price.

```csharp
public class PriceWatcher
{
    public List<decimal> Prices { get; } = new();

    public void Start(Func<Task<decimal>> fetch)
    {
        var timer = new Timer(async _ => Prices.Add(await fetch()), null, 0, 100);
    }

    public decimal Latest(Func<Task<decimal>> fetch) => fetch().Result;
}
```

Reviewer's comments:

1. **The timer is in a local variable.** After a garbage collection it stops: the run had 4 prices before `GC.Collect()` and 0 in the 500 ms after.
2. **An async lambda in a `TimerCallback` is `async void`.** One `fetch` error terminates the process: `Unhandled exception. System.Net.Http.HttpRequestException: price service down`.
3. **Overlapping calls.** If `fetch` takes longer than 100 ms, callbacks run in parallel and write to a `List<T>` without synchronization.
4. **No stopping and no cancellation.** The timer cannot be turned off, and `fetch` cannot be interrupted.
5. **`.Result` in `Latest`** blocks the thread and causes a deadlock in a UI application.
6. **A mutable `List` exposed.** Calling code can change the history while it is being written.
7. **Time from the system.** The behavior cannot be checked by a test without real waiting.

Fixed code:

```csharp
public sealed class PriceWatcher(TimeProvider time) : IAsyncDisposable
{
    private readonly CancellationTokenSource _stop = new();
    private readonly ConcurrentQueue<decimal> _prices = new();
    private Task _loop = Task.CompletedTask;
    private int _errors;

    public IReadOnlyCollection<decimal> Prices => _prices;
    public int Errors => Volatile.Read(ref _errors);

    public void Start(Func<CancellationToken, Task<decimal>> fetch, TimeSpan period) =>
        _loop = RunAsync(fetch, period, _stop.Token);

    public Task<decimal> LatestAsync(Func<CancellationToken, Task<decimal>> fetch, CancellationToken ct) => fetch(ct);

    private async Task RunAsync(Func<CancellationToken, Task<decimal>> fetch, TimeSpan period, CancellationToken ct)
    {
        using var timer = new PeriodicTimer(period, time);
        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                try { _prices.Enqueue(await fetch(ct)); }
                catch (Exception e) when (e is not OperationCanceledException) { Interlocked.Increment(ref _errors); }
            }
        }
        catch (OperationCanceledException) { }
    }

    public async ValueTask DisposeAsync()
    {
        _stop.Cancel();
        await _loop;
        _stop.Dispose();
    }
}
```

Check with `FakeTimeProvider`: four ticks, the second fetch fails. The result is prices `[1, 3, 4]` and `errors 1`, and after `DisposeAsync` there are no new prices, even though time is moved another 5 seconds. The loop holds a reference to the timer, bodies do not overlap, the error is counted and does not bring down the process.

## Trade-offs and alternatives

| Choice | For | Against |
|---|---|---|
| `Task` versus `ValueTask` | can be awaited many times, stored, combined | an object for every asynchronous result |
| `ValueTask` + `IValueTaskSource` | zero allocations on the hot path | strict usage rules, a complex implementation |
| `PeriodicTimer` versus `System.Threading.Timer` | no overlap, errors in ordinary async code, cancellation by token | needs a loop and a task that must be stored and awaited |
| `Parallel.ForEachAsync` versus `SemaphoreSlim` + `WhenAll` | a fixed number of worker tasks, simple | no per-item result; the limit is not shared between places in the code |
| `IAsyncEnumerable<T>` versus `Task<List<T>>` | data as it arrives, less memory | the caller holds the resource while enumerating |
| `Channel<T>` versus `IAsyncEnumerable<T>` | several producers and consumers, a buffer, backpressure | more code; more in [18b](../18b-synchronization-catalog/advanced.en.md) |
| async versus threads | thousands of waits without thousands of threads | long computations still occupy a thread; overhead of the hop |

## Interview questions

<details>
<summary>1. How does a `Task` differ from a thread?</summary>

A thread is an OS resource with a megabyte-sized stack. A `Task` is an object describing an operation and its result; it may not occupy a thread at all (waiting for I/O) or may run on a pool thread. Thousands of concurrently waiting tasks are normal, thousands of threads are not.

</details>

<details>
<summary>2. When to return `ValueTask` and when `Task`?</summary>

`Task` by default. `ValueTask` is for hot methods that often complete synchronously (a cache, a buffer), when a measurement has shown that allocations hurt: on a cache hit 0 bytes versus 72. The price is the rules: await once, do not block, do not await from several places.

</details>

<details>
<summary>3. What is wrong with `Task.Factory.StartNew(async () => …)`? (trick question)</summary>

It returns `Task<Task>`: the outer task completes at the first `await` inside the lambda, so `await` waits only for the work to begin. Also, `StartNew` uses `TaskScheduler.Current` by default, not `Default`. Use `Task.Run` (it unwraps by itself) or `.Unwrap()`.

</details>

<details>
<summary>4. Why does `.Result` cause a deadlock in a UI application but not in ASP.NET Core?</summary>

The UI has a `SynchronizationContext` with one thread: the continuation must run on it, and that thread is blocked by `.Result`. ASP.NET Core has no context, the continuation goes to the pool — no deadlock, but a pool thread is still blocked, and under load this leads to pool starvation.

</details>

<details>
<summary>5. What does `ConfigureAwait(false)` do and where is it needed?</summary>

It tells the continuation not to return to the captured `SynchronizationContext`/`TaskScheduler` and to run wherever it happens to be (usually the pool). It is needed in libraries: they do not know whether the caller has a UI context and must not occupy it. In ASP.NET Core application code there is no context, and `ConfigureAwait(false)` changes nothing.

</details>

<details>
<summary>6. Which exception does `await Task.WhenAll(a, b)` throw if both failed?</summary>

One — the exception of the task that failed first (in .NET 11, by completion time). All errors are in `whenAllTask.Exception.InnerExceptions`. `.Wait()` and `.Result` would throw an `AggregateException` with all of them.

</details>

<details>
<summary>7. How does `WaitAsync(timeout)` differ from `CancellationTokenSource(timeout)`?</summary>

`WaitAsync` stops only the waiting: the operation keeps running and consuming resources. A token with a timeout passed to the operation stops the work itself. Usually you need the token; `WaitAsync` is for when the operation does not accept a token.

</details>

<details>
<summary>8. How to tell a timeout from caller cancellation?</summary>

Your own `CancellationTokenSource` with a timeout and a linked source with the caller's token. In `catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested && !callerToken.IsCancellationRequested)` it is a timeout; otherwise it is caller cancellation, and the exception is rethrown.

</details>

<details>
<summary>9. Which timer to choose for periodic async work and why?</summary>

`PeriodicTimer`: the body runs in an ordinary async loop, so it does not overlap itself, exceptions are visible, stopping is by token cancellation, missed ticks do not accumulate (at most one is pending), and time can be replaced through `TimeProvider`. `System.Threading.Timer` with an async lambda is `async void` with overlapping calls.

</details>

<details>
<summary>10. Why can a timer stop firing without `Dispose`? (trick question)</summary>

The timer queue does not keep the timer alive. If there are no references to a `System.Threading.Timer`, the garbage collector collects it, and the ticks stop: the measurement had 8 ticks before `GC.Collect()` and 0 after. The timer must be kept in a field.

</details>

<details>
<summary>11. How is the state machine of an async method built and when does it allocate memory?</summary>

The compiler creates a struct (a class in Debug) with fields for the state, the builder, the awaiters and the live locals. While the method completes synchronously it stays on the stack, and nothing is allocated (or only a `Task<T>` for an uncacheable result). At the first real wait the builder boxes it into a box that is the returned `Task` — one allocation per call.

</details>

<details>
<summary>12. What does a type need to be awaitable?</summary>

A `GetAwaiter()` method (an extension works) returning a type with `IsCompleted`, `GetResult()` and `OnCompleted` from `INotifyCompletion` (preferably also `UnsafeOnCompleted` from `ICriticalNotifyCompletion`). The type itself needs no interface: you can make `await TimeSpan` work.

</details>

<details>
<summary>13. What are `IValueTaskSource` and `ManualResetValueTaskSourceCore` for?</summary>

So that an asynchronous operation repeated many times (reading from a socket, a channel) does not allocate an object per wait: one source is reused, and the `ValueTask` points to it with a version number. The `ManualResetValueTaskSourceCore` core implements storing the result, the continuation and the version check. Measurement: 0 bytes versus 88 for `TaskCompletionSource`.

</details>

<details>
<summary>14. What happens to the exception of a task nobody awaited?</summary>

Nothing noticeable: after a garbage collection the finalizer raises the `TaskScheduler.UnobservedTaskException` event, and the process keeps running (since .NET 4.5). The error is lost. That is why fire-and-forget tasks are forbidden or wrapped in a method that logs the exception.

</details>

<details>
<summary>15. How to test code with `Task.Delay` and timers without waiting?</summary>

Accept a `TimeProvider` and pass it to `Task.Delay`, `PeriodicTimer`, `CancellationTokenSource`, `WaitAsync` and `CreateTimer`. In the test use `FakeTimeProvider` from `Microsoft.Extensions.TimeProvider.Testing`: `Advance` moves time and runs timers synchronously. The module's tests check retry with exponential backoff, debounce and timeouts in milliseconds.

</details>

<details>
<summary>16. Why is `Parallel.ForEachAsync` better than `Task.WhenAll(items.Select(...))` for 100,000 items?</summary>

`WhenAll` creates 100,000 tasks at once and starts all operations at the same time — overloading the service and memory. `ForEachAsync` creates as many worker tasks as `MaxDegreeOfParallelism` says (by default the number of cores) and hands them items one at a time.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a ready result | `Task.FromResult(x)`, `Task.CompletedTask` |
| computation in the background | `await Task.Run(() => Compute())` |
| everything in parallel | `await Task.WhenAll(tasks)` |
| as they become ready | `await foreach (var t in Task.WhenEach(tasks))` |
| a timeout for the work | `using var cts = new CancellationTokenSource(timeout, time)` |
| a timeout for the waiting | `await task.WaitAsync(timeout)` |
| a library `await` | `.ConfigureAwait(false)` |
| ignore an error | `.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing)` |
| a pause | `await Task.Delay(t, time, ct)` |
| periodic work | `while (await timer.WaitForNextTickAsync(ct))` with `PeriodicTimer` |
| a testable timer | `time.CreateTimer(…)` |
| a stream of data | `async IAsyncEnumerable<T>` + `[EnumeratorCancellation]` |
| a parallelism limit | `Parallel.ForEachAsync(items, new ParallelOptions { MaxDegreeOfParallelism = n }, …)` |
| async disposal | `await using var x = …` |

## Related materials

- Back: [advanced level](advanced.en.md)
- Self-check: [quiz](quiz.en.md), [exercises](exercises.en.md)
- Nearby: [10 · Async/await](../10-async-await/expert.en.md), [18 · Concurrency](../18-concurrency/expert.en.md) — the thread pool, [18b · Synchronization catalog](../18b-synchronization-catalog/expert.en.md), [19 · Performance](../19-performance/expert.en.md)
- Counterparts: [JavaScript: event loop](../../../javascript/modules/13-event-loop-and-concurrency/overview.en.md), [Rust: async and Tokio](../../../rust/modules/13-async-and-tokio/overview.en.md)

## Sources

- [How async/await really works in C#](https://devblogs.microsoft.com/dotnet/how-async-await-really-works/)
- [Understanding the whys, whats, and whens of ValueTask](https://devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/)
- [IValueTaskSource interface](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.ivaluetasksource)
- [ManualResetValueTaskSourceCore struct](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources.manualresetvaluetasksourcecore-1)
- [PoolingAsyncValueTaskMethodBuilder class](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.poolingasyncvaluetaskmethodbuilder-1)
- [TaskScheduler.UnobservedTaskException event](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskscheduler.unobservedtaskexception)
- [TaskCreationOptions enum](https://learn.microsoft.com/dotnet/api/system.threading.tasks.taskcreationoptions)
- [Timer class: remarks](https://learn.microsoft.com/dotnet/api/system.threading.timer)
