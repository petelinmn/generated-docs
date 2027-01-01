---
title: "10 · Diagnostics tools"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 10-diagnostics-tools
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 10 · Diagnostics tools

🌐 [Русский](overview.ru.md) · **English**

> The runtime tells about itself: metrics, events, stacks, memory. Nothing has to be added to a program; one has to know which tool answers which question.

## In brief

The module is about the `dotnet-*` set: counters, traces, stacks, heap snapshots and dumps, and about using them in a container.

## Key ideas

- The tools connect to a running program through a diagnostic channel; no restart is needed.
- From cheap to expensive: counters → stacks → a trace → a heap snapshot → a dump.
- Counters answer "what is wrong", a trace "where the time goes", a dump "what is in memory".
- Your own metrics and events are visible with the same tools.

## Minimal example

The program being watched:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Runtime.CompilerServices;

Console.WriteLine($"ready {Environment.ProcessId}");
var meter = new Meter("Shop.Orders");
Counter<int> orders = meter.CreateCounter<int>("shop.orders.created");
var time = Stopwatch.StartNew();
while (time.Elapsed < TimeSpan.FromSeconds(30))
{
    Shop.Price(1001);
    Shop.Report();
    orders.Add(1);
}

static class Shop
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static double Price(int id)
    {
        double price = 0;
        for (var i = 1; i < 200_000; i++) price += Math.Sqrt(id * i);
        return price;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string Report() => string.Join(",", Enumerable.Range(0, 2000));
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll > log.txt 2>&1 & echo $! > job.txt
sleep 2
cat log.txt
```

```text
ready 33656
```

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-counters collect -p $pid --counters "System.Runtime,Shop.Orders" --duration 00:00:05 --format csv -o counters.csv > log1.txt
grep -E 'orders|total_allocated|collections.*gen0|user' counters.csv | tail -4 | cut -d, -f3-
```

```text
dotnet.gc.heap.total_allocated (By / 1 sec),Rate,35241544
dotnet.gc.collections ({collection} / 1 sec)[gc.heap.generation=gen0],Rate,3
dotnet.process.cpu.time (s / 1 sec)[cpu.mode=user],Rate,0.96875
shop.orders.created (Count / 1 sec),Rate,1974
```

In a second: 1 processor is busy, 36 MB of allocations, 2000 orders. The last line is a metric of the program itself.

## When to use it and when not

| Question | Tool |
|---|---|
| is everything all right | `dotnet-counters`, [metrics in an observability system](../../../observability/overview.en.md) |
| what the processor is spent on | `dotnet-trace` |
| why it hung | `dotnet-stack` |
| what takes memory | `dotnet-gcdump`, `dotnet-dump` |
| compare two algorithms | not here: BenchmarkDotNet |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | which tool answers which question |
| [2. Advanced](advanced.en.md) | traces, your own events and metrics, reading a dump |
| [3. Expert](expert.en.md) | the diagnostic port, containers, `dotnet-monitor`, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 10-diagnostics-tools level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 10-diagnostics-tools level 6` |

## Related materials

- [Memory problems](../06-memory-problems/overview.en.md)
- [Investigations](../12-investigations/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
