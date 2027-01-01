---
title: "10 · Diagnostics tools: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 10 · Diagnostics tools: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

## How a tool gets inside

Every .NET process opens a **diagnostic port**: on Windows the named pipe `dotnet-diagnostic-<number>`, on Linux the socket `/tmp/dotnet-diagnostic-<number>-…-socket`. A tool sends a command, and the runtime begins to write events to the same channel. This is **EventPipe**: it works the same on all systems and needs no administrator rights.

Hence three frequent reasons of "process not found":

- another user;
- another `/tmp` folder (a container, `TMPDIR`, `PrivateTmp` of systemd);
- diagnostics is off: `DOTNET_EnableDiagnostics=0`.

| Variable | Meaning |
|---|---|
| `DOTNET_EnableDiagnostics=0` | close the port, the debugger, the profiler |
| `DOTNET_DiagnosticPorts=path,suspend` | connect to a listener and wait for its command |
| `DOTNET_EnableEventPipe=1` | write a trace from the start, without a tool |
| `DOTNET_EventPipeOutputPath` | the name of the trace file |
| `DOTNET_DbgEnableMiniDump=1` | [a dump on a crash](../09-exceptions-and-stacks/overview.en.md) |

## In a container

| Way | Plus | Minus |
|---|---|---|
| tools in the image | simple | a bigger image |
| `docker exec` with a downloaded tool file | the image stays the same | needs internet and space |
| a neighbouring container with a shared `/tmp` and a shared process space | the production image is clean | pod configuration |
| **`dotnet-monitor`** | HTTP requests and rules "take a dump if memory is above 80%" | one more service that has to be protected |

A dump needs disk space (as much as the process takes) and the right `SYS_PTRACE` in some of the ways. Minimal images (chiseled) have no shell: a neighbouring container remains.

## What a managed trace does not see

`dotnet-trace` records managed stacks. Time inside a native library, the kernel, the garbage collector is visible only as a call. For Linux there is `dotnet-trace collect-linux` or `perf`, for Windows PerfView, WPR.

A stack sample is taken by a timer for **all** threads including the sleeping ones. So a percent in the report is a share of records and not the load of the processor. The counter says how many cores are busy.

## Symbols

For names and lines instead of addresses the `.pdb` of the same build is needed. They are kept together with the release, published to a symbol server or embedded into the assembly: `<DebugType>embedded</DebugType>`. Source Link adds a link to the exact version of a source file.

## Gotchas

- **`dotnet-counters` for one second** shows the rate for this second; rare pauses get there by chance.
- **Metric names** changed in .NET 9: `System.Runtime` is now a `Meter` with names `dotnet.*`, the former ones (`cpu-usage`) are `EventCounters`.
- **A long event listener** at a verbose level becomes a problem itself.
- **A dump of a container** with a process of 4 GB may fill the disk of the node.
- **The diagnostic port** is full access to the process: it is not opened to a foreign user.

## Interview questions

<details>
<summary>How does `dotnet-trace` differ from `dotnet-dump`?</summary>


The first is a record over time, the second is a state at one moment.


</details>

<details>
<summary>How do the tools connect without a restart?</summary>


Through the diagnostic port that the runtime opens itself.


</details>

<details>
<summary>Where to start with the complaint "everything is slow"?</summary>


With counters: processor, pauses, the pool queue, exceptions. They choose the next tool.


</details>

<details>
<summary>Why are waits at the top of the report?</summary>


All threads are recorded, including the sleeping ones.


</details>

<details>
<summary>How to take a dump in a container without a shell?</summary>


A neighbouring container with a shared `/tmp` and processes or `dotnet-monitor`.


</details>

<details>
<summary>How does a `gcdump` differ from a dump with the heap?</summary>


It keeps a graph of types and sizes without values; it is smaller but causes a full collection.


</details>

<details>
<summary>How to see waiting async methods?</summary>


`dumpasync` in a dump; they are not in thread stacks.


</details>

<details>
<summary>`Meter` or `EventSource`?</summary>


Numbers over time are a `Meter`; separate events with data are an `EventSource` or an `Activity`.


</details>

<details>
<summary>Is an open diagnostic port dangerous?</summary>


Yes: through it one gets the memory and controls the process.


</details>

<details>
<summary>How to catch an event that happens once a day?</summary>


A `dotnet-monitor` rule or a circular trace buffer saved by a condition.


</details>

## Code review checklist

- A service has metrics of the business and not only of the process.
- Tags have few different values.
- The symbols of a release are kept.
- The image allows taking a trace and a dump; the way is written down.
- The dump folder is limited in size and access.
- Events and metrics have no personal data.

## Related materials

- [Memory problems](../06-memory-problems/overview.en.md)
- [Investigations](../12-investigations/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Diagnostic port](https://learn.microsoft.com/dotnet/core/diagnostics/diagnostic-port)
- [Collect diagnostics in containers](https://learn.microsoft.com/dotnet/core/diagnostics/diagnostics-in-containers)
- [dotnet-monitor](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-monitor)
