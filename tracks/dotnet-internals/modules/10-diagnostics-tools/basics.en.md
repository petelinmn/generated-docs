---
title: "10 · Diagnostics tools: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 10 · Diagnostics tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the garbage collector](../05-gc/overview.en.md), [the thread pool](../07-threads-and-thread-pool/overview.en.md) · **Time:** ~50 min

## What this module is about

The order service in production became slow. A debugger cannot be attached there, the code cannot be rewritten. But the .NET runtime can answer questions from outside. After the module the reader can:

- choose a tool by the question;
- read counters and a trace report;
- do no harm to a running program.

## Model: a visit to a doctor

First the temperature and the pressure are measured: fast, cheap, harmless. If something is wrong, a cardiogram is made, a record of several seconds. And only then a scan for which one has to freeze. Nobody begins with an operation.

```mermaid
flowchart LR
  A["counters<br/>what is wrong?"] --> B["stacks<br/>where do threads stand?"]
  A --> C["a trace<br/>where is the time?"]
  A --> D["a heap snapshot<br/>which objects?"]
  D --> E["a dump<br/>what is inside, who holds?"]
```

## Installation

```text
dotnet tool install -g dotnet-counters
dotnet tool install -g dotnet-trace
dotnet tool install -g dotnet-stack
dotnet tool install -g dotnet-gcdump
dotnet tool install -g dotnet-dump
```

`dotnet-counters ps` shows the .NET programs one can connect to and their numbers. A tool has to run as the same user as the program.

## The temperature: counters

In the [example from the overview](overview.en.md) the counters are written to a file. For watching live there is `dotnet-counters monitor -p <number>`: the table is updated once a second.

| Counter | What to look at |
|---|---|
| `dotnet.process.cpu.time` | 1.0 = one core is fully busy |
| `dotnet.gc.heap.total_allocated` | hundreds of MB/s mean much garbage |
| `dotnet.gc.collections`, `gen2` | frequent full collections |
| `dotnet.gc.pause.time` | the share of time in pauses |
| `dotnet.thread_pool.queue.length` | above zero for long means [starvation](../07-threads-and-thread-pool/overview.en.md) |
| `dotnet.thread_pool.thread.count` | grows without stopping: someone is waiting |
| `dotnet.exceptions` | thousands mean hidden errors |
| `dotnet.monitor.lock_contentions` | contention for locks |

The program's own metric `shop.orders.created` is declared in two lines through `Meter` and is visible next to the system ones. It answers the main question: does the **business** work and not the process.

## The cardiogram: a trace

```bash
pid=$(grep -oE '[0-9]+' log.txt)
dotnet-trace collect -p $pid --duration 00:00:05 -o cpu.nettrace > log2.txt
dotnet-trace report cpu.nettrace topN -n 5 | cut -c1-110
kill $(cat job.txt)
```

```text
Top 5 Functions (Exclusive)                                                  Inclusive           Exclusive
1. WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i    50%                 50%
2. app!Shop.Price(int32)                                                     44.91%              44.91%
3. SpanHelpers.MemmoveNative(unsigned int8&,unsigned int8&,unsigned int)     4.4%                4.4%
4. DefaultInterpolatedStringHandler.AppendFormatted(!!0)                     4.35%               0.34%
5. SpanHelpers.Memmove(unsigned int8&,unsigned int8&,unsigned int)           0.17%               0.17%
```

A trace writes down many times a second what every thread is executing. `topN` shows where it was caught most often.

- **Exclusive** is the time in the method itself, **Inclusive** is together with the called ones.
- The first line is a thread that was **waiting**: in this program it is a service thread. Waits are skipped.
- The second is `Shop.Price`: almost all the remaining time. Here is the answer.

A `.nettrace` file is opened in Visual Studio, PerfView, and with `--format Speedscope` at [speedscope.app](https://www.speedscope.app/) as a "flame".

## A scan

A heap snapshot and a dump are covered in [module 06](../06-memory-problems/overview.en.md), stacks in [module 07](../07-threads-and-thread-pool/overview.en.md).

## How much it costs the program

| Tool | Load | Stops the process |
|---|---|---|
| `dotnet-counters` | almost none | no |
| `dotnet-stack` | small | for a moment |
| `dotnet-trace` | a few percent | no |
| `dotnet-gcdump` | a full garbage collection | for the time of the collection |
| `dotnet-dump` | writing all memory | yes, for seconds |

## When to use

**Fits:** production, where the code cannot be changed.

**Does not fit:** looking for a mistake in logic (a log and a debugger), comparing algorithms (BenchmarkDotNet).

| Instead of `dotnet-*` | When it is better |
|---|---|
| OpenTelemetry and charts | constant watching over many servers |
| a profiler in Visual Studio or Rider | the developer's machine |
| PerfView, `perf` | time in the kernel and native code |

## Try it yourself

<details>
<summary>Remove the call `Shop.Report()`. Which counter falls?</summary>


Allocations and collections of generation 0: `Price` creates no objects.


</details>

<details>
<summary>Add `Thread.Sleep(10)` to the loop. What do the processor and the trace show?</summary>


The processor falls, and the share of waiting in the trace grows. `Price` stays first among those working.


</details>

## Beginner mistakes

- ❌ Beginning with a dump → ✅ with counters.
- ❌ Reading the first line of `topN` as the culprit → ✅ discard waits.
- ❌ Putting a dump into a common chat → ✅ it has passwords and customers' data.
- ❌ Measuring five seconds after the start → ✅ after warm-up.

## Summary

- The question chooses the tool.
- Counters are almost free, a dump stops the process.
- Your own metric matters more than the system ones.

**Next:** the JIT, reflection and a part of these tools disappear if a program is built ahead of time, see [module 11](../11-native-aot-and-trimming/overview.en.md).

## Related materials

- [Memory problems](../06-memory-problems/overview.en.md)
- [Investigations](../12-investigations/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [dotnet-counters](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-counters)
- [dotnet-trace](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-trace)
- [Built-in runtime metrics](https://learn.microsoft.com/dotnet/core/diagnostics/built-in-metrics-runtime)
