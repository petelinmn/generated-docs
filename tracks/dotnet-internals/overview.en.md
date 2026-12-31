---
title: ".NET internals"
lang: en
track: dotnet-internals
kind: track
doc: overview
slug: dotnet-internals
tags: [dotnet, clr, jit, gc, diagnostics]
versions: ".NET 11"
default_level: 4
status: draft
updated: 2026-12-31
---

# .NET internals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A track about what happens underneath [C#](../csharp/overview.en.md) code: assembly loading, object layout, JIT compilation, the garbage collector, threads and the diagnostics of a running application.

**Prerequisites:** C#: modules 01–12, 18, 19.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is the order service of an online shop, examined for leaks and latency.

## Environment

| What | Tool |
|---|---|
| SDK | .NET 11 |
| Diagnostics | `dotnet-counters`, `dotnet-trace`, `dotnet-dump`, `dotnet-gcdump` |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `dotnet run app.cs` or `dotnet new console` |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · The runtime and IL](modules/01-runtime-and-il/overview.en.md) — CLR, assemblies, metadata, reading IL
- [02 · Assembly loading](modules/02-assembly-loading/overview.en.md) — `AssemblyLoadContext`, dependency resolution, unloading
- [03 · Types in memory](modules/03-type-system-and-layout/overview.en.md) — object header, method table, alignment, boxing
- [04 · JIT compilation](modules/04-jit/overview.en.md) — tiered compilation, PGO, inlining, reading assembly

### Part 2. Advanced topics

- [05 · The garbage collector](modules/05-gc/overview.en.md) — generations, LOH and POH, modes, settings
- [06 · Memory problems](modules/06-memory-problems/overview.en.md) — leaks, finalizers, fragmentation, dump analysis
- [07 · Threads and the thread pool](modules/07-threads-and-thread-pool/overview.en.md) — queues, pool starvation, locks in the runtime
- [08 · Async internals](modules/08-async-internals/overview.en.md) — the state machine, `ExecutionContext`, `ValueTask`

### Part 3. Expert topics

- [09 · Exceptions and stacks](modules/09-exceptions-and-stacks/overview.en.md) — stack unwinding, the cost of exceptions, crashes
- [10 · Diagnostics tools](modules/10-diagnostics-tools/overview.en.md) — EventPipe, traces, dumps, containers
- [11 · Native AOT and trimming](modules/11-native-aot-and-trimming/overview.en.md) — limitations, warnings, size and startup
- [12 · Investigations](modules/12-investigations/overview.en.md) — high CPU, memory growth, hangs: the order of steps

## Related tracks

- [C#](../csharp/overview.en.md)
- [Operating systems](../operating-systems/overview.en.md)
- [Observability](../observability/overview.en.md)

## Sources

- [.NET diagnostics](https://learn.microsoft.com/dotnet/core/diagnostics/)
- [Book of the Runtime](https://github.com/dotnet/runtime/tree/main/docs/design/coreclr/botr)
