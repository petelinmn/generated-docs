---
title: "Exercises: synchronization primitives"
lang: en
track: csharp
kind: module
doc: exercises
slug: 18a-synchronization-primitives
part: 3
tags: [semaphore,mutex,reader-writer-lock,async-lock,synchronization,rate-limiting,concurrency]
versions: ".NET 11, C# 15; System.Threading.RateLimiting 11.0.0"
status: verified
updated: 2026-12-01
---

# Exercises: synchronization primitives

🌐 [Русский](exercises.ru.md) · **English**

> Solve first, then compare. Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solution"`.

## 1. 🟢 Peak concurrency

**Task:** run N jobs with a limit and return the highest number running at once.

<details><summary>Hint</summary>

A counter under `lock` inside the acquired semaphore.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 1: run jobs with a limit and report the highest concurrency seen.
public static async Task<int> PeakAsync(int jobs, int limit)
{
    using var semaphore = new SemaphoreSlim(limit);
    int running = 0, peak = 0;
    var gate = new Lock();

    async Task Job()
    {
        await semaphore.WaitAsync();
        try
        {
            lock (gate) peak = Math.Max(peak, ++running);
            await Task.Delay(20);
            lock (gate) running--;
        }
        finally { semaphore.Release(); }
    }

    await Task.WhenAll(Enumerable.Range(0, jobs).Select(_ => Job()));
    return peak;
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

</details>

## 2. 🟡 A bounded buffer

**Task:** async `AddAsync` and `TakeAsync`; adding waits while the buffer is full.

<details><summary>Hint</summary>

Two semaphores: free slots and ready items.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 2: a bounded buffer from two semaphores - one counts free slots, one counts items.
public sealed class BoundedBuffer<T>(int capacity)
{
    private readonly Queue<T> _queue = new();
    private readonly SemaphoreSlim _slots = new(capacity);
    private readonly SemaphoreSlim _items = new(0);

    public async Task AddAsync(T item, CancellationToken token = default)
    {
        await _slots.WaitAsync(token);
        lock (_queue) _queue.Enqueue(item);
        _items.Release();
    }

    public async Task<T> TakeAsync(CancellationToken token = default)
    {
        await _items.WaitAsync(token);
        T item;
        lock (_queue) item = _queue.Dequeue();
        _slots.Release();
        return item;
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

In production a bounded `Channel<T>` does this.

</details>

## 3. 🟡 Run once

**Task:** an action runs once however many callers there are.

<details><summary>Hint</summary>

`Interlocked.Exchange` sets a flag atomically and returns the previous value.

</details>

<details><summary>Solution</summary>

```csharp
// Exercise 3: an action that runs once however many callers there are.
public sealed class Once
{
    private int _done;

    public bool Run(Action action)
    {
        if (Interlocked.Exchange(ref _done, 1) != 0) return false;
        action();
        return true;   // note: other callers do not wait for the action to finish
    }
}
```

[Solutions.cs](code/Solutions/Solutions.cs)

If others must wait for the result, use `Lazy<T>` or `AsyncLazy`.

</details>
