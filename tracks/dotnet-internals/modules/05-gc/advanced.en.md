---
title: "05 · The garbage collector: advanced"
lang: en
track: dotnet-internals
kind: module
doc: advanced
slug: 05-gc
part: 2
tags: [dotnet, clr, garbage-collection, memory, performance]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 05 · The garbage collector: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## Separate heaps

`app.cs`:

```csharp
Show("84 975 bytes", new byte[84_975]);
Show("84 976 bytes", new byte[84_976]);
Show("10 000 doubles", new double[10_000]);
Show("11 000 doubles", new double[11_000]);
Show("pinned array", GC.AllocateArray<byte>(100, pinned: true));
Show("string literal", "tea");

string[] names = ["gen0", "gen1", "gen2", "LOH", "POH"];
GC.Collect();
var info = GC.GetGCMemoryInfo();
for (var i = 0; i < names.Length; i++)
    Console.WriteLine($"{names[i]}: {info.GenerationInfo[i].SizeAfterBytes / 1024} KB");

static void Show(string title, object item) => Console.WriteLine($"{title,-15} generation {GC.GetGeneration(item)}");
```

```text
84 975 bytes    generation 0
84 976 bytes    generation 2
10 000 doubles  generation 0
11 000 doubles  generation 2
pinned array    generation 2
string literal  generation 2147483647
gen0: 0 KB
gen1: 177 KB
gen2: 0 KB
LOH: 169 KB
POH: 8 KB
```

- **LOH** (large object heap): objects from 85,000 bytes including the service ones. They are considered generation 2 at once, and usually they are not moved. `84,975 + 24` bytes still fit the ordinary heap, one byte more does not.
- **POH** (pinned object heap): arrays that must not be moved because their address was given to native code.
- **String literals** lie in a frozen heap: they live until the end of the program, and the collector does not check them.

A big temporary array is the worst case: it is expensive to create (memory is zeroed) and disappears only in a full collection.

## The workstation mode and the server mode

`app.cs`:

```csharp
#:property PublishAot=false
using System.Diagnostics;

long start = Stopwatch.GetTimestamp();
Parallel.For(0, 8, _ =>
{
    var recent = new Queue<string>();
    for (var i = 0; i < 1_500_000; i++)
    {
        recent.Enqueue(i.ToString());
        if (recent.Count > 20_000) recent.Dequeue();
    }
});
var info = GC.GetGCMemoryInfo(GCKind.Any);
Console.WriteLine($"{Stopwatch.GetElapsedTime(start).TotalMilliseconds,5:0} ms, collections {GC.CollectionCount(0),4}, " +
                  $"pauses {GC.GetTotalPauseDuration().TotalMilliseconds,5:0} ms, committed {info.TotalCommittedBytes / 1024 / 1024} MB");
```

```bash
dotnet build app.cs -c Release -o out > build.txt
echo "workstation: $(DOTNET_gcServer=0 dotnet out/app.dll)"
echo "server:      $(DOTNET_gcServer=1 dotnet out/app.dll)"
```

```text
workstation:   380 ms, collections   37, pauses   318 ms, committed 21 MB
server:        217 ms, collections   25, pauses   131 ms, committed 54 MB
```

The numbers are from one machine; the difference matters.

| | Workstation | Server |
|---|---|---|
| Heaps | one | by the number of cores, changes with the load |
| Who collects | the thread that ran out of space | a thread of its own for every heap |
| Memory | less | more |
| Fits | desktop programs, small containers | a web service on several cores |

ASP.NET Core turns the server mode on itself. Since .NET 9 it also adapts the number of heaps to the load (**DATAS**), so at rest it takes less memory than before. To set the mode: `<ServerGarbageCollection>true</ServerGarbageCollection>` or `DOTNET_gcServer=1`.

## A memory limit

`app.cs`:

```csharp
#:property PublishAot=false
using System.Runtime;

var info = GC.GetGCMemoryInfo();
Console.WriteLine($"server: {GCSettings.IsServerGC}, latency: {GCSettings.LatencyMode}, limit: {info.TotalAvailableMemoryBytes / 1024 / 1024} MB");
try
{
    var list = new List<byte[]>();
    while (list.Count < 300) list.Add(new byte[1024 * 1024]);
    Console.WriteLine($"{list.Count} MB kept");
}
catch (OutOfMemoryException) { Console.WriteLine("OutOfMemoryException"); }
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll | sed 's/limit: .*/limit: all memory/'
DOTNET_gcServer=1 dotnet out/app.dll | sed 's/limit: .*/limit: all memory/'
DOTNET_GCHeapHardLimit=0x8000000 dotnet out/app.dll
```

```text
server: False, latency: Interactive, limit: all memory
300 MB kept
server: True, latency: Interactive, limit: all memory
300 MB kept
server: False, latency: Interactive, limit: 128 MB
OutOfMemoryException
```

The limit `0x8000000` is 128 MB. The program does not grow endlessly but collects garbage more often and, if it did not help, throws `OutOfMemoryException`.

In a container with a memory limit the runtime itself takes 75% of it as the heap limit. The rest is needed by threads, code, native libraries. If the system kills the container (code 137) and there was no `OutOfMemoryException`, the memory went **past** the managed heap or the heap limit is too high.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| the server mode in a container with one core | superfluous memory | the workstation mode |
| arrays of 90–100 KB in a loop | full collections | a pool, pieces of 80 KB |
| a `List<T>` without capacity for a million rows | dozens of reallocations in the LOH | `new List<T>(count)` |
| a huge dictionary cache | every full collection walks it | a limit, an external cache |
| `GC.Collect` by a timer | full pauses | remove it |

## Related materials

- [Types in memory](../03-type-system-and-layout/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Memory and the garbage collector in C#](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [Span and Memory](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [The large object heap](https://learn.microsoft.com/dotnet/standard/garbage-collection/large-object-heap)
- [Workstation and server garbage collection](https://learn.microsoft.com/dotnet/standard/garbage-collection/workstation-server-gc)
- [DATAS](https://learn.microsoft.com/dotnet/standard/garbage-collection/datas)
