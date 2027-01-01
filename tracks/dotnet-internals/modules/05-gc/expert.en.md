---
title: "05 · The garbage collector: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · The garbage collector: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## The steps of a collection

1. **A stop.** Threads reach a safe place and freeze.
2. **Mark**: a walk from the roots, the live ones are marked.
3. **Plan**: how much space is freed and whether compacting pays.
4. **Relocate and compact**, moving objects and correcting references, or **sweep**: the holes are written to a list of free space.
5. The threads go on.

In a collection of generation 0 walking generation 2 is not allowed: the whole gain would disappear. But an old object may refer to a young one:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

var cache = new Cache();
GC.Collect(); GC.Collect();
Console.WriteLine($"cache is in generation {GC.GetGeneration(cache)}");
WeakReference young = Put(cache);
GC.Collect(0);
Console.WriteLine($"a young object held only by an old one: alive {young.IsAlive}, generation {GC.GetGeneration(cache.Last!)}");

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference Put(Cache cache) { cache.Last = new byte[10]; return new WeakReference(cache.Last); }

class Cache { public byte[]? Last; }
```

```text
cache is in generation 2
a young object held only by an old one: alive True, generation 1
```

Every write of a reference to a field goes through a **write barrier**, a few instructions that mark a part of the old heap in the **card table**. A collection of the young looks only at the marked parts. The consequence: a mass change of references in old objects makes even young collections more expensive.

## Background collection

A full collection mostly goes **in the background** (background GC): the program works while the oldest generation is being marked, pauses are only at the beginning and at the end. Ordinary young collections are possible during it. A background one does not compact; when holes hinder or memory runs out, a full **blocking** one happens.

## Regions

Since .NET 7 the heap on 64-bit systems consists of regions (usually 4 MB each) and not of big segments. A region belongs to one generation as a whole and may change it without copying. Empty regions are returned to the system.

## When an object dies

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

Run();

[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization)]
static void Run()
{
    var file = new Handle();
    GC.Collect();
    GC.WaitForPendingFinalizers();
    Console.WriteLine("the method is still running");
}

class Handle { ~Handle() => Console.WriteLine("the finalizer has already run"); }
```

```text
the finalizer has already run
the method is still running
```

The finalizer ran **before the end of the method**: after its last use the variable `file` is not a root. If an object holds a native resource that is still being used, put `GC.KeepAlive(file)` at the end or, better, use a `SafeHandle`.

## Reference of settings

| `runtimeconfig.json` / variable | What it does |
|---|---|
| `System.GC.Server` / `DOTNET_gcServer` | the server mode |
| `System.GC.Concurrent` / `DOTNET_gcConcurrent` | background collection, on by default |
| `System.GC.HeapHardLimit` / `DOTNET_GCHeapHardLimit` | a heap limit; the variable takes a hexadecimal number |
| `System.GC.HeapHardLimitPercent` | a limit in percent |
| `System.GC.HeapCount` | the number of server heaps |
| `System.GC.ConserveMemory` | 0–9: compact more willingly |
| `System.GC.LOHThreshold` | the threshold of large objects |
| `System.GC.RetainVM` | do not return memory to the system |
| `DOTNET_GCgen0size` | the budget of generation 0 |

| `GCSettings.LatencyMode` | Meaning |
|---|---|
| `Interactive` | ordinary, background collection is on |
| `Batch` | without background: a higher throughput |
| `SustainedLowLatency` | avoid blocking full collections |
| `NoGCRegion` | a section without collections if the declared memory is enough |

`app.cs`:

```csharp
using System.Runtime;

bool started = GC.TryStartNoGCRegion(20_000_000);
int before = GC.CollectionCount(0);
for (var i = 0; i < 10_000; i++) _ = new byte[1000];
Console.WriteLine($"started {started}, collections inside: {GC.CollectionCount(0) - before}");
if (GCSettings.LatencyMode == GCLatencyMode.NoGCRegion) GC.EndNoGCRegion();
```

```text
started True, collections inside: 0
```

## Gotchas

- **`GC.GetTotalMemory(false)`** includes garbage. For a comparison call it with `true`.
- **The memory of a process** is not the heap: there is JIT code, stacks, native buffers.
- **Objects with a finalizer** live one collection longer, see [module 06](../06-memory-problems/overview.en.md).
- **Objects pinned through `fixed`** hinder compacting young regions; long pinning belongs in the POH.
- **Measuring allocations of a thread** does not see those of other threads: there is `GC.GetTotalAllocatedBytes`.
- **One big array of references** in generation 2 means a long marking even if it does not change.

## Interview questions

<details>
<summary>What are roots?</summary>


The places where the walk starts: the stack and registers, static fields, `GCHandle`, the finalization queue.


</details>

<details>
<summary>Why generations?</summary>


Most objects die young; only the new ones are worth checking often.


</details>

<details>
<summary>How does a collection of generation 0 learn about references from generation 2?</summary>


From the card table filled by the write barrier.


</details>

<details>
<summary>What is bad about big temporary arrays?</summary>


Only a full collection frees their space, and the heap gets fragmented.


</details>

<details>
<summary>How does the server mode differ from the workstation mode?</summary>


Several heaps and collection threads, big budgets: pauses are rarer and shorter, memory is higher.


</details>

<details>
<summary>Can there be a leak with a garbage collector?</summary>


Yes: an object is reachable but nobody needs it.


</details>

<details>
<summary>Will the collector collect a cycle of two objects?</summary>


Yes, if there is no path to them from the roots.


</details>

<details>
<summary>What does `GC.KeepAlive` do?</summary>


Nothing except that it counts as a use: the object is alive until this line.


</details>

<details>
<summary>A container was killed with code 137, there was no exception. Why?</summary>


The process went over the container's limit earlier than over the heap limit: native memory, stacks, a big share.


</details>

<details>
<summary>When is `GC.Collect` justified?</summary>


Almost never: in tests for leaks or once after unloading huge data.


</details>

## Code review checklist

- There is no `GC.Collect` in production code.
- Big buffers are taken from a pool and returned.
- Collections have a capacity when the size is known.
- Caches are limited in size.
- The mode and the heap limit match the container.
- Native resources are in a `SafeHandle`.

## Related materials

- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Memory and the garbage collector in C#](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Span and Memory](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [Book of the Runtime: garbage collection](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/garbage-collection.md)
- [Runtime configuration: garbage collector](https://learn.microsoft.com/dotnet/core/runtime-config/garbage-collector)
- [Latency modes](https://learn.microsoft.com/dotnet/standard/garbage-collection/latency)
