---
title: "06 · Memory problems: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Memory problems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the garbage collector](../05-gc/overview.en.md), [events in C#](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md) · **Time:** ~1 h

## What this module is about

The order service is restarted every two days: memory reaches the limit. The collector works, nobody forgot to "free" a `new`. What piles up then? After the module the reader can:

- name the usual reasons of leaks and fix them;
- tell a leak from normal work;
- take a heap snapshot and find who holds the objects.

## Model: a cloakroom with tags

A cloakroom attendant frees a place when the tag is returned. If a visitor went home with the tag in a pocket, the coat hangs there. The attendant is not to blame: the tag exists, so the coat is needed. One has to look not for the coat but for the pocket with the tag.

A tag is a reference. The most forgetful pockets live long: static fields, services for the whole time of work, events.

```mermaid
flowchart LR
  R["a static field<br/>or a service"] --> E["the Changed event"]
  E --> D["a list of delegates"]
  D --> P["a closed page"]
  P --> B["a picture of 50 KB"]
```

## The first reason: events

Let us look at the [example from the overview](overview.en.md). `prices.Changed += Refresh` writes a delegate to the list of the event, and the delegate has a reference to the page. The direction is unexpected: **the publisher holds the subscriber**. If the publisher lives long, all the subscribers live too.

The fix is to unsubscribe in `Dispose`. A lambda cannot be unsubscribed unless it is kept in a field: `-= () => …` creates a new delegate.

If the publisher and the subscriber die together (a button and its window), unsubscribing is not needed.

## The second reason: a cache without a limit

This is a service whose cache key never repeats:

`app.cs`:

```csharp
#:property PublishAot=false
var cache = new Dictionary<string, Order>();
for (var i = 0; i < 200_000; i++)
    cache[$"order-{i}-{DateTime.UtcNow.Ticks}"] = new Order(i, new byte[100]);      // the key never repeats
Console.WriteLine($"ready {Environment.ProcessId}");
Thread.Sleep(TimeSpan.FromSeconds(60));
GC.KeepAlive(cache);

record Order(int Number, byte[] Data);
```

Such a dictionary is not a cache but a warehouse. A limit is set by number, size or time: `MemoryCache` with `SizeLimit` and a lifetime.

## The third reason: a forgotten registration

Cancellation of a request, a timer, a subscription to a stream of events are all registrations with someone who lives longer.

`app.cs`:

```csharp
using var stop = new CancellationTokenSource();
Console.WriteLine($"before: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: false);
Console.WriteLine($"without Dispose: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) Handle(stop.Token, dispose: true);
Console.WriteLine($"with Dispose: {Megabytes()} MB");

static void Handle(CancellationToken stop, bool dispose)
{
    var buffer = new byte[50_000];
    CancellationTokenRegistration registration = stop.Register(() => buffer[0] = 0);
    if (dispose) registration.Dispose();
}
static long Megabytes() => GC.GetTotalMemory(true) / 1024 / 1024;
```

```text
before: 0 MB
without Dispose: 47 MB
with Dispose: 47 MB
```

`using` for a `CancellationTokenRegistration`, a `Timer`, the `IDisposable` from `Subscribe` solves the question.

## Looking for the culprit

Let us start the program with the bad cache. It prints the process number and waits.

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt 2>&1 & echo $! > job.txt
sleep 4 && cat log.txt
```

```text
ready 7216
```

**Step 1. A heap snapshot.** `dotnet-gcdump` asks the runtime to make a full collection and to write how many objects of which kind there are. The tools are installed by `dotnet tool install -g dotnet-gcdump` (and `dotnet-dump`).

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-gcdump collect -p $pid -o heap.gcdump > gcdump.txt
dotnet-gcdump report heap.gcdump | head -7
```

```text
     57,123,244  GC Heap bytes
        603,626  GC Heap objects

   Object Bytes     Count  Type
      7,786,800         1  Entry<System.String,Order>[] (Bytes > 1M)  [System.Private.CoreLib.dll]
      1,297,820         1  System.Int32[] (Bytes > 1M)  [System.Private.CoreLib.dll]
         22,088         1  Entry<System.Int32,System.Diagnostics.Tracing.EventSource+EventMetadata>[] (Bytes > 10K)  [System.Private.CoreLib.dll]
```

The array of dictionary entries takes the most space: the first hint.

**Step 2. How many of what.** A dump is a copy of the memory of a process; it can be studied without the process itself.

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-dump collect -p $pid --type Heap -o app.dmp > dump.txt
dotnet-dump analyze app.dmp -c "dumpheap -stat -type Order" -c exit | tail -5
```

```text
          MT   Count TotalSize Class Name
7ffb7092d100       1        80 System.Collections.Generic.Dictionary<System.String, Order>
7ffb7092cf70 200,000 6,400,000 Order
7ffb70954390       1 7,786,800 System.Collections.Generic.Dictionary<System.String, Order>+Entry[]
Total 200,002 objects, 14,186,880 bytes
```

200,000 orders. Should there be so many? No: not a single request is running now.

**Step 3. Who holds them.** Take the address of any order and ask for the path from a root.

```bash
address=$(dotnet-dump analyze app.dmp -c "dumpheap -type Order -short" -c exit | grep -oE '^[0-9a-f]{12,16}' | sed -n 100p)
dotnet-dump analyze app.dmp -c "gcroot $address" -c exit | tail -9
kill $(cat job.txt)
```

```text
Thread bafc:
    8322f7ddf0 7ffb7077440d Program.<Main>$(System.String[])
        rdi:
          -> 021a54895848     System.Collections.Generic.Dictionary<System.String, Order>
          -> 021a5538fb68     System.Collections.Generic.Dictionary<System.String, Order>+Entry[]
          -> 021a54408150     Order

Found 1 unique roots.
```

Read from bottom to top: the order ← the array of entries ← the dictionary ← a variable in `Main`. The pocket with the tag is found.

> ⚠️ A dump contains data from memory: passwords, orders, addresses. Keep it as a secret. Taking a dump stops the process for seconds.

## A leak or not

Look at the heap **after a full collection**: if the lowest point of the "saw" rises hour after hour, it is a leak. If it stays in place, it is normal, whatever the task manager shows.

## When to use

| Tool | What it gives | When |
|---|---|---|
| `dotnet-counters` | the heap size over time | to see whether it grows |
| `dotnet-gcdump` | types and counts, a small file | the first snapshot; compare two |
| `dotnet-dump` | all the contents, `gcroot` | to find who holds |
| Visual Studio, dotMemory | the same with a graph | on the developer's machine |

**Does not fit:** a dump in production under load without a warning.

## Try it yourself

<details>
<summary>Make `PriceList` a local variable that is no longer used after the loop. Do the pages stay?</summary>


No: the publisher is unreachable, and the whole list with it.


</details>

<details>
<summary>Replace the key with `$"order-{i % 100}"`. How many orders stay?</summary>


A hundred: new values push out the old ones.


</details>

## Beginner mistakes

- ❌ Considering a big process memory a leak → ✅ compare the heap after full collections.
- ❌ Unsubscribing a lambda `-= x => …` → ✅ a method or a field with the delegate.
- ❌ `static List<T>` "for history" → ✅ a limited queue.
- ❌ Curing with a restart → ✅ a snapshot before the restart: after it the evidence disappears.

## Summary

- A leak is a superfluous reference from someone who lives longer.
- Events, caches and registrations are checked first.
- A snapshot says "what", `gcroot` says "who holds".
- A leak is visible by the heap after a full collection.

**Next:** answers may be slow without a lack of memory too: the program lacks threads, see [module 07](../07-threads-and-thread-pool/overview.en.md).

## Related materials

- [The garbage collector](../05-gc/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Delegates and events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Debug a memory leak](https://learn.microsoft.com/dotnet/core/diagnostics/debug-memory-leak)
- [dotnet-gcdump](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-gcdump)
- [dotnet-dump](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-dump)
