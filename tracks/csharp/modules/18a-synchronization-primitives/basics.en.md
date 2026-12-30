---
title: "Synchronization primitives: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0 (code verified by running on .NET 10 SDK, C# 14)"
status: verified
updated: 2026-12-30
---

# Synchronization primitives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async/await](../10-async-await/basics.en.md), [multithreading: races and `lock`](../18-concurrency/basics.en.md) · **Time:** ~2 h

## What this module is about

When several tasks run at the same time they have to agree on access to shared things: a counter, a file, a database connection, someone else's API with a request limit. The [previous module](../18-concurrency/basics.en.md) used `lock` for this: it lets **one** participant in and makes the others wait, blocking their threads. But `lock` cannot be combined with `await`, and it cannot "let in at most three".

This module covers the main tool for asynchronous code, `SemaphoreSlim`, and a map of the other primitives. By the end the reader can:

- pick a primitive for a task from the table below;
- limit the number of simultaneous operations;
- wait for a permit with a timeout and cancellation without losing or multiplying permits;
- explain why a counter loses updates without synchronization.

## Which problem each primitive solves

An analogy: a car park. `lock` is one space and a barrier; a semaphore is a car park with N spaces: a driver enters if there is a space, the rest wait at the entrance, and a leaving driver frees a space. A system-wide mutex is the single garage key for the whole building.

```mermaid
flowchart LR
    T1[task 1] --> S{{semaphore: 3 permits}}
    T2[task 2] --> S
    T3[task 3] --> S
    T4[task 4<br/>waits] -.-> S
    S --> R[(shared resource)]
```

| Task | Primitive |
|---|---|
| one participant, synchronous code | `lock` on `System.Threading.Lock` |
| one participant around `await` | `SemaphoreSlim(1, 1)` |
| at most N at the same time | `SemaphoreSlim(N)` |
| many readers, one writer | `ReaderWriterLockSlim` |
| one owner for the whole computer | named `Mutex` |
| wait for a signal | `TaskCompletionSource`, `ManualResetEventSlim` |
| wait for N events | `CountdownEvent`, `Task.WhenAll` |
| phases shared by participants | `Barrier` |
| a limit with a queue and rejection | `RateLimiter` |

Most rows of the table are covered by the [advanced level](advanced.en.md); the internals and cost of each mechanism are described in the [18b catalog](../18b-synchronization-catalog/overview.en.md). Here is the foundation everything else builds on.

## Blocking and asynchronous waiting

An operating-system thread is an expensive resource: a web server has a few dozen of them and thousands of requests. When `lock` or `Wait()` waits, the thread just stands there doing nothing, and if enough threads end up like that, the server stops serving new requests. `await` works differently: a waiting task hands its thread back to the pool and continues when what it needs becomes available. That is why asynchronous code waits through `WaitAsync` rather than `Wait`.

The second limitation of `lock`: its owner is bound to a thread. After an `await` the continuation may run on another thread, and the lock cannot be "released" from there; the compiler forbids `await` inside `lock`. A semaphore has no owner: a permit can be returned from any thread, which is why it works with `await`.

## Why a shared counter loses updates

The statement `counter++` looks like one operation but consists of three: read the value, add one, write it back. If two threads both read `5`, both write `6` and one increment disappears. This is a **data race**. The protection is to make the three steps indivisible: let one participant at a time into that piece of code. A semaphore with `(1, 1)` does exactly that, and for simple counters there is also `Interlocked.Increment`, which performs the operation atomically at the processor level.

## SemaphoreSlim

A **semaphore** is a counter of permits. `Wait`/`WaitAsync` takes one permit and waits if there are none; `Release` returns one. `new SemaphoreSlim(3, 3)` means three free permits out of a maximum of three (the second argument is the maximum). `WaitAsync` does not block a thread while waiting, so it suits code with `await`.

Three rules:

1. `WaitAsync` goes before `try`, `Release` goes in `finally`: if the wait failed, there is nothing to release.
2. Release only what was acquired: after a timeout or cancellation, do not call `Release`.
3. Set the maximum: without it an extra `Release` silently raises the limit.

The `Gate` class wraps a semaphore: `TryRunAsync` runs an action if a permit is obtained within `timeout`, and returns `false` otherwise.

```csharp
// Example: SemaphoreSlim beyond the basics - timeouts, cancellation and a result per job.
// Module: csharp/18a-synchronization-primitives (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Gate"
namespace Examples;

#region gate
public sealed class Gate(int permits) : IDisposable
{
    private readonly SemaphoreSlim _semaphore = new(permits, permits);

    public int Free => _semaphore.CurrentCount;

    // Returns false when no permit became free in time; nothing has to be released then.
    public async Task<bool> TryRunAsync(Func<Task> action, TimeSpan timeout, CancellationToken token = default)
    {
        if (!await _semaphore.WaitAsync(timeout, token)) return false;
        try
        {
            await action();
            return true;
        }
        finally
        {
            _semaphore.Release();   // only after a successful wait
        }
    }

    public void Dispose() => _semaphore.Dispose();
}
#endregion

#region throttle
public static class Throttled
{
    // Results keep the order of the input, although the jobs finish in any order.
    public static async Task<TResult[]> SelectAsync<T, TResult>(
        IEnumerable<T> source, int maxConcurrency,
        Func<T, CancellationToken, Task<TResult>> selector, CancellationToken token = default)
    {
        using var semaphore = new SemaphoreSlim(maxConcurrency);
        var tasks = source.Select(async item =>
        {
            await semaphore.WaitAsync(token);
            try { return await selector(item, token); }
            finally { semaphore.Release(); }
        });
        // WhenAll finishes only after every task has, so disposing the semaphore is safe.
        return await Task.WhenAll(tasks);
    }
}
#endregion
```

- `WaitAsync(timeout, token)` returns `false` if no permit became free, and throws `OperationCanceledException` on cancellation.
- `CurrentCount` is for observation only: by the next line the value may have changed.
- The `Throttled` class in the second block of the file limits parallelism: tasks for all elements are created at once, but only `maxConcurrency` of them do the work. Results follow the order of the input although the tasks finish in any order.

## Timeout and cancellation: what counts as success

`WaitAsync` has three outcomes, and the code must tell them apart. The permit was obtained: work can proceed and the permit must be returned in `finally`. Time ran out: the method returned `false`, the caller holds no permit, there is nothing to return, and the code must decide what to do with the refusal (retry later, answer the client with "service busy", skip the task). The operation was cancelled: `OperationCanceledException` is thrown, and there is no permit either. A typical mistake is calling `Release` in all three cases: after a refusal the semaphore gets an extra permit and the limit stops working. `Gate.TryRunAsync` avoids this by construction: `Release` sits inside a `try` that begins only after a successful `WaitAsync`.

## Runnable example

The program checks four things: the parallelism limit in `Throttled`, `Gate` refusing on timeout, the difference between a semaphore with and without a maximum, and a counter losing updates. `Ex01_SemaphoreSlim.cs` is included in a console project as it is.

```csharp
using Examples;

// 1. Throttle: at most 3 jobs at the same time
var running = 0;
var peak = 0;
var results = await Throttled.SelectAsync(Enumerable.Range(1, 10), 3, async (n, token) =>
{
    var now = Interlocked.Increment(ref running);
    int seen;
    do { seen = peak; } while (now > seen && Interlocked.CompareExchange(ref peak, now, seen) != seen);
    await Task.Delay(50 - n * 3, token);   // later items finish sooner
    Interlocked.Decrement(ref running);
    return n * n;
});
Console.WriteLine($"results: {string.Join(",", results)}");
Console.WriteLine($"peak concurrency: {peak}");

// 2. Gate with a timeout
using var gate = new Gate(1);
var hold = new TaskCompletionSource();
var first = gate.TryRunAsync(() => hold.Task, TimeSpan.FromSeconds(1));
await Task.Delay(50);
Console.WriteLine($"free while busy: {gate.Free}");
var second = await gate.TryRunAsync(() => Task.CompletedTask, TimeSpan.FromMilliseconds(100));
Console.WriteLine($"second got in: {second}");
hold.SetResult();
Console.WriteLine($"first finished: {await first}, free now: {gate.Free}");

// 3. Release without a wait and no maximum
var unbounded = new SemaphoreSlim(1);
unbounded.Release();
Console.WriteLine($"no max: count {unbounded.CurrentCount}");
var bounded = new SemaphoreSlim(1, 1);
try { bounded.Release(); } catch (SemaphoreFullException) { Console.WriteLine("SemaphoreFullException"); }

// 4. Lost updates without synchronization vs with a semaphore
var counter = 0;
await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => { for (var i = 0; i < 100_000; i++) counter++; })));
Console.WriteLine($"unsynchronized: {(counter == 800_000 ? "exact" : "lost updates")}");
var safe = 0;
var sem = new SemaphoreSlim(1, 1);
await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(async () =>
{
    for (var i = 0; i < 10_000; i++) { await sem.WaitAsync(); try { safe++; } finally { sem.Release(); } }
})));
Console.WriteLine($"with semaphore: {safe}");
```

Output:

```text
results: 1,4,9,16,25,36,49,64,81,100
peak concurrency: 3
free while busy: 0
second got in: False
first finished: True, free now: 1
no max: count 2
SemaphoreFullException
unsynchronized: lost updates
with semaphore: 80000
```

### Walk-through

- `results: 1,4,9,…,100` — results are in input order although the delay decreased with the number and later items finished earlier.
- `peak concurrency: 3` — at any moment no more than three tasks ran, as requested. Ten tasks were created at once, but the semaphore let in three at a time.
- `free while busy: 0` — the single permit of `Gate` is held by the first task, kept alive through a `TaskCompletionSource`.
- `second got in: False` — the second task waited 100 ms, did not get in and left without calling `Release`: in `TryRunAsync` it appears only after a successful wait.
- `first finished: True, free now: 1` — after the first one finished, the permit came back.
- `no max: count 2` — with a semaphore without a maximum, an extra `Release` silently raised the permits to two: a "single space" now admits two. `SemaphoreFullException` on the semaphore with a maximum turns the same bug into an explicit exception.
- `unsynchronized: lost updates` — `counter++` is a read, an add and a write, and threads overwrite each other. The value is non-deterministic, but the total is usually below `800000`. With the semaphore the result is exact: `80000`.

## When to use

| Situation | Approach |
|---|---|
| at most 5 simultaneous requests to someone else's API | `SemaphoreSlim(5)` or `Parallel.ForEachAsync` with `MaxDegreeOfParallelism` |
| protecting shared state around `await` | `SemaphoreSlim(1, 1)` (see the async lock at the [advanced level](advanced.en.md)) |
| protecting a short synchronous section | `lock` |
| forbidding a second launch of the program | named `Mutex` (see the [advanced level](advanced.en.md)) |
| a limit of "N requests per second" with rejection | `RateLimiter`, see the [rate-limiting recipe](../../recipes/rate-limiting/basics.en.md) |
| not suitable: a distributed lock between servers | an external mechanism (a database lock, [Redis](../../../redis/overview.en.md)); a semaphore lives in one process |

| Criterion | `lock` | `SemaphoreSlim` | `Mutex` | `ReaderWriterLockSlim` |
|---|---|---|---|---|
| works with `await` | no | yes | no | no |
| participants | one | N | one | many readers, one writer |
| scope | process | process | computer (when named) | process |
| cost | minimal | low | high (OS kernel) | medium |

Analogues in other languages: Python `asyncio.Semaphore` and `threading.Lock` ([asyncio](../../../python/modules/14-asyncio/basics.en.md)), goroutines and channels in Go.

## Try it yourself

1. Pass `maxConcurrency = 1` to `Throttled.SelectAsync`. What is `peak`, and does the result order change?
2. Create `new SemaphoreSlim(1)` without a maximum and call `Release` three times in a row. How many tasks now pass `WaitAsync` without waiting?
3. Remove `Release` from `finally` in `Gate.TryRunAsync` and call the method twice with a 100 ms timeout. What does the second call return?

<details><summary>Answers</summary>

1. `peak` is `1`, and the result order does not change: it is defined by the input order, not by the completion order.
2. Four: the initial permit plus three added (`CurrentCount` becomes 4). That is exactly why a maximum should be set.
3. `false`: there is a single permit and the first call did not release it, so the second waits until the timeout. That is a permit leak.

</details>

## Common beginner mistakes

- ❌ `Release` without a successful `Wait`.
- ❌ `Wait()` in asynchronous code. ✅ `await WaitAsync()`.
- ❌ Acquiring again inside an already acquired `SemaphoreSlim(1,1)`: the task deadlocks itself.
- ❌ A new semaphore per method call: it limits nothing.
- ❌ `Release` outside `finally`: an exception in the action occupies the permit for ever.

## Summary

- A semaphore is a counter of permits; `SemaphoreSlim` with `WaitAsync` suits code with `await`.
- `WaitAsync` before `try`, `Release` in `finally`, release only what was acquired.
- Always set the maximum of permits: it turns a counting bug into an exception.
- A semaphore for N limits parallelism, and with `(1, 1)` it acts as an asynchronous `lock`.
- Without synchronization a shared counter loses updates.

**Next:** an async lock, a lock per key, reader/writer, a named mutex and signals — at the [advanced level](advanced.en.md).

## Related materials

- [Concurrency and synchronization](../18-concurrency/overview.en.md)
- All synchronization mechanisms — purpose, internals, cost: [18b · Catalog of .NET synchronization mechanisms](../18b-synchronization-catalog/overview.en.md)
- [Python: asyncio](../../../python/modules/14-asyncio/basics.en.md)

## Sources

- [SemaphoreSlim](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
