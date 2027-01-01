---
title: "12 · Investigations: expert"
lang: en
track: dotnet-internals
kind: module
doc: expert
slug: 12-investigations
part: 3
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 12 · Investigations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Preparing a service in advance

During an accident it is too late to learn that the image has no tools. Before the first release:

| What | Why |
|---|---|
| metrics of the runtime and the business in a common system | "the usual" of weeks is visible |
| an alert on **a sign at the customer's**: errors, response time | nobody is woken for trifles |
| a [crash dump](../09-exceptions-and-stacks/overview.en.md) on a volume with a size limit | a crash leaves evidence |
| a way to take a trace and a dump from a container, written step by step | checked before the accident |
| symbols of every release | names and lines in reports |
| the release number in metrics | "began after 14:05" → "after release 812" |
| timeouts and limits on the number of requests | a neighbour's trouble does not become yours |

## Rare cases

**Once a day for a second.** A human is too slow. A `dotnet-monitor` rule: take a trace if the response time went beyond a limit. Or a long trace with only collection events, almost without a load.

**The memory of the process grows, and the .NET heap is flat.** Native code takes the memory: an image library, `Marshal.AllocHGlobal`, stacks of thousands of threads, fragmented `malloc` memory. Compare the size of the process with `dotnet.gc.last_collection.memory.committed_size`. Next come the tools of the system and not of .NET.

**The process disappeared without a dump, code 137.** The system stopped it because of memory. The runtime never learned about it. The heap limit `DOTNET_GCHeapHardLimitPercent` helps: there will be an ordinary `OutOfMemoryException` with a place.

**A deadlock in async.** There are no threads, `syncblk` is empty. Look at `dumpasync`: chains waiting for one `SemaphoreSlim` that nobody will release.

**Slow only in the first minutes.** JIT tiers, empty caches, a connection pool. Warm up before taking the load, use ReadyToRun.

**One server of ten is slow.** Compare it with a neighbour: the same version and another node means the node; the same node means data or a cache.

## A guess that can be disproved

A bad one: "something with the database". A good one: "if it is the database, query time grew at 14:05 and the pool queue is empty". The second is checked in a minute, and a negative answer is useful too.

Write down the time, the action and the result on the way: in an hour one cannot remember what was already checked, and these lines become a report.

## The report

| Section | Example |
|---|---|
| impact | 14:05–14:40, 1200 orders with an error |
| timeline | time and event, without judgements |
| reason | a blocking call for the rate without a timeout |
| why it was not noticed | no alert on the pool queue |
| what helped | a restart, then release 813 |
| tasks | each with an owner and a date |

A report does not look for the guilty: if one person could make the mistake, another will too. The conditions are fixed.

## Reference: the first step

| Complaint | The first command |
|---|---|
| "slow" | `dotnet-counters monitor -p <pid>` |
| "the processor is at 100%" | `dotnet-trace collect -p <pid> --duration 00:00:15` |
| "ate the memory" | `dotnet-gcdump collect -p <pid>` twice |
| "hangs" | `dotnet-stack report -p <pid>` twice |
| "hangs, but threads are free" | `dotnet-dump collect`, `dumpasync` |
| "crashed" | the exit code, stderr, a dump, `pe` |

## Gotchas

- **The tool itself changes the picture:** `gcdump` causes a collection, and memory "miraculously" falls.
- **An alert on processor load** wakes people in vain: a busy server is no trouble, a slow answer is.
- **The average response time** hides the worst percent of requests: look at p99.
- **There may be two reasons:** measure again after the first fix.
- **A dump with data** of customers is kept and deleted by the same rules as the database.

## Interview questions

<details>
<summary>A service is slow. Your first three steps?</summary>


Clarify the sign and the time it began; counters of the processor, memory, the pool; check whether there was a release.


</details>

<details>
<summary>How to tell a leak from a big cache?</summary>


Two snapshots after a full collection under an even load: a leak grows without a limit.


</details>

<details>
<summary>The processor is at 5%, there is no answer. Reasons?</summary>


Pool starvation, a deadlock, a slow neighbour, an exhausted connection pool.


</details>

<details>
<summary>Why two sets of stacks?</summary>


To tell a stuck thread from one caught by chance.


</details>

<details>
<summary>The heap is flat, the process grows. Where to look?</summary>


In native memory: libraries, `Marshal`, the number of threads.


</details>

<details>
<summary>Why not start with a dump?</summary>


It stops the process and does not show changes over time.


</details>

<details>
<summary>A library method is at the top of a trace. What next?</summary>


See who calls it: the call tree, Inclusive.


</details>

<details>
<summary>What to do before a restart?</summary>


Take it out of the load, take counters, stacks, a dump.


</details>

<details>
<summary>When is a rollback more important than a search?</summary>


Almost always if the trouble began after a release.


</details>

<details>
<summary>How to prove a fix?</summary>


With the same counter under the same load.


</details>

## Code review checklist

- External calls have a timeout.
- There is no `Result` and `Wait()` on the way of a request.
- Caches have a size limit and a lifetime.
- A search inside a loop goes by a `HashSet` or a `Dictionary`.
- A new feature has a metric and an alert threshold.
- A fix of an accident contains a test or a measurement.

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Diagnostics in .NET](https://learn.microsoft.com/dotnet/core/diagnostics/)
- [dotnet-monitor](https://learn.microsoft.com/dotnet/core/diagnostics/dotnet-monitor)
- [Runtime configuration options for garbage collection](https://learn.microsoft.com/dotnet/core/runtime-config/garbage-collector)
