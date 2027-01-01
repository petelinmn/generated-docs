---
title: "06 · Memory problems: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Memory problems: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A finalizer: an object lives twice

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Report.Main = Environment.CurrentManagedThreadId;
WeakReference body = Create();
GC.Collect();
Console.WriteLine($"after the first collection: alive {body.IsAlive}");
GC.WaitForPendingFinalizers();
Console.WriteLine($"finalizer done: alive {body.IsAlive}");
GC.Collect();
Console.WriteLine($"after the second collection: alive {body.IsAlive}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Create() => new(new Report(), trackResurrection: true);

class Report
{
    public static int Main;
    ~Report() => Console.WriteLine($"  finalizer works on another thread: {Environment.CurrentManagedThreadId != Main}");
}
```

```text
  finalizer works on another thread: True
after the first collection: alive True
finalizer done: alive True
after the second collection: alive False
```

An object with a finalizer stands in a special queue. The first collection finds it unneeded but cannot throw it away: first the finalizer has to run. So the object **comes back to life** together with everything it refers to, moves to an older generation and disappears only at the next collection.

Finalizers are executed by **one thread** for the whole program. One slow finalizer delays the rest:

`app.cs`:

```csharp
for (var i = 0; i < 5; i++) _ = new Slow();
GC.Collect();
Thread.Sleep(700);
Console.WriteLine($"finalized after 700 ms: {Slow.Done} of 5");

class Slow
{
    public static int Done;
    ~Slow() { Thread.Sleep(300); Done++; }
}
```

```text
finalized after 700 ms: 2 of 5
```

If a finalizer waits for a lock nobody releases, the queue stands forever, and memory grows. In a dump it is visible by the command `finalizequeue`.

The rules:

- a finalizer is almost never written: there is `SafeHandle` for native resources;
- `Dispose` calls `GC.SuppressFinalize(this)`, then there is no second round;
- a finalizer must not access other objects with finalizers: the order is not defined.

## An array pool

`app.cs`:

```csharp
using System.Buffers;

Measure("new", () => { var buffer = new byte[100_000]; buffer[0] = 1; });
Measure("pool", () => { byte[] buffer = ArrayPool<byte>.Shared.Rent(100_000); try { buffer[0] = 1; } finally { ArrayPool<byte>.Shared.Return(buffer); } });
Measure("not returned", () => { byte[] buffer = ArrayPool<byte>.Shared.Rent(100_000); buffer[0] = 1; });
byte[] rented = ArrayPool<byte>.Shared.Rent(100_000);
Console.WriteLine($"asked for 100000, got {rented.Length}");

static void Measure(string title, Action action)
{
    action();
    long before = GC.GetAllocatedBytesForCurrentThread();
    int gen2 = GC.CollectionCount(2);
    for (var i = 0; i < 1000; i++) action();
    Console.WriteLine($"{title}: {(GC.GetAllocatedBytesForCurrentThread() - before) / 1000} bytes, gen2 collections {GC.CollectionCount(2) - gen2}");
}
```

```text
new: 100025 bytes, gen2 collections 31
pool: 0 bytes, gen2 collections 0
not returned: 131096 bytes, gen2 collections 41
asked for 100000, got 131072
```

- A new array of 100 KB goes to the LOH, hence dozens of full collections.
- The pool gave an array **bigger** than asked: 131,072. Work with `AsSpan(0, size)`.
- An array that is not returned is not a leak, the collector removes it, but there is no gain.

The danger of a pool is another one: to return an array and go on using it. Then two requests write to one buffer, and a customer sees someone else's order. After `Return` the reference is forgotten; for personal data use `clearArray: true`.

## Holes in the large object heap

`app.cs`:

```csharp
var buffers = new List<byte[]?>();
for (var i = 0; i < 2000; i++) buffers.Add(new byte[100_000]);
for (var i = 0; i < buffers.Count; i += 2) buffers[i] = null;        // every second one is free
Report("holes");
System.Runtime.GCSettings.LargeObjectHeapCompactionMode = System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;
Report("compacted");
GC.KeepAlive(buffers);

static void Report(string title)
{
    GC.Collect();
    var large = GC.GetGCMemoryInfo(GCKind.FullBlocking).GenerationInfo[3];
    Console.WriteLine($"{title}: LOH {large.SizeAfterBytes / 1_000_000} MB, holes {large.FragmentationAfterBytes / 1_000_000} MB");
}
```

```text
holes: LOH 199 MB, holes 99 MB
compacted: LOH 100 MB, holes 0 MB
```

100 MB are taken, and the heap is 200: there is free space but in pieces. If an array bigger than any hole is needed, the heap grows. Compacting is requested explicitly, once and in a quiet hour. It is better to cure the reason: a pool of equal buffers or pieces smaller than 85,000 bytes.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| an `HttpClient` for every request | ports and connections | `IHttpClientFactory` or one shared |
| a `DbContext` for the whole time of work | it tracks all the rows read | one per request |
| a Scoped service inside a Singleton | it lives forever | `IServiceScopeFactory` |
| an `async` method without a waiting limit | an unfinished task holds everything | a timeout |
| a `Timer` in a local variable | it either disappears or stays forever | a field and `Dispose` |

## Related materials

- [The garbage collector](../05-gc/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Delegates and events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Implement a Dispose method](https://learn.microsoft.com/dotnet/standard/garbage-collection/implementing-dispose)
- [ArrayPool](https://learn.microsoft.com/dotnet/api/system.buffers.arraypool-1)
- [The large object heap](https://learn.microsoft.com/dotnet/standard/garbage-collection/large-object-heap)
