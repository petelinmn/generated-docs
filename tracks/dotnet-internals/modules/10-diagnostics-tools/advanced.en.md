---
title: "10 · Diagnostics tools: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 10 · Diagnostics tools: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Your own events

A metric says "how many", an event says "what exactly". An `EventSource` costs almost nothing until someone listens.

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics.Tracing;

for (var i = 1; i <= 3; i++)
{
    ShopEvents.Log.OrderCreated(1000 + i, 900 * i);
    Thread.Sleep(100);
}

[EventSource(Name = "Shop-Orders")]
sealed class ShopEvents : EventSource
{
    public static readonly ShopEvents Log = new();
    [Event(1, Level = EventLevel.Informational)]
    public void OrderCreated(int id, int total) => WriteEvent(1, id, total);
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet-trace collect --providers Shop-Orders --format NetTrace -o shop.nettrace -- dotnet out/app.dll | grep -iE "Shop-Orders|completed"
ls -la shop.nettrace | awk '{print ($5 > 1000 ? "the trace is written" : "empty")}'
```

```text
Shop-Orders                             0x0000000000000000  Informational(4)    --providers
Trace completed.
the trace is written
```

An event from business code lies on the same time scale as garbage collections and stacks: one sees what was going on during a slow order.

Useful sets for `dotnet-trace collect`:

| Key | What is inside |
|---|---|
| `--profile dotnet-sampled-thread-time` | stacks of all threads |
| `--profile gc-verbose` | collections and samples of allocations |
| `--profile gc-collect` | only collections, almost without a load |
| `--providers Name:mask:level` | any events |
| `-- dotnet app.dll` | begin from the start of the program |

## Listening from inside

The program itself can read the same runtime events:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics.Tracing;

using var listener = new RuntimeListener();
for (var i = 0; i < 3; i++) GC.Collect(i);
Thread.Sleep(200);

sealed class RuntimeListener : EventListener
{
    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "Microsoft-Windows-DotNETRuntime")
            EnableEvents(source, EventLevel.Informational, (EventKeywords)0x1);     // 0x1 = GC
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (e.EventName!.StartsWith("GCStart"))
            Console.WriteLine($"{e.EventName}: generation {e.Payload![1]}, reason {e.Payload[2]}");
    }
}
```

```text
GCStart_V2: generation 0, reason 1
GCStart_V2: generation 1, reason 1
GCStart_V2: generation 2, reason 1
```

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics.Tracing;

using var watch = new AllocationWatch();
for (var i = 0; i < 20_000; i++) _ = new byte[200];
for (var i = 0; i < 2_000; i++) _ = new string('x', 1000);
Thread.Sleep(300);
foreach (var (type, size) in watch.Sizes.OrderByDescending(pair => pair.Value).Take(2))
    Console.WriteLine($"{type}: about {Math.Round(size / 1_000_000.0)} MB");

sealed class AllocationWatch : EventListener
{
    public System.Collections.Concurrent.ConcurrentDictionary<string, long> Sizes { get; } = new();
    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "Microsoft-Windows-DotNETRuntime") EnableEvents(source, EventLevel.Verbose, (EventKeywords)0x1);
    }
    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (e.EventName!.StartsWith("GCAllocationTick"))
            Sizes.AddOrUpdate((string)e.Payload![5]!, Convert.ToInt64(e.Payload[3]), (_, sum) => sum + Convert.ToInt64(e.Payload[3]));
    }
}
```

```text
System.Byte[]: about 5 MB
System.String: about 4 MB
```

The event `GCAllocationTick` comes roughly for every 100 KB of allocations: it is a sample and not a full list, hence "about" in the text. This is a way to learn right in production which type is allocated most.

## Reading a dump

`app.cs`:

```csharp
#:property PublishAot=false
var gate = new SemaphoreSlim(0);
Task[] waiting = [.. Enumerable.Range(0, 3).Select(_ => Orders.Save(gate))];
Console.WriteLine($"ready {Environment.ProcessId}");
await Task.WhenAny(Task.WhenAll(waiting), Task.Delay(20_000));

static class Orders
{
    public static async Task Save(SemaphoreSlim gate)
    {
        await gate.WaitAsync();
        Console.WriteLine("saved");
    }
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt 2>&1 & echo $! > job.txt
sleep 3
dotnet-dump collect -p $(grep -oE '[0-9]+' log.txt) --type Heap -o app.dmp > dump.txt
dotnet-dump analyze app.dmp -c "dumpasync" -c exit | grep -v '^$' | tail -12 | cut -c1-120
dotnet-dump analyze app.dmp -c "eeheap -gc" -c exit | grep -E "GC Heap Size|GC Allocated" | cut -c1-80
kill $(cat job.txt)
```

```text
STACK 3
00000225a2096318 00007ffb70997dc0 ( ) System.Threading.SemaphoreSlim+TaskNode
  00000225a2096370 00007ffb7099fd90 (0) Orders+<Save>d__0
    00000225a2097038 00007ffb709c5478 ( ) System.Threading.Tasks.Task+WhenAllPromise
      00000225a2098868 00007ffb709cf648 ( ) System.Threading.Tasks.Task+TwoTaskWhenAnyPromise<System.Threading.Tasks.Tas
        00000225a20988c0 00007ffb709cfc80 (0) Program+<<Main>$>d__0
          00000225a2098940 00007ffb709d0928 () System.Threading.Tasks.Task+SetOnInvokeMres
STACK 4
00000225a2097098 00007ffb709c5a58 ( ) System.Threading.Tasks.Task+DelayPromise
  00000225a2098868 00007ffb709cf648 ( ) System.Threading.Tasks.Task+TwoTaskWhenAnyPromise<System.Threading.Tasks.Task>
    00000225a20988c0 00007ffb709cfc80 (0) Program+<<Main>$>d__0
      00000225a2098940 00007ffb709d0928 () System.Threading.Tasks.Task+SetOnInvokeMres
GC Allocated Heap Size:    Size: 0xa80b0 (688304) bytes.
```

`dumpasync` shows what thread stacks do not have: the methods that are **waiting**. We read: `Save` waits for a semaphore, `WhenAll` waits for it, the main method waits for that. There is not a single thread in it.

| Command | Question |
|---|---|
| `clrthreads`, `clrstack -all` | what threads are doing |
| `pe` | which exception |
| `syncblk` | who holds a `lock` on an object |
| `dumpasync` | which async methods have not ended |
| `eeheap -gc`, `dumpheap -stat` | what the heap is filled with |

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a trace of an hour | gigabytes | 10–30 seconds at the right moment |
| a tag with a customer number in a metric | millions of series | a tag with few values |
| a dump from another runtime version | unreadable | the same SDK, `setsymbolserver` |
| two snapshots without a load between them | no difference | load between the snapshots |
| comparing with "the usual" from memory | arguing about numbers | keep charts for weeks |

## Related materials

- [Memory problems](../06-memory-problems/overview.en.md)
- [Investigations](../12-investigations/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [EventPipe](https://learn.microsoft.com/dotnet/core/diagnostics/eventpipe)
- [Getting started with EventSource](https://learn.microsoft.com/dotnet/core/diagnostics/eventsource-getting-started)
- [dotnet-dump](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-dump)
