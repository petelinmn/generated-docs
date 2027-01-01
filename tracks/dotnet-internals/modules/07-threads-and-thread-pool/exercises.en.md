---
title: "Exercises: 07 · Threads and the thread pool"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 07 · Threads and the thread pool

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Printing in its own thread

**Task:** print jobs are processed one at a time by a blocking driver. Write a handler that does not take the pool and ends correctly.

<details>
<summary>Hint</summary>


`BlockingCollection<T>` and `CompleteAdding`.


</details>

<details>
<summary>Solution</summary>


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

`worker.Join()` waits until the rest is processed. If more jobs come than the printer manages, set `boundedCapacity`: then `Add` slows the sender down.


</details>

## 2. Analyse an accident

**Task:** a service answers in 12 seconds, the processor is at 4%. `dotnet-stack` shows 180 threads in `ManualResetEventSlim.Wait` ← `Task.InternalWait` ← `Rates.Get`. What is written in `Rates.Get` and how to fix it if the interface method is synchronous?

<details>
<summary>Hint</summary>


Which C# construct becomes `InternalWait`?


</details>

<details>
<summary>Solution</summary>

It is `LoadAsync().Result` or `.Wait()`. Raise the whole path to `async`: `IRates.GetAsync`, the controller uses `await`. If the interface cannot be changed, the rate is loaded beforehand: a background service updates it once a minute, and `Get` returns the ready value from a field. Temporarily, a higher `SetMinThreads` to survive the sale.

</details>

## 3. A transfer between accounts

**Task:** `Transfer(Account from, Account to, decimal sum)` locks `from` and then `to`. Two opposite transfers hung. Fix it keeping a lock per account.

<details>
<summary>Hint</summary>


By which sign can any two accounts be ordered?


</details>

<details>
<summary>Solution</summary>

```csharp
static void Transfer(Account from, Account to, decimal sum)
{
    if (from.Id == to.Id) return;
    (Account first, Account second) = from.Id < to.Id ? (from, to) : (to, from);
    lock (first.Gate)
    lock (second.Gate)
    {
        from.Balance -= sum;
        to.Balance += sum;
    }
}
```

The number and not the direction of the transfer sets the order, so no circle arises.

</details>
