---
title: ".NET async catalog"
lang: en
track: csharp
kind: module
doc: overview
slug: 10a-async-catalog
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [async-await, task, valuetask, ivaluetasksource, task-combinators, synchronization-context, configureawait, cancellation-token, timers, periodic-timer, time-provider, async-streams, iasyncenumerable, async-disposable]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# .NET async catalog

🌐 [Русский](overview.ru.md) · **English**

## In short

Around `async`/`await` in .NET sit dozens of tools: `Task`, `ValueTask` and `IValueTaskSource`, ready-made tasks, `Task.Run` and `StartNew`, the combinators `WhenAll`, `WhenAny`, `WhenEach`, `WaitAsync`, the synchronization context and `ConfigureAwaitOptions`, cancellation tokens, five timers and `TimeProvider`, async streams with LINQ, `await using`, `Parallel.ForEachAsync`. This module is a reference for all of them: what each one is, when to use it, how it works inside, what it costs and where the gotchas are. How `await` itself works is explained in [module 10](../10-async-await/overview.en.md), coordination primitives in the [synchronization catalog](../18b-synchronization-catalog/overview.en.md).

## Key ideas

- `Task` by default; `ValueTask` for hot methods that often complete synchronously, and it is awaited exactly once.
- `Task.Run` is for computation, not I/O. `StartNew` with an async lambda returns `Task<Task>`.
- `WhenAll` throws one exception, all of them are in `task.Exception`; `WaitAsync` stops the waiting, not the work.
- `ConfigureAwait(false)` in libraries; `.Result` in a UI context is a deadlock.
- For periodic async work use `PeriodicTimer`; a timer with no reference is collected by the garbage collector, and an `async` lambda in a `Timer` is `async void`.
- `TimeProvider` makes time replaceable: `FakeTimeProvider` checks delays and timeouts in milliseconds.
- The synchronous path of an async method is almost free (36 ns, 0 bytes); the asynchronous one costs one state machine box and about a microsecond.

## Minimal example

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
Task<string>[] pages = [Load("a", cts.Token), Load("b", cts.Token)];
await foreach (Task<string> t in Task.WhenEach(pages))
    Console.WriteLine(await t);                     // b, then a: in completion order

using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(100));
for (int i = 0; i < 3 && await timer.WaitForNextTickAsync(cts.Token); i++)
    Console.WriteLine($"tick {i}");

static async Task<string> Load(string name, CancellationToken ct)
{
    await Task.Delay(name == "a" ? 200 : 50, ct);
    return name;
}
```

Output: `b`, `a`, `tick 0`, `tick 1`, `tick 2`.

## When to use it and when not

- ✅ Choosing a tool for async code, background and periodic tasks, timeouts and cancellation, testing time-dependent code, analyzing deadlocks and leaked tasks, code review, interview preparation.
- ❌ First encounter with `async`/`await` — start with [module 10](../10-async-await/basics.en.md). Locks and signals between threads are in the [synchronization catalog](../18b-synchronization-catalog/overview.en.md).

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tools map, task types and statuses, starting work, combinators, cancellation, five timers, async streams, `await using`, bounding parallelism |
| [2. Advanced](advanced.en.md) | `ValueTask` rules, `StartNew` and `LongRunning`, `Task.Yield`, `WhenAll` errors, races, `WaitAsync`, context and deadlock, `ConfigureAwaitOptions`, timeout versus cancellation, `TimeProvider` and `FakeTimeProvider`, async LINQ |
| [3. Expert](expert.en.md) | state machine and builder, cached tasks, the awaiter pattern, `IValueTaskSource`, the pooling builder, timers inside, measurements, reference, gotchas, code review, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md): retry with backoff, debounce, single flight, hedging, merging streams, async event |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_TaskTypes.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [10 · Async/await](../10-async-await/overview.en.md)
- Nearby: [18b · Synchronization catalog](../18b-synchronization-catalog/overview.en.md), [18a · Synchronization primitives](../18a-synchronization-primitives/overview.en.md), [09a · Date and time](../09a-date-and-time/overview.en.md) — `TimeProvider`
- Next: [18 · Concurrency](../18-concurrency/overview.en.md), [19 · Performance](../19-performance/overview.en.md)
- Counterparts: [JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.en.md), [Python](../../../python/modules/14-asyncio/overview.en.md), [Rust](../../../rust/modules/13-async-and-tokio/overview.en.md), [Go](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- All operators: [07a · LINQ operator catalog](../07a-linq-operators-catalog/overview.en.md) — behavior, execution and cost
- Reference: [08a · Exceptions and error handling reference for .NET](../08a-exceptions-catalog/overview.en.md)
