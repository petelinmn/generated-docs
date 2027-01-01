---
title: "07 · Threads and the thread pool: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Threads and the thread pool: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## Who sees a write

A write of one thread may be seen by another later or not at all.

`app.cs`:

```csharp
bool seen = Run(new Plain()), volatileSeen = Run(new WithVolatile());
Console.WriteLine($"plain field: {(seen ? "stopped" : "still running after a second")}");
Console.WriteLine($"volatile field: {(volatileSeen ? "stopped" : "still running after a second")}");

static bool Run(IWork work)
{
    var thread = new Thread(work.Loop) { IsBackground = true };
    thread.Start();
    Thread.Sleep(500);
    work.Stop();
    return thread.Join(1000);
}

interface IWork { void Loop(); void Stop(); }
sealed class Plain : IWork { private bool _stop; public void Loop() { while (!_stop) { } } public void Stop() => _stop = true; }
sealed class WithVolatile : IWork { private volatile bool _stop; public void Loop() { while (!_stop) { } } public void Stop() => _stop = true; }
```

```text
plain field: still running after a second
volatile field: stopped
```

In `Plain` the JIT noticed that the loop does not change the field, read it once and spins forever. Reading a `volatile` field has to go to memory every time.

| Means | What it promises |
|---|---|
| `volatile`, `Volatile.Read` | after this read the writes made before the paired `Volatile.Write` are visible |
| `Volatile.Write` | the previous writes are visible earlier than this one |
| `Interlocked.*` | indivisibility and a full barrier |
| `lock` | everything done under the lock is visible to the next one who enters |
| `Interlocked.MemoryBarrier` | a full barrier without data |

The rule is simple: unless the opposite is proved, use `lock`. `volatile` suits a flag and publishing a ready immutable object.

On x64 the processor itself keeps almost the whole order, on Arm64 it does not. A mistake that lived for years on x64 shows up after a move to Arm.

## How a lock works

1. **Without contention**: one atomic operation, dozens of cycles.
2. **Busy for a short time**: the thread spins in a loop hoping to wait it out.
3. **Busy for long**: the thread falls asleep in the kernel; waking up costs microseconds.

`Monitor` on an ordinary object writes to its header ([module 03](../03-type-system-and-layout/overview.en.md)); `Lock` keeps its state in its own fields. Both are **reentrant**: the owner can enter once more. `SemaphoreSlim` is not: a second entry of the same code hangs.

## Reference

| Setting | Variable | Meaning |
|---|---|---|
| `System.Threading.ThreadPool.MinThreads` | `DOTNET_ThreadPool_ForceMinWorkerThreads` | the minimum |
| `System.Threading.ThreadPool.MaxThreads` | `DOTNET_ThreadPool_ForceMaxWorkerThreads` | the maximum |
| `System.Threading.ThreadPool.UseWindowsThreadPool` | `DOTNET_ThreadPool_UseWindowsThreadPool` | the Windows pool instead of its own |

| Counter | What growth means |
|---|---|
| `ThreadPool.ThreadCount` | threads are lacking, someone waits |
| `ThreadPool.PendingWorkItemCount` | jobs are not keeping up |
| `Monitor.LockContentionCount` | contention for locks |
| `Timer.ActiveCount` | forgotten timers |

| Primitive | A thread waits | Possible with `await` |
|---|---|---|
| `Lock`, `Monitor` | yes | no |
| `SemaphoreSlim` | yes or no | `WaitAsync` |
| `ReaderWriterLockSlim` | yes | no |
| `Channel<T>` | no | yes |
| `Barrier`, `CountdownEvent` | yes | no |

## A thread of its own for constant work

`app.cs`:

```csharp
using System.Collections.Concurrent;
using System.Diagnostics;

using var queue = new BlockingCollection<int>();
var worker = new Thread(() => { foreach (int order in queue.GetConsumingEnumerable()) Thread.Sleep(20); }) { Name = "printer" };
worker.Start();
for (var i = 0; i < 10; i++) queue.Add(i);
long start = Stopwatch.GetTimestamp();
await Task.Run(() => { });
Console.WriteLine($"the pool is free: {Stopwatch.GetElapsedTime(start).TotalMilliseconds < 50}");
queue.CompleteAdding();
worker.Join();
Console.WriteLine($"left {queue.Count}");
```

```text
the pool is free: True
left 0
```

Printing goes on in a separate thread, and the pool is free. `GetConsumingEnumerable` sleeps while the queue is empty and ends after `CompleteAdding`. For asynchronous work `Channel<T>` and a `BackgroundService` are taken instead.

## Gotchas

- **`await` in a `LongRunning` thread** returns you to the pool at once: the separate thread ends at the first wait.
- **A continuation may run in someone else's thread**, the one that completed the task ([module 08](../08-async-internals/overview.en.md)).
- **`Thread.Abort` does not exist:** stopping is only by request, through a `CancellationToken`.
- **`lock` and `async void`**: an exception from the latter ends the process.
- **A timer** calls the method again even if the previous one is still running. `PeriodicTimer` does not.
- **Double checking** without `volatile` breaks; take `Lazy<T>`.

## Interview questions

<details>
<summary>What is pool starvation?</summary>


All threads are busy waiting, jobs pile up although the processor is free.


</details>

<details>
<summary>Why is `.Result` dangerous?</summary>


It holds a thread; with a synchronization context it may give a deadlock.


</details>

<details>
<summary>How does a `Task` differ from a `Thread`?</summary>


A task is a promise of a result and may not need a thread at all; a thread is an executor.


</details>

<details>
<summary>How many threads are in the pool?</summary>


The minimum is the number of cores, above it the pool decides itself.


</details>

<details>
<summary>In which order do tasks run?</summary>


It is not defined: the own queue from the end, the global one in order, others' by stealing.


</details>

<details>
<summary>Does `volatile` replace `lock`?</summary>


No: `count++` remains three steps.


</details>

<details>
<summary>How to avoid a deadlock?</summary>


One order of taking locks, fewer locks, nothing foreign under them.


</details>

<details>
<summary>Why is `await` in a `lock` not allowed?</summary>


Another thread may continue, and the owner has to release.


</details>

<details>
<summary>When is a thread of its own needed?</summary>


Constant blocking work, special requirements: a priority, STA, a stack size.


</details>

<details>
<summary>Why does a program work on x64 and fail on Arm64?</summary>


The memory order is weaker: a `Volatile` or a lock is missing.


</details>

## Code review checklist

- There is no `.Result`, `.Wait()`, `Thread.Sleep` in request code.
- There is no input-output and no foreign code under `lock`.
- The order of taking locks is one and is written down.
- The lock object is private, of type `Lock`.
- Parallel requests have a limit.
- Own threads have a name, `IsBackground` and `try/catch`.

## Related materials

- [How async works](../08-async-internals/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)

## Sources

- [.NET memory model](https://github.com/dotnet/runtime/blob/main/docs/design/specs/Memory-model.md)
- [Volatile](https://learn.microsoft.com/dotnet/api/system.threading.volatile)
- [Threading configuration](https://learn.microsoft.com/dotnet/core/runtime-config/threading)
