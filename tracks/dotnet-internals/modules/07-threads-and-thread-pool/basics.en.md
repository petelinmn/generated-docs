---
title: "07 · Threads and the thread pool: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Threads and the thread pool: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async/await](../../../csharp/modules/10-async-await/overview.en.md), [concurrency in C#](../../../csharp/modules/18-concurrency/overview.en.md) · **Time:** ~1 h

## What this module is about

During a sale the order service began to answer in 15 seconds. The processor is loaded by 5%, the database answers fast, there are no errors. Ten minutes later it passed by itself. After the module the reader can:

- explain who executes the code of a program;
- recognize pool starvation and find its reason;
- protect shared data from two threads.

## Model: a workshop with workers

Threads are workers. Hiring a new one takes long, and each needs a place. So the workshop has a permanent crew and a common belt of jobs: whoever is free takes the next one. This is a **thread pool**.

If a worker sent an order to a supplier and **stands by the phone**, their place is lost for everybody. If they left a note "call when it comes" and took another job, the crew copes with five times more work. Standing by the phone is `Thread.Sleep`, `.Result`, `.Wait()`. The note is `await`.

```mermaid
flowchart LR
  Q["queue of jobs"] --> P1["thread 1"]
  Q --> P2["thread 2"]
  Q --> P3["thread N = number of cores"]
  P1 -->|"await: a note"| IO["network, disk, timer"]
  IO -->|"ready: a new job"| Q
```

## Who executes the code

`app.cs`:

```csharp
var thread = new Thread(() => Show("own thread")) { Name = "reports", IsBackground = true };
thread.Start();
thread.Join();
await Task.Run(() => Show("Task.Run"));
await Task.Factory.StartNew(() => Show("LongRunning"), TaskCreationOptions.LongRunning);

static void Show(string title) =>
    Console.WriteLine($"{title}: pool {Thread.CurrentThread.IsThreadPoolThread}, background {Thread.CurrentThread.IsBackground}");
```

```text
own thread: pool False, background True
Task.Run: pool True, background True
LongRunning: pool False, background True
```

- `Task.Run` gives the job to the pool.
- `LongRunning` asks for a separate thread: the job takes the place for long.
- A **background** thread does not prevent the program from ending. A thread created through `new Thread` is not background by default: the program waits for it.

## Why not create threads yourself

`app.cs`:

```csharp
using System.Diagnostics;

const int Count = 2000;
Measure("threads", () =>
{
    var threads = new Thread[Count];
    for (var i = 0; i < Count; i++) (threads[i] = new Thread(() => { })).Start();
    foreach (Thread thread in threads) thread.Join();
});
Measure("pool", () => Task.WaitAll(Enumerable.Range(0, Count).Select(_ => Task.Run(() => { })).ToArray()));

static void Measure(string title, Action action)
{
    action();
    long start = Stopwatch.GetTimestamp();
    action();
    Console.WriteLine($"{title}: {Stopwatch.GetElapsedTime(start).TotalMicroseconds / Count:0.0} us per item");
}
```

```text
threads: 259.1 us per item
pool: 1.3 us per item
```

Creating a thread is hundreds of times more expensive than giving a job to the pool. Besides, each reserves space for its stack (1.5 MB on Windows, usually 8 MB of addresses on Linux; physical memory is taken as it is used), and a thousand working threads fight for the cores.

## Starvation

Let us return to the [example from the overview](overview.en.md). Four threads are ready in the pool. Forty jobs sleep for a second each. The pool sees that the queue does not move and adds threads, not at once but one or two a second. The forty-first job, an empty one, waits with the rest.

A real accident looks the same:

1. The database began to answer 200 ms longer.
2. The code waits for it through `.Result`, the threads are busy.
3. Requests pile up faster than the pool grows.
4. Everybody waits, even the health check; the load balancer turns the server off, and the others get more.

**The signs:** the processor is free, the number of threads grows, the queue of the pool is not empty.

`app.cs`:

```csharp
ThreadPool.GetMinThreads(out int workers, out _);
ThreadPool.GetMaxThreads(out int max, out _);
Console.WriteLine($"min = processors: {workers == Environment.ProcessorCount}, max {max}");
ThreadPool.SetMinThreads(2, 2);
using var gate = new ManualResetEventSlim();
for (var i = 0; i < 50; i++) ThreadPool.QueueUserWorkItem(_ => gate.Wait());
Thread.Sleep(200);
Console.WriteLine($"queue is not empty: {ThreadPool.PendingWorkItemCount > 0}");
gate.Set();
```

```text
min = processors: True, max 32767
queue is not empty: True
```

The minimum number of threads equals the number of cores: up to it threads are created at once, above it slowly. Raising the minimum (`SetMinThreads`) is a temporary painkiller, the cure is `await` all the way down.

## Shared data

`app.cs`:

```csharp
var gate = new Lock();
int count = 0, unsafeCount = 0;
long before = Monitor.LockContentionCount;
Parallel.For(0, 1_000_000, _ =>
{
    unsafeCount++;
    lock (gate) count++;
});
Console.WriteLine($"with lock {count}, without it {(unsafeCount < count ? "less" : "the same")}");
Console.WriteLine($"threads waited for the lock: {Monitor.LockContentionCount > before}");
int atomic = 0;
Parallel.For(0, 1_000_000, _ => Interlocked.Increment(ref atomic));
Console.WriteLine($"Interlocked {atomic}");
```

```text
with lock 1000000, without it less
threads waited for the lock: True
Interlocked 1000000
```

`unsafeCount++` is three steps: read, add, write. Two threads read one number, and one addition is lost. The error is not constant, so tests often do not see it.

- **`lock`** lets in one at a time. The class `Lock` appeared in .NET 9; earlier an `object` was taken for it.
- **`Interlocked`** is one indivisible operation on one number, faster.

## When to use

| Means | Fits | Does not fit |
|---|---|---|
| `await` | waiting for the network, files, a database | calculations |
| `Task.Run` | a short calculation, to free the interface | a wrapper around waiting on a server |
| `Parallel.ForEach` | calculations over an array | network requests |
| `Parallel.ForEachAsync` | many requests with a limit | |
| `new Thread` | one constant job | short jobs |
| `Channel<T>` | handing jobs from some to others | a shared counter |

## Try it yourself

<details>
<summary>Set `SetMinThreads(40, 40)` in the starvation example. What changes?</summary>


The waiting almost disappears: the threads are created at once. But with 80 jobs everything repeats.


</details>

<details>
<summary>Replace `lock (gate) count++` with `Interlocked.Increment(ref count)` and measure the time. Which is faster?</summary>


`Interlocked`: there is no entering and leaving. But it cannot protect two related fields.


</details>

<details>
<summary>Remove `IsBackground = true` and put an endless loop into the thread. Does the program end?</summary>


No: an ordinary thread holds the process.


</details>

## Beginner mistakes

- ❌ `.Result` and `.Wait()` in server code → ✅ `await`.
- ❌ `Task.Run(() => db.Load())` "to make it asynchronous" → ✅ `await db.LoadAsync()`.
- ❌ `lock (this)`, `lock (typeof(X))`, `lock ("string")` → ✅ a separate private field `Lock`.
- ❌ `await` inside `lock` (does not compile) → ✅ `SemaphoreSlim`.
- ❌ A long loop in `Task.Run` → ✅ `LongRunning` or a thread of its own.

## Summary

- The pool is a permanent crew with a queue; almost all code works in it.
- Waiting has to be done without a thread.
- Starvation: the queue grows, the processor is free.
- Shared data is under `lock` or goes through `Interlocked`.

**Next:** what `await` does to free the thread and then continue from the same place is in [module 08](../08-async-internals/overview.en.md).

## Related materials

- [How async works](../08-async-internals/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)

## Sources

- [The managed thread pool](https://learn.microsoft.com/dotnet/standard/threading/the-managed-thread-pool)
- [Debug ThreadPool starvation](https://learn.microsoft.com/dotnet/core/diagnostics/debug-threadpool-starvation)
- [Lock class](https://learn.microsoft.com/dotnet/api/system.threading.lock)
