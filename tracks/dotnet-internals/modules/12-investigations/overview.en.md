---
title: "12 · Investigations"
lang: en
track: dotnet-internals
kind: module
doc: overview
slug: 12-investigations
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, diagnostics, performance, incident-response]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 12 · Investigations

🌐 [Русский](overview.ru.md) · **English**

> Investigating an accident is not an insight but an order of actions: measure, narrow down, find the place, check the guess, fix and measure again.

## In brief

The module brings the track together: three frequent troubles of a running service, a busy processor, growing memory, a hang, and the way from a complaint to a line of code.

## Key ideas

- First the sign by counters, then the tool.
- First the evidence, then a restart.
- One guess, one check.
- A fix is proved when the same counter returned to normal.

## Minimal example

One program with three troubles:

`app.cs`:

```csharp
#:property PublishAot=false
using System.Text;

Console.WriteLine($"ready {Environment.ProcessId}");
var stop = DateTime.UtcNow.AddSeconds(40);
switch (args[0])
{
    case "cpu": while (DateTime.UtcNow < stop) Cpu.Discount(3000); break;
    case "memory": while (DateTime.UtcNow < stop) { for (var i = 0; i < 50; i++) Memory.Login(); Thread.Sleep(1); } break;
    case "hang":
        ThreadPool.SetMinThreads(4, 4);                                            // as on a server with four cores
        while (DateTime.UtcNow < stop) { ThreadPool.QueueUserWorkItem(_ => Hang.Rate()); Thread.Sleep(20); }
        break;
}

static class Cpu
{
    public static int Discount(int orders)
    {
        List<int> used = [];
        for (var i = 0; i < orders; i++) if (!used.Contains(i)) used.Add(i);      // walks the whole list every time
        return used.Count;
    }
}
static class Memory
{
    private static readonly List<Session> Sessions = [];
    public static void Login() { lock (Sessions) Sessions.Add(new Session(Guid.NewGuid(), new byte[2000])); }
}
record Session(Guid Id, byte[] Data);
static class Hang
{
    public static int Rate() => Load().Result;                                     // holds a thread
    private static async Task<int> Load() { await Task.Delay(5000); return 90; }
}
```

It is started with the parameter `cpu`, `memory` or `hang`; each is investigated in the [basic theory](basics.en.md).

## When to use it and when not

| Sign | Where to go |
|---|---|
| the processor is busy | a trace |
| memory grows | two heap snapshots |
| the processor is free, there is no answer | thread stacks, then waiting async methods |
| everything is normal but slow | the neighbours: a database, the network, a [distributed trace](../../../observability/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the order of actions: processor, memory, a hang |
| [2. Advanced](advanced.en.md) | reading the signs, false trails, what to gather before a restart |
| [3. Expert](expert.en.md) | preparing a service, rare cases, a report, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-internals 12-investigations level 5` |
| 6. Tests | not created yet — `/learn dotnet-internals 12-investigations level 6` |

## Related materials

- [Diagnostics tools](../10-diagnostics-tools/overview.en.md)
- [Memory problems](../06-memory-problems/overview.en.md)
- [Threads and the thread pool](../07-threads-and-thread-pool/overview.en.md)
- [Observability](../../../observability/overview.en.md)
