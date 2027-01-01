---
title: "12 · Investigations: basics"
lang: en
track: dotnet-internals
kind: module
doc: basics
slug: 12-investigations
part: 3
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 12 · Investigations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [diagnostics tools](../10-diagnostics-tools/overview.en.md), [memory problems](../06-memory-problems/overview.en.md), [the thread pool](../07-threads-and-thread-pool/overview.en.md) · **Time:** ~60 min

## What this module is about

Friday evening, "the shop does not work". The tools from [module 10](../10-diagnostics-tools/overview.en.md) are familiar, but which one comes first? After the module the reader can:

- tell the kind of trouble by three counters;
- get from it to a line of code;
- not destroy the evidence.

## Model: a detective

A detective does not seize the first passer-by. They fence the place off (no restart until the evidence is gathered), look around (counters), narrow the circle (a trace, stacks, snapshots), check the version (reproduce it) and only then accuse a line of code.

```mermaid
flowchart TD
  A["a complaint"] --> B{"is the processor busy?"}
  B -->|yes| C["a trace: which method"]
  B -->|no| D{"does memory grow?"}
  D -->|yes| E["two snapshots: what was added"]
  D -->|no| F{"does the pool queue grow?"}
  F -->|yes| G["stacks: where threads stand"]
  F -->|no| H["the neighbours: a database, the network"]
```

The commands below work with the [program from the overview](overview.en.md).

## Case 1: the processor is busy

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll cpu > cpu.txt 2>&1 & echo $! > job.txt
sleep 2; pid=$(grep -oE '[0-9]+' cpu.txt)
dotnet-counters collect -p $pid --counters System.Runtime --duration 00:00:03 --format csv -o cpu.csv > log.txt
grep -E 'cpu.time.*user|cpu.count' cpu.csv | tail -2 | cut -d, -f3-
dotnet-trace collect -p $pid --duration 00:00:03 -o cpu.nettrace > log.txt
dotnet-trace report cpu.nettrace topN -n 3 | cut -c1-100
kill $(cat job.txt)
```

```text
dotnet.process.cpu.time (s / 1 sec)[cpu.mode=user],Rate,1.03125
dotnet.process.cpu.count ({cpu}),Metric,20
Top 3 Functions (Exclusive)                                                  Inclusive           Exc
1. WaitHandle.WaitForMultipleObjectsIgnoringSyncContext(int*,int32,bool,i    50%                 50%
2. SpanHelpers.NonPackedIndexOfValueType(!!0&,!!0,int32)                     40.06%              40.
3. SpanHelpers.MemmoveNative(unsigned int8&,unsigned int8&,unsigned int)     6.13%               6.1
```

1. **The counter.** One processor is fully busy, though the machine has more: one thread is working.
2. **The trace.** The first line is a wait, we skip it. The second is a search for a value in an array of numbers, an internal method of the runtime.
3. **Who called it?** A search in a list is `List.Contains`. The code has one: `used.Contains(i)` inside a loop.
4. **The reason.** For every order the whole list is looked through: 3000 orders are millions of comparisons.
5. **The fix.** A `HashSet<int>`: a search in one step.

The lesson: the hot method is often a library one. To blame is the one who calls it.

## Case 2: memory grows

```bash
dotnet out/app.dll memory > memory.txt 2>&1 & echo $! > job.txt
sleep 2; pid=$(grep -oE '[0-9]+' memory.txt)
dotnet-gcdump collect -p $pid -o first.gcdump > log.txt
sleep 4
dotnet-gcdump collect -p $pid -o second.gcdump > log.txt
for n in first second; do echo "$n:"; dotnet-gcdump report $n.gcdump | grep -E 'GC Heap bytes|  Session  '; done
kill $(cat job.txt)
```

```text
first:
     21,135,440  GC Heap bytes
             40    10,050  Session  [app.dll]
second:
     59,759,590  GC Heap bytes
             40    28,700  Session  [app.dll]
```

1. **Two snapshots** with a load between them. One proves nothing: a big cache is not a leak.
2. **What was added?** There are three times more `Session` objects, and the heap grew as much.
3. **Who holds them?** A dump and `gcroot` ([module 06](../06-memory-problems/overview.en.md)) show the static list `Sessions`.
4. **The reason.** Items are added to the list at login and never removed.
5. **The fix.** A cache with a lifetime and a size limit.

## Case 3: no answer

```bash
dotnet out/app.dll hang > hang.txt 2>&1 & echo $! > job.txt
sleep 5; pid=$(grep -oE '[0-9]+' hang.txt)
dotnet-counters collect -p $pid --counters System.Runtime --duration 00:00:03 --format csv -o hang.csv > log.txt
grep -E 'thread_pool' hang.csv | tail -3 | cut -d, -f3-
dotnet-stack report -p $pid > stacks.txt
echo "threads in Hang.Rate: $(grep -c 'Hang.Rate' stacks.txt)"
grep -m1 -B6 'Hang.Rate' stacks.txt | sed 's/^ *//' | cut -c1-90
kill $(cat job.txt)
```

```text
dotnet.thread_pool.queue.length ({work_item}),Metric,78
dotnet.thread_pool.work_item.count ({work_item} / 1 sec),Rate,23
dotnet.thread_pool.thread.count ({thread}),Metric,118
threads in Hang.Rate: 24
Thread (0x35B8):
[Native Frames]
System.Private.CoreLib!System.Threading.Condition.Wait(int32,class System.Object)
System.Private.CoreLib!System.Threading.Tasks.Task.InternalWaitCore(int32,value class Syst
System.Private.CoreLib!System.Threading.Tasks.Task.InternalWait(int32,value class System.T
System.Private.CoreLib!System.Threading.Tasks.Task`1[System.Int32].get_Result()
app!Hang.Rate()
```

1. **The counters.** The processor is free, but the pool queue grows and there are more and more threads. This is [starvation](../07-threads-and-thread-pool/overview.en.md).
2. **The stacks.** The threads stand in one method: `Hang.Rate` reads `Result` and waits. A report does not catch all threads at once, but identical stacks are already enough.
3. **The reason.** A blocking wait for an async method: a thread is busy for five seconds for nothing.
4. **The fix.** `await` along the whole chain of calls.

From the bottom up the stack reads like a story: `Rate` → `Result` → a wait.

## The order of actions

| Step | Question | Result |
|---|---|---|
| 1. Describe | what is slow, since when, for everyone or not | one sentence |
| 2. Rescue | can the server be taken out of the load | customers do not suffer |
| 3. Gather | counters, stacks, a dump | the files are saved |
| 4. Restart | | the service works |
| 5. Find | a guess → a check | a line of code |
| 6. Prove | the same counter after the fix | a number |
| 7. Prevent | why it was not noticed earlier | an alert, a test |

## When to use

**Fits:** a trouble inside a .NET process.

**Does not fit:** a slow database ([a query plan](../../../postgresql/overview.en.md)), the network, a container short of resources: the counters of the process show that it is simply waiting.

| Approach | When |
|---|---|
| the order starting from counters | almost always |
| "what changed yesterday?" | the trouble began after a release: roll back first |
| reproduce locally | there are exact request data |
| guess and fix | never |

## Try it yourself

<details>
<summary>Replace the list with a `HashSet<int>` in `Cpu.Discount`. Does the processor load fall?</summary>


No: the loop still spins without stopping but does far more calculations a second. Load is not a measure of speed; a counter of work is needed.


</details>

<details>
<summary>Replace `Load().Result` with `await Load()`. What happens to the threads?</summary>


A few of them are left: waiting takes no thread. The requests still last five seconds.


</details>

## Beginner mistakes

- ❌ Restarting at once → ✅ a minute for stacks and a dump.
- ❌ Fixing three places together → ✅ one at a time, or it is unknown what helped.
- ❌ "Let us add servers" → ✅ it only postpones a leak.
- ❌ Looking for the guilty person → ✅ look for the reason.

## Summary

- Three questions: the processor, memory, the queue.
- A leak is proved by two snapshots, starvation by stacks.
- Evidence is gathered before a restart, a fix is proved by a number.

This is the last module of the track. Useful next are [observability](../../../observability/overview.en.md), to learn about a trouble earlier than customers do, and [how the Roslyn compiler works](../../../roslyn/overview.en.md).

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Debug high CPU usage](https://learn.microsoft.com/dotnet/core/diagnostics/debug-highcpu)
- [Debug a memory leak](https://learn.microsoft.com/dotnet/core/diagnostics/debug-memory-leak)
- [Debug ThreadPool starvation](https://learn.microsoft.com/dotnet/core/diagnostics/debug-threadpool-starvation)
