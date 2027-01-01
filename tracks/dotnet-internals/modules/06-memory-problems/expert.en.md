---
title: "06 · Memory problems: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 06-memory-problems
part: 2
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Memory problems: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## Memory outside the heap

`app.cs`:

```csharp
using System.Runtime.InteropServices;

nint[] blocks = new nint[100];
long managed = GC.GetTotalMemory(true), process = Private();
for (var i = 0; i < blocks.Length; i++)
{
    blocks[i] = Marshal.AllocHGlobal(1024 * 1024);
    Marshal.WriteByte(blocks[i], 1);
}
Console.WriteLine($"managed heap: +{(GC.GetTotalMemory(true) - managed) / 1024 / 1024} MB");
Console.WriteLine($"process: +{(Private() - process) / 1024 / 1024 / 10 * 10} MB");
foreach (nint block in blocks) Marshal.FreeHGlobal(block);

static long Private() { using var me = System.Diagnostics.Process.GetCurrentProcess(); return me.PrivateMemorySize64; }
```

```text
managed heap: +0 MB
process: +90 MB
```

The heap did not grow, the process grew by 100 MB. The collector does not know about this memory and is in no hurry.

| Who takes it | How to see it |
|---|---|
| native libraries (pictures, cryptography, databases) | system tools, `GC.AddMemoryPressure` in wrappers |
| thread stacks | the number of threads |
| machine code and types | the growing number of assemblies in `dotnet-counters`, a dump: `dumpdomain` |
| buffers of sockets and files | the number of connections |
| the reserve of the heap itself | `TotalCommittedBytes` against `HeapSizeBytes` |

Growth of "code and types" without new versions of the program is a sign that types are created on the fly: `XmlSerializer` with an unusual constructor, `Regex` with `Compiled` in a loop, an `AssemblyLoadContext` for every request.

## Extending someone else's object

A dictionary "object → note" holds the objects. A **weak table** does not:

`app.cs`:

```csharp
using System.Runtime.CompilerServices;

var notes = new ConditionalWeakTable<Order, string>();
Add(notes);
GC.Collect();
Console.WriteLine($"notes left: {notes.Count()}");

[MethodImpl(MethodImplOptions.NoInlining)]
static void Add(ConditionalWeakTable<Order, string> notes)
{
    var order = new Order();
    notes.Add(order, "call before delivery");
    Console.WriteLine(notes.TryGetValue(order, out string? note) ? note : "no note");
}

class Order;
```

```text
call before delivery
notes left: 0
```

A record disappears together with its key even if the value refers to the key. An ordinary dictionary with `WeakReference` cannot achieve that.

## The order of analysis

1. **Confirm the growth:** the heap after full collections over several hours. Separately, the memory of the process.
2. **Two snapshots** of `dotnet-gcdump` with an interval under load. Compare: which type grew and roughly by how much per request.
3. **Your own type.** At the top there is always `String` and `Byte[]`; look for the first own or library type nearby.
4. **A dump and `gcroot`** for two or three instances: do the paths coincide?
5. **Fix and check the same way.** A test: create a thousand, let go, collect, compare.

| `dotnet-dump analyze` command | What it shows |
|---|---|
| `eeheap -gc` | generations and their size |
| `dumpheap -stat` | types by size |
| `dumpheap -mt <MT>` | objects of a type |
| `dumpobj <address>` | fields of an object |
| `gcroot <address>` | the path from a root |
| `finalizequeue` | the finalization queue |
| `dumpasync` | unfinished async methods |
| `gchandles` | pinned and strong handles |

## Gotchas

- **A closure holds everything.** Two lambdas of one method share one object with variables: the short one holds what the long one needs.
- **A string key** from a big text: `Substring` copies, `ReadOnlyMemory<char>` holds the whole original text.
- **`ThreadLocal` and `AsyncLocal`** live in pool threads and in the contexts of postponed work.
- **A Debug build** prolongs the life of variables until the end of a method: a leak test is run in Release.
- **`gcroot` found nothing**: the object is already garbage, it is just not collected yet. A dump makes no collection.

## Interview questions

<details>
<summary>What is a memory leak in .NET?</summary>


Objects are reachable but no longer needed.


</details>

<details>
<summary>Why is an event a reason of a leak?</summary>


The publisher refers to the subscriber through a delegate.


</details>

<details>
<summary>Why does an object with a finalizer live longer?</summary>


First it is brought back to life for the finalizer and is collected the next time.


</details>

<details>
<summary>Why `GC.SuppressFinalize` in `Dispose`?</summary>


The resource is already released; the object can be collected at the first attempt.


</details>

<details>
<summary>How does `dotnet-gcdump` differ from `dotnet-dump`?</summary>


The first keeps types and links and is small; the second keeps all memory with values.


</details>

<details>
<summary>The process takes 2 GB, the heap 300 MB. Where to look?</summary>


Native memory, threads, types created on the fly, the reserve of the heap.


</details>

<details>
<summary>What makes `ArrayPool.Return` dangerous?</summary>


The array may be given to another while you are using it.


</details>

<details>
<summary>How to check a leak with a test?</summary>


`WeakReference`, a collection, waiting for finalizers, `IsAlive == false`; creation is in a separate method.


</details>

<details>
<summary>What is `ConditionalWeakTable`?</summary>


A link "object — data" that does not hold the key.


</details>

<details>
<summary>Why does `String` at the top of the list say nothing?</summary>


Someone else holds the strings; the owner is needed.


</details>

## Code review checklist

- Every subscription to a long-lived publisher is removed.
- Caches have a limit and a lifetime.
- An `IDisposable` is in `using` or belongs to an owner with `Dispose`.
- There are no finalizers of your own.
- Pool arrays are returned once in `finally`.
- Services do not hold dependencies with a shorter lifetime.

## Related materials

- [The garbage collector](../05-gc/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Delegates and events](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [SOS debugging extension](https://learn.microsoft.com/dotnet/core/diagnostics/sos-debugging-extension)
- [ConditionalWeakTable](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.conditionalweaktable-2)
- [Weak references](https://learn.microsoft.com/dotnet/standard/garbage-collection/weak-references)
