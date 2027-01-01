---
title: "Exercises: 10 · Diagnostics tools"
lang: en
track: dotnet-internals
kind: module
doc: exercises
slug: 10-diagnostics-tools
part: 3
tags: [dotnet, clr, diagnostics, eventpipe, dotnet-trace, dotnet-counters, dotnet-dump]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Exercises: 10 · Diagnostics tools

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Who allocates memory

**Task:** learn inside a program which types are allocated most without changing the code that allocates.

<details>
<summary>Hint</summary>


The event `GCAllocationTick`, the level `Verbose`, the GC mask.


</details>

<details>
<summary>Solution</summary>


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

The real numbers are 4.5 and 4 MB: the sample is slightly wrong. In production a listener is turned on for a minute and not forever.


</details>

## 2. Read counters

**Task:** give a preliminary diagnosis to each service.

| | A | B | C |
|---|---|---|---|
| processor, cores of 8 | 7.9 | 0.3 | 2 |
| pool threads | 9 | 140, growing | 10 |
| pool queue | 0 | 900 | 0 |
| allocations | 20 MB/s | 5 MB/s | 1.8 GB/s |
| collection pauses | 0.1% | 0.1% | 21% |

<details>
<summary>Hint</summary>


Which resource ran out for each?


</details>

<details>
<summary>Solution</summary>

- **A** is calculations. Next `dotnet-trace`: find the hot method.
- **B** is starvation: the threads are waiting. Next `dotnet-stack`: where they stand.
- **C** is garbage: a fifth of the time is in pauses. Next `dotnet-trace --profile gc-verbose`: who allocates.

</details>

## 3. Diagnostics in Kubernetes

**Task:** an image without a shell, a pod with a limit of 512 MB. Describe how the team takes a dump without changing the image.

<details>
<summary>Hint</summary>


What should the two containers share?


</details>

<details>
<summary>Solution</summary>

1. In the pod a shared volume for `/tmp` in both containers and `shareProcessNamespace: true`.
2. The neighbouring container is `dotnet-monitor` or an image with tools, with the same user number.
3. A volume for dumps not smaller than the memory limit, limited in size.
4. Access to `dotnet-monitor` only from inside the cluster and with a key.
5. The dump is downloaded and deleted: it has customers' data.

Check the procedure beforehand on a test pod and not during an accident.

</details>
