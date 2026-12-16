---
title: "Performance: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 13-performance
part: 3
tags: [unity, performance, profiler, garbage-collection, object-pool]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Performance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md), [Rendering](../10-rendering/overview.en.md) · **Time:** ~3 h

The module is about the frame budget, garbage and pools. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## The budget

| Rate | Frame |
|---|---|
| 30 fps | 33.3 ms |
| 60 fps | 16.7 ms |
| 120 fps | 8.3 ms |

The Profiler shows where time goes: scripts, physics, rendering, GC. One must measure on the target device in a build, not only in the editor.

## Garbage

```csharp
// Allocations per "frame": the garbage a collector will later have to collect.
var enemies = Enumerable.Range(0, 100).ToList();
var buffer = new List<int>(100);

Console.WriteLine($"LINQ every frame:  {PerFrame(() => _ = enemies.Where(e => e % 2 == 0).ToList())} bytes");
Console.WriteLine($"reused list:       {PerFrame(() => { buffer.Clear(); foreach (var e in enemies) if (e % 2 == 0) buffer.Add(e); })} bytes");

static long PerFrame(Action frame)
{
    for (var i = 0; i < 100; i++) frame();                 // warm up
    var before = GC.GetAllocatedBytesForCurrentThread();
    for (var i = 0; i < 1000; i++) frame();
    return (GC.GetAllocatedBytesForCurrentThread() - before) / 1000;
}
```

```text
LINQ every frame:  744 bytes
reused list:       0 bytes
```

The figures were obtained on .NET 11; Unity has a different collector, but the rule is the same: the fewer allocations per frame, the rarer the pauses.

## What to remember

- Measure first
- A frame has a budget
- Garbage causes pauses
- Reuse
- Measure on the device

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Profiler](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: ObjectPool](https://docs.unity.com/en-us/engine/current/manual)
