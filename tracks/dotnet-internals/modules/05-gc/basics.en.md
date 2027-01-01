---
title: "05 · The garbage collector: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · The garbage collector: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [types in memory](../03-type-system-and-layout/overview.en.md), [memory and the GC in C#](../../../csharp/modules/12-memory-and-gc/overview.en.md) · **Time:** ~1 h

## What this module is about

Once every few seconds the order service answers 80 ms longer than usual. The garbage collector was working at that time. It cannot be turned off, but one can understand what it charges for. After the module the reader can:

- explain which object the collector considers alive;
- say what happens to an object from generation 0 to 2;
- see how many collections there were and how long the pauses took.

## Model: a desk and an archive

Papers pile up on a desk. When the desk is full, you do not sort the garbage. You take the needed sheets, put them on a shelf and sweep away the rest at once. The shelf fills more slowly and is sorted more rarely. Behind the shelf is an archive: what survived two cleanings goes there, and sorting it takes long.

```mermaid
flowchart LR
  N["new"] --> G0["generation 0<br/>the desk"]
  G0 -->|"survived a collection"| G1["generation 1<br/>the shelf"]
  G1 -->|"survived one more"| G2["generation 2<br/>the archive"]
  G0 -->|"not needed"| X["space is free"]
  G1 --> X
  G2 --> X
```

It rests on a simple observation: most objects are needed for fractions of a second, such as a response string, a list of items, a temporary array. They die on the desk.

## Generations

`app.cs`:

```csharp
var order = new Order(1001);
Console.WriteLine($"new order: generation {GC.GetGeneration(order)}");
GC.Collect();
Console.WriteLine($"after one collection: {GC.GetGeneration(order)}");
GC.Collect();
Console.WriteLine($"after two: {GC.GetGeneration(order)}");
GC.Collect();
Console.WriteLine($"after three: {GC.GetGeneration(order)}");
Console.WriteLine(order);

record Order(int Number);
```

```text
new order: generation 0
after one collection: 1
after two: 2
after three: 2
Order { Number = 1001 }
```

The object does not change, only its "age" does. There is nowhere to go after the second generation.

| Collection | What it checks | How often |
|---|---|---|
| generation 0 | only new objects | often, fractions of a millisecond |
| generation 1 | 0 and 1 | more rarely |
| generation 2, full | the whole heap | rarely, the longest |

## Who is considered alive

The collector starts from the **roots**: local variables of running methods, static fields, references from native code. From them it follows the references. What it reached is alive.

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

WeakReference lost = Create(out Order kept);
GC.Collect();
Console.WriteLine($"without references: alive {lost.IsAlive}");
Console.WriteLine($"cycle of two objects: alive {Cycle().IsAlive}");
Console.WriteLine(kept.Number);

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Create(out Order kept)
{
    kept = new Order { Number = 1 };
    return new WeakReference(new Order { Number = 2 });
}

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Cycle()
{
    WeakReference first = Make();
    GC.Collect();
    return first;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference Make()
    {
        var a = new Order { Number = 3 };
        a.Linked = new Order { Number = 4, Linked = a };
        return new WeakReference(a);
    }
}

class Order { public int Number; public Order? Linked; }
```

```text
without references: alive False
cycle of two objects: alive False
1
```

- The object without references disappeared.
- Two objects referring **to each other** disappeared too: there is no path to them from the roots. In languages with reference counting such a pair would stay forever.

`WeakReference` is a weak reference: it allows looking at an object but does not hold it.

## What we pay for

Let us return to the [example from the overview](overview.en.md). Compare the second part of the output.

- **Short-lived:** only collections of generation 0. Each found an almost empty desk.
- **Kept in a list:** at every collection data moved to the shelf and then to the archive. The pauses grew dozens of times.

The conclusion: **allocating is cheap, keeping is expensive**. The worst are "middle-aged" objects: they live until generation 2 and become unneeded at once.

## How much it cost

`GC.CollectionCount(n)` is the number of collections of generation `n` and higher, `GC.GetTotalPauseDuration()` is the sum of pauses since the start. From outside `dotnet-counters` shows the same, see [module 10](../10-diagnostics-tools/overview.en.md).

Pauses up to 5% of the time usually go unnoticed. More than 10% is a reason to look for the cause.

## When to use

| A way to lower the load | When it fits | What we pay with |
|---|---|---|
| do not allocate: `Span<T>`, `StringBuilder` | a hot path | more complex code |
| an [array pool](../06-memory-problems/overview.en.md) | big temporary buffers | they have to be returned |
| structs instead of classes | small data in arrays | copying |
| a smaller cache with a limit | many live objects | misses |
| another collector mode | after everything else | memory |

There is **no need** to fight for every allocation in code that runs once a minute.

## Try it yourself

<details>
<summary>Replace the array `new byte[1000]` with `new byte[100_000]`. What changes for the short-lived?</summary>


Collections of generation 2 appear: such arrays go to the large object heap, and it is checked only in a full collection.


</details>

<details>
<summary>In the first example remove the last line with `order`. Which generation does the third line show?</summary>


The output does not change: the variable is still needed in `GC.GetGeneration(order)`. But after the last use the object is considered unneeded even if the method is still working.


</details>

<details>
<summary>Call `GC.Collect()` before every allocation. Does it get better?</summary>


Much worse: a full collection thousands of times, and everything alive gets to generation 2 at once.


</details>

## Beginner mistakes

- ❌ `GC.Collect()` after every operation → ✅ the collector itself knows when it pays.
- ❌ `x = null` at the end of a method → ✅ not needed, the variable no longer holds the object anyway.
- ❌ "Memory was not returned to the system, so it is a leak" → ✅ the runtime keeps a reserve.
- ❌ A finalizer "for cleaning" → ✅ `IDisposable`; a finalizer prolongs the life of an object.

## Summary

- Alive is what can be reached from the roots.
- The young are checked often and cheaply, the old rarely and expensively.
- We pay for survivors and not for what is thrown away.
- The number of collections and the pauses can be learned from the program.

**Next:** what to do if memory grows and does not come back is in [module 06](../06-memory-problems/overview.en.md).

## Related materials

- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Memory and the garbage collector in C#](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Span and Memory](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [Fundamentals of garbage collection](https://learn.microsoft.com/dotnet/standard/garbage-collection/fundamentals)
- [GC.CollectionCount](https://learn.microsoft.com/dotnet/api/system.gc.collectioncount)
- [Garbage collection and performance](https://learn.microsoft.com/dotnet/standard/garbage-collection/performance)
