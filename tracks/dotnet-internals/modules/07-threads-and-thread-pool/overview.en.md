---
title: "07 · Threads and the thread pool"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 07-threads-and-thread-pool
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Threads and the thread pool

🌐 [Русский](overview.ru.md) · **English**

> A thread is expensive, so a program keeps few of them and gives them short jobs. Once several jobs fall asleep at the workplace, the queue stands although the processor is free.

## In brief

The module is about what a thread pool is, why a service "hangs" with the processor at 5% and how locks work.

## Key ideas

- A thread costs memory for its stack and time for its creation; the pool reuses ready ones.
- `Task.Run`, continuations after `await`, timers and ASP.NET Core requests work in one pool.
- **Starvation**: all threads are waiting, and even an instant job stands in the queue.
- The pool adds threads slowly; the waiting has to be cured and not the number of threads.
- Shared data is protected by `lock` or `Interlocked`.

## Minimal example

`app.cs`:

```csharp
using System.Diagnostics;

ThreadPool.SetMinThreads(4, 4);
Console.WriteLine($"blocking:  {await Delay(() => Thread.Sleep(1000)):0} ms of waiting, threads {ThreadPool.ThreadCount}");
await Task.Delay(1500);
Console.WriteLine($"awaiting:  {await Delay(() => Task.Delay(1000)):0} ms of waiting");

static async Task<double> Delay(Action work)
{
    for (var i = 0; i < 40; i++) ThreadPool.QueueUserWorkItem(_ => work());
    long start = Stopwatch.GetTimestamp();
    await Task.Run(() => { });                       // a tiny request that came last
    return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
}
```

```text
blocking:  1509 ms of waiting, threads 21
awaiting:  0 ms of waiting
```

Forty jobs of a second each took the threads, and an empty task waited for more than a second. With `await` the threads are free, and there is nothing to wait for.

## When to use it and when not

| Job | Where to run it |
|---|---|
| a short calculation | `Task.Run` |
| waiting for the network or a disk | `await`, without a thread |
| constant work all the time | a thread of its own or a `BackgroundService` |
| many independent calculations | `Parallel.For` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the price of a thread, the pool, starvation |
| [2. Advanced](advanced.en.md) | queues of the pool, locks, a deadlock |
| [3. Expert](expert.en.md) | the memory model, pool settings, your own thread, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 07-threads-and-thread-pool level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 07-threads-and-thread-pool level 6` |

## Related materials

- [How async works](../08-async-internals/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)
