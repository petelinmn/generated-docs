---
title: "Exercises: .NET async catalog"
lang: en
track: csharp
kind: module
doc: exercises
slug: 10a-async-catalog
part: 2
tags: [async-await, time-provider, task-combinators, async-streams, channels, cancellation-token]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Exercises: .NET async catalog

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`. Tests with time use `FakeTimeProvider` and run in milliseconds.

## 1. 🟢 Retry with exponential backoff

**Task:** `AsyncRetry.RetryAsync(op, attempts, baseDelay, TimeProvider time, ct)` calls `op` up to `attempts` times. After a failure it waits `baseDelay`, then `2 × baseDelay`, `4 × baseDelay`… The last error is rethrown. Cancellation (`OperationCanceledException`) is not retried. Time comes only from `time`.

<details><summary>Hint</summary>

A loop with `try`/`catch` and the filter `when (attempt < attempts && e is not OperationCanceledException)`. The pause is `Task.Delay(delay, time, ct)`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 1: retry with exponential backoff; time comes from TimeProvider, so tests need no real waiting.
public static class AsyncRetry
{
    public static async Task<T> RetryAsync<T>(Func<CancellationToken, Task<T>> op, int attempts, TimeSpan baseDelay,
        TimeProvider time, CancellationToken ct = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(attempts, 1);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await op(ct);
            }
            catch (Exception e) when (attempt < attempts && e is not OperationCanceledException)
            {
                TimeSpan delay = baseDelay * Math.Pow(2, attempt - 1); // 1x, 2x, 4x...
                await Task.Delay(delay, time, ct);
            }
        }
    }
}
```

A test with `FakeTimeProvider` checks the moments of the attempts: `0`, `1` and `3` seconds, and with a persistent error — exactly 3 calls and an `IOException` rethrown.

</details>

## 2. 🟢 Debounce

**Task:** `Debouncer(TimeProvider time, TimeSpan delay, Action action)` with a `Trigger()` method. The action runs once when `delay` has passed since the last `Trigger()`. Every new `Trigger()` postpones the firing.

<details><summary>Hint</summary>

One `ITimer` from `time.CreateTimer(..., Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan)`, and in `Trigger` — `Change(delay, Timeout.InfiniteTimeSpan)`: the timer restarts and fires once.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 2: run the action once the calls have stopped for `delay`.
public sealed class Debouncer(TimeProvider time, TimeSpan delay, Action action) : IDisposable
{
    private readonly Lock _lock = new();
    private ITimer? _timer;

    public void Trigger()
    {
        lock (_lock)
        {
            _timer ??= time.CreateTimer(_ => action(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
            _timer.Change(delay, Timeout.InfiniteTimeSpan); // restart the countdown, fire once
        }
    }

    public void Dispose()
    {
        lock (_lock) _timer?.Dispose();
    }
}
```

The test: `Trigger`, 200 ms, `Trigger`, 200 ms — the action has not run; another 100 ms — it ran once; another 5 seconds — still once.

</details>

## 3. 🟡 One request per key

**Task:** `AsyncCache<TKey, TValue>.GetOrAddAsync(key, load)`. If ten callers ask for the same key at the same time, `load` runs once, and all of them get its result. If loading failed, the error goes to all waiters, but the next call loads again.

<details><summary>Hint</summary>

`ConcurrentDictionary<TKey, Lazy<Task<TValue>>>`: `GetOrAdd` may call the factory several times, but `Lazy` guarantees a single run of `load`. On an error remove exactly this pair via `TryRemove(KeyValuePair)`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 3: concurrent callers for one key share one load; a failed load is forgotten.
public sealed class AsyncCache<TKey, TValue> where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, Lazy<Task<TValue>>> _items = new();

    public async Task<TValue> GetOrAddAsync(TKey key, Func<TKey, Task<TValue>> load)
    {
        var lazy = _items.GetOrAdd(key, k => new Lazy<Task<TValue>>(() => load(k)));
        try
        {
            return await lazy.Value;
        }
        catch
        {
            _items.TryRemove(new KeyValuePair<TKey, Lazy<Task<TValue>>>(key, lazy)); // only this attempt
            throw;
        }
    }
}
```

`TryRemove(new KeyValuePair(key, lazy))` removes the entry only if the dictionary still holds this same attempt: if another thread has already started a new load, it is left alone.

</details>

## 4. 🟡 Hedging requests

**Task:** `Hedging.FirstSuccessfulAsync(ops, ct)` starts all operations at the same time and returns the result of the first successful one; the others are canceled. If all failed — an `AggregateException` with all errors.

<details><summary>Hint</summary>

A list of tasks and a loop with `Task.WhenAny`: remove the completed task from the list; if it succeeded — `Cancel()` the shared source and return the result, otherwise remember the error.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 4: the first successful result wins; the rest are canceled; all failed -> AggregateException.
public static class Hedging
{
    public static async Task<T> FirstSuccessfulAsync<T>(IReadOnlyList<Func<CancellationToken, Task<T>>> ops,
        CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var pending = ops.Select(op => op(cts.Token)).ToList();
        var errors = new List<Exception>();
        while (pending.Count > 0)
        {
            Task<T> done = await Task.WhenAny(pending);
            pending.Remove(done);
            if (done.IsCompletedSuccessfully)
            {
                cts.Cancel();
                return done.Result;
            }
            errors.Add(done.Exception?.InnerException ?? new OperationCanceledException());
        }
        ct.ThrowIfCancellationRequested();
        throw new AggregateException("All attempts failed.", errors);
    }
}
```

The test: the first operation fails, the second waits forever, the third returns `3`. The result is `3`, and the second operation's token is canceled.

</details>

## 5. 🔴 Merging async streams

**Task:** `AsyncMerge.MergeAsync(sources, ct)` yields the elements of several `IAsyncEnumerable<T>` in the order they arrive. An error of any source propagates to the consumer. If the consumer stopped enumerating, the sources stop.

<details><summary>Hint</summary>

An unbounded `Channel<T>`: one pump task per source writes to the channel; `WhenAll` of all pumps completes the channel (with an error, if there was one). The consumer reads `ReadAllAsync`. In `finally` — cancel the pumps and wait with `SuppressThrowing`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 5: merge async streams in arrival order through a channel.
public static class AsyncMerge
{
    public static async IAsyncEnumerable<T> MergeAsync<T>(IEnumerable<IAsyncEnumerable<T>> sources,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var channel = Channel.CreateUnbounded<T>();
        Task pump = Task.WhenAll(sources.Select(async source =>
        {
            await foreach (T item in source.WithCancellation(cts.Token))
                await channel.Writer.WriteAsync(item, cts.Token);
        })).ContinueWith(t => channel.Writer.Complete(t.Exception?.InnerException), TaskScheduler.Default);
        try
        {
            await foreach (T item in channel.Reader.ReadAllAsync(ct))
                yield return item;               // a source's exception surfaces here
        }
        finally
        {
            cts.Cancel();                        // the consumer stopped early: stop the producers
            await pump.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }
}
```

The test releases the sources' elements one at a time through `TaskCompletionSource` and checks the order `a0, b0, a1, b1`. Another test checks that a source's `IOException` reaches `await foreach`.

</details>

## 6. 🔴 Async auto-reset event

**Task:** `AsyncAutoResetEvent` with the methods `WaitAsync(ct)` and `Set()`. `Set` releases exactly one waiter (in queue order), and if nobody is waiting it remembers the signal for the next `WaitAsync`. A canceled waiter leaves the queue and does not "eat" the next signal.

<details><summary>Hint</summary>

A `LinkedList<TaskCompletionSource>` queue under a `Lock` and a `_signaled` flag. On cancellation remove the node from the queue if it is still there. Call `TrySetResult` outside the lock, and create the `TaskCompletionSource` with `RunContinuationsAsynchronously`.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 6: an async auto-reset event: Set releases exactly one waiter or stays signaled for the next one.
public sealed class AsyncAutoResetEvent
{
    private readonly Lock _lock = new();
    private readonly LinkedList<TaskCompletionSource> _waiters = new();
    private bool _signaled;

    public Task WaitAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            if (_signaled) { _signaled = false; return Task.CompletedTask; }
            if (ct.IsCancellationRequested) return Task.FromCanceled(ct);
            var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            LinkedListNode<TaskCompletionSource> node = _waiters.AddLast(tcs);
            if (ct.CanBeCanceled)
            {
                CancellationTokenRegistration reg = ct.Register(() =>
                {
                    lock (_lock)
                    {
                        if (node.List is null) return;   // already released by Set
                        _waiters.Remove(node);
                    }
                    tcs.TrySetCanceled(ct);
                });
                tcs.Task.ContinueWith(_ => reg.Dispose(), TaskScheduler.Default);
            }
            return tcs.Task;
        }
    }

    public void Set()
    {
        TaskCompletionSource? toRelease = null;
        lock (_lock)
        {
            if (_waiters.First is { } first) { _waiters.RemoveFirst(); toRelease = first.Value; }
            else _signaled = true;
        }
        toRelease?.TrySetResult(); // outside the lock
    }
}
```

`node.List is null` means that `Set` has already taken this waiter: then cancellation does nothing, and the signal is not lost. The synchronous counterpart is `AutoResetEvent`, covered in the [synchronization catalog](../18b-synchronization-catalog/basics.en.md#signals-events).

</details>
