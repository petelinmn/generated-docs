---
title: "05 · The garbage collector"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 05-gc
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · The garbage collector

🌐 [Русский](overview.ru.md) · **English**

> The collector does not look for garbage. It looks for what is alive and considers everything else free space. That is why a thousand abandoned objects cost almost nothing and a thousand kept ones cost a lot.

## In brief

The module is about when garbage collection starts, what a pause depends on and which settings really change things.

## Key ideas

- Alive is what can be reached from the **roots**: variables, static fields.
- The heap is divided into **generations**: most objects die young, and mostly the young are checked.
- The price of a collection is in the survivors: they have to be walked and moved.
- Large objects (from 85,000 bytes) live separately and are collected rarely.
- There are two modes: for a workstation and for a server.

## Minimal example

`app.cs`:

```csharp
Run("short-lived", keep: false);
Run("kept in a list", keep: true);

static void Run(string title, bool keep)
{
    GC.Collect();
    var list = new List<byte[]>();
    int[] before = [GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2)];
    TimeSpan pause = GC.GetTotalPauseDuration();
    for (var i = 0; i < 300_000; i++)
    {
        var buffer = new byte[1000];
        if (keep) list.Add(buffer);
    }
    TimeSpan total = GC.GetTotalPauseDuration() - pause;
    Console.WriteLine($"{title}: gen0 {GC.CollectionCount(0) - before[0]}, gen1 {GC.CollectionCount(1) - before[1]}, " +
                      $"gen2 {GC.CollectionCount(2) - before[2]}, pauses {total.TotalMilliseconds:0} ms");
    GC.KeepAlive(list);
}
```

```text
short-lived: gen0 24, gen1 0, gen2 0, pauses 1 ms
kept in a list: gen0 28, gen1 27, gen2 4, pauses 69 ms
```

The allocation is the same, 300 MB each. Abandoned arrays cost a couple of milliseconds of pauses, kept ones dozens of times more.

## When to use it and when not

| Situation | What to do |
|---|---|
| an ordinary service | the default settings |
| long pauses | allocate less and keep nothing superfluous; then modes |
| a container with a memory limit | check whether the runtime sees the limit |
| `GC.Collect()` "just in case" | not needed |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | generations, roots, the price of a collection |
| [2. Advanced](advanced.en.md) | LOH and POH, the server mode, a memory limit in a container |
| [3. Expert](expert.en.md) | card tables, regions, background collection, settings, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 05-gc level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 05-gc level 6` |

## Related materials

- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Memory and the garbage collector in C#](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Span and Memory](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
- [07 · Allocators (Rust systems)](../../../rust-systems/modules/07-allocators/overview.en.md)
