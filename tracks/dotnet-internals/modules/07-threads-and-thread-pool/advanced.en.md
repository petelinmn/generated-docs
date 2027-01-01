---
title: "07 · Threads and the thread pool: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 07 · Threads and the thread pool: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Queues of the pool

The pool has one global queue and a small one of its own for every thread.

`app.cs`:

```csharp
ThreadPool.SetMinThreads(1, 1);
ThreadPool.SetMaxThreads(1, 1);
using var done = new CountdownEvent(6);
ThreadPool.QueueUserWorkItem(_ =>
{
    for (var i = 1; i <= 3; i++) { int n = i; ThreadPool.QueueUserWorkItem(_ => Say($"global {n}"), null); }
    for (var i = 1; i <= 3; i++) { int n = i; ThreadPool.QueueUserWorkItem<object?>(_ => Say($"local {n}"), null, preferLocal: true); }
});
done.Wait();

void Say(string text) { Console.WriteLine(text); done.Signal(); }
```

```text
local 3
local 2
local 1
global 1
global 2
global 3
```

- A thread takes jobs from **its own** queue from the end: the last one put is most likely still in the processor cache.
- From the **global** one, in order.
- Without its own and global jobs a thread **steals** from the start of someone else's queue.

`Task.Run` inside a pool task puts into the thread's own queue, from outside into the global one. Hence the rule: the order of running tasks is not defined and cannot be relied on.

## How many threads

Up to the minimum, threads are created at once. Above it an algorithm decides: it tries to add or remove a thread and looks whether the speed grew (hill climbing). If everybody stands, one is added every half a second. When a thread waits for a task (`.Result`, `.Wait`), the pool sees it and adds faster; it does not know about `Thread.Sleep` and a blocking driver.

## A deadlock

One operation takes the stock and then the money; another one the other way round.

`app.cs`:

```csharp
#:property PublishAot=false
Lock stock = new(), money = new();
var first = new Thread(Reserve) { Name = "reserve" };
var second = new Thread(Refund) { Name = "refund" };
first.Start(); second.Start();
Console.WriteLine($"ready {Environment.ProcessId}");
if (!first.Join(TimeSpan.FromSeconds(20))) Environment.Exit(1);

void Reserve() { lock (stock) { Thread.Sleep(100); lock (money) { } } }
void Refund() { lock (money) { Thread.Sleep(100); lock (stock) { } } }
```

The program is silent. `dotnet-stack` takes the stacks of the threads:

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt &
until grep -q ready log.txt; do sleep 0.3; done
sleep 1
dotnet-stack report -p $(grep -oE '[0-9]+' log.txt) | grep -B8 -E 'Reserve|Refund' | sed 's/^ *//' | cut -c1-110
kill %1
```

```text
Thread (0x9458):
[Native Frames]
System.Private.CoreLib!System.Threading.WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i
System.Private.CoreLib!System.Threading.WaitHandle.WaitOneNoCheck(int32,bool,class System.Object,value class W
System.Private.CoreLib!System.Threading.Lock.TryEnterSlow(int32,int32)
System.Private.CoreLib!System.Threading.Lock.EnterAndGetCurrentThreadId()
System.Private.CoreLib!System.Threading.Lock.EnterScope()
app!Program+<>c__DisplayClass0_0.<<Main>$>g__Reserve|0()
--

Thread (0x9500):
[Native Frames]
System.Private.CoreLib!System.Threading.WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i
System.Private.CoreLib!System.Threading.WaitHandle.WaitOneNoCheck(int32,bool,class System.Object,value class W
System.Private.CoreLib!System.Threading.Lock.TryEnterSlow(int32,int32)
System.Private.CoreLib!System.Threading.Lock.EnterAndGetCurrentThreadId()
System.Private.CoreLib!System.Threading.Lock.EnterScope()
app!Program+<>c__DisplayClass0_0.<<Main>$>g__Refund|1()
```

We read: `Reserve` stands in `Lock.EnterScope`, and so does `Refund`. Both wait for the second lock and hold the first.

Fixes in the order of preference:

1. one lock instead of two;
2. **always one order**: first the stock, then the money;
3. `TryEnter` with a waiting time and a retry;
4. no foreign code and events under a lock.

## Data of a thread

`app.cs`:

```csharp
var number = new ThreadLocal<int>(() => 0, trackAllValues: true);
Parallel.For(0, 1000, new ParallelOptions { MaxDegreeOfParallelism = 4 }, _ => number.Value++);
Console.WriteLine($"sum of own counters: {number.Values.Sum()}");

Cart.Current = "anna";
await Task.Run(() => Console.WriteLine($"another thread sees: {Cart.Current ?? "nothing"}"));

static class Cart { [ThreadStatic] public static string? Current; }
```

```text
sum of own counters: 1000
another thread sees: nothing
```

`ThreadLocal<T>` gives every thread a counter of its own: no locks, the sum at the end. But "data of a request" must not be kept in `[ThreadStatic]`: after `await` another thread continues the request, and this one takes someone else's. For a request there is [`AsyncLocal`](../08-async-internals/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `SetMinThreads(1000)` forever | a thousand threads, switches | temporarily, while blocking is being removed |
| `Parallel.ForEach` with an `async` lambda | does not wait for the end | `Parallel.ForEachAsync` |
| a lock for the time of a network request | everybody waits for the network | copy the data, leave, then request |
| `ConcurrentDictionary` and "check, then add" | a race between the steps | `GetOrAdd`, `AddOrUpdate` |
| an exception in your own thread | ends the process | `try/catch` inside |

## Related materials

- [How async works](../08-async-internals/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Synchronization primitives](../../../csharp/modules/18a-synchronization-primitives/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
- [Concurrency in Go](../../../go-concurrency/overview.en.md)

## Sources

- [Debug a deadlock](https://learn.microsoft.com/dotnet/core/diagnostics/debug-deadlock)
- [dotnet-stack](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-stack)
- [Threading configuration](https://learn.microsoft.com/dotnet/core/runtime-config/threading)
