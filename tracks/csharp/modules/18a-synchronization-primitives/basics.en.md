---
title: "Synchronization primitives: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Synchronization primitives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async/await](../10-async-await/basics.en.md), [concurrency: races and `lock`](../18-concurrency/basics.en.md) · **Time:** ~2 h

## Why it matters

[`lock`](../18-concurrency/basics.en.md) admits **one** and does not work with `await`. Often you need something else: no more than N concurrent calls to someone's API, waiting for a signal, many readers and one writer, no second instance of a program. Separate primitives exist for that.

| Task | Primitive |
|---|---|
| one participant, synchronous code | `lock` on `System.Threading.Lock` |
| one participant around `await` | `SemaphoreSlim(1, 1)` |
| no more than N at once | `SemaphoreSlim(N)` |
| many readers, one writer | `ReaderWriterLockSlim` |
| one owner per computer | a named `Mutex` |
| wait for a signal | `TaskCompletionSource`, `ManualResetEventSlim` |
| wait for N events | `CountdownEvent`, `Task.WhenAll` |
| phases shared by participants | `Barrier` |
| a limit with a queue and refusal | `RateLimiter` |

## SemaphoreSlim

A semaphore is a counter of permits. `Wait`/`WaitAsync` takes one and waits when none is left; `Release` returns it. `new SemaphoreSlim(3, 3)` means three free permits out of three possible.

Three rules:

1. `WaitAsync` before `try`, `Release` in `finally`.
2. Release only what you got: after a timeout or cancellation do not call `Release`.
3. Set a maximum: without it an extra `Release` silently raises the limit.

```csharp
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
```

[Ex01_SemaphoreSlim.cs](code/Examples/Ex01_SemaphoreSlim.cs)

- `WaitAsync(timeout, token)` returns `false` when no permit became free, and throws `OperationCanceledException` on cancellation.
- Waiting does not block a thread.
- `CurrentCount` is for observation only: it may change by the next line.

## Limiting concurrency

```csharp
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
```

[Ex01_SemaphoreSlim.cs](code/Examples/Ex01_SemaphoreSlim.cs)

Results come in input order. Tasks for all items are created at once here; for very long sequences use [`Parallel.ForEachAsync`](../18-concurrency/advanced.en.md), which pulls items as work progresses.

## Beginner mistakes

- ❌ `Release` without a successful `Wait`.
- ❌ `Wait()` in async code → ✅ `await WaitAsync()`.
- ❌ Acquiring again inside an already held `SemaphoreSlim(1,1)`: you deadlock yourself.
- ❌ A new semaphore per method call: it limits nothing.

## Related materials

- [Concurrency and synchronization](../18-concurrency/overview.en.md)
- Every synchronization mechanism — purpose, internals, cost: [18b · .NET synchronization catalog](../18b-synchronization-catalog/overview.en.md)

## Sources

- [SemaphoreSlim](https://learn.microsoft.com/dotnet/api/system.threading.semaphoreslim)
- [Overview of synchronization primitives](https://learn.microsoft.com/dotnet/standard/threading/overview-of-synchronization-primitives)
