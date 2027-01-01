---
title: "12 · Investigations: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 12-investigations
part: 3
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 12 · Investigations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Reading combinations

One counter deceives. A combination of two or three tells almost exactly.

| Processor | Memory | Pool | What it is |
|---|---|---|---|
| high | flat | calm | calculations |
| high | a saw, frequent collections | calm | much garbage |
| high | flat, long pauses | calm | the heap is almost full, the collector works in vain |
| low | flat | the queue grows | starvation |
| low | flat | calm | waiting for a neighbour or a `SemaphoreSlim` |
| low | grows with the number of requests | calm | requests pile up: a neighbour is slow |
| the container limit | flat | the queue grows | the processor is throttled |

The last line is a frequent trap of Kubernetes: the node shows a load of 30%, and the process has hit its own [limit](../../../kubernetes/overview.en.md).

## False trails

| Trail | Why it is false |
|---|---|
| "memory is 3 GB, it is a leak" | the collector is in no hurry to return memory to the system; look at the heap size **after** a full collection |
| "a wait is at the top of the report" | sleeping threads are recorded on a par with working ones |
| "`String` takes the most" | it almost always does; the growth and the holder matter |
| "`lock` in the stacks" | one thread holds, a hundred wait: look for that one |
| "an exception in the log" | it happens on good days too; compare with last week |
| "it passed after a restart" | a sign of a leak or starvation and not a fix |

## The minimum of evidence

While the server is not restarted, by growing harm:

```text
dotnet-counters collect -p <pid> --duration 00:00:10 --format csv -o counters.csv
dotnet-stack report -p <pid> > stacks-1.txt
dotnet-stack report -p <pid> > stacks-2.txt
dotnet-trace collect -p <pid> --duration 00:00:15
dotnet-dump collect -p <pid>
```

Stacks are taken twice: a thread that stands in the same place both times is stuck; the others were simply working. A dump is the last: it stops the process, but answers the questions that appear tomorrow.

## From a sign to a reason

A useful device is to ask "why" until the answer becomes something that can be changed:

1. The shop did not answer. Why? The pool threads ran out.
2. Why? A hundred threads were waiting for `Result`.
3. Why? The exchange rate service answered in five seconds instead of 50 ms.
4. Why did it stop everything? There was no timeout, and the call blocked a thread.
5. Why did we learn it from customers? There is no alert on the pool queue.

There are three fixes: `await`, a timeout, an alert. The found line is only the first.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| several changes at once | it is unknown what helped | one change, one measurement |
| checking on an empty database | no trouble there | data and a load as in life |
| `GC.Collect()` "against a leak" | pauses, the leak stays | find the holder |
| raising `SetMinThreads` and forgetting | the trouble returns under a bigger load | a temporary measure with a task |
| closing the case with "restarted" | it repeats | a record: the sign, the reason, what was changed |

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Diagnostics in .NET](https://learn.microsoft.com/dotnet/core/diagnostics/)
- [Debug a deadlock](https://learn.microsoft.com/dotnet/core/diagnostics/debug-deadlock)
- [Built-in runtime metrics](https://learn.microsoft.com/dotnet/core/diagnostics/built-in-metrics-runtime)
