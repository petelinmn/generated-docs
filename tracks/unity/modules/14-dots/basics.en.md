---
title: "DOTS: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 14-dots
part: 3
tags: [unity, dots, ecs, job-system, burst]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# DOTS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Performance](../13-performance/overview.en.md), [Computer architecture: caches](../../../computer-architecture/overview.en.md) · **Time:** ~4 h

The module is about data layout, jobs and entities. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Why data layout matters

```csharp
// A model of why data layout matters: summing one field over objects versus over an array.
using System.Diagnostics;
#pragma warning disable CS0649   // the padding fields are never assigned

const int Count = 2_000_000;
var objects = Enumerable.Range(0, Count).Select(i => new Enemy { X = 1, Speed = 2 }).ToArray();
Random.Shared.Shuffle(objects);                       // objects are scattered in memory
var xs = Enumerable.Repeat(1f, Count).ToArray();
var speeds = Enumerable.Repeat(2f, Count).ToArray();

var scattered = Time(() => { foreach (var e in objects) e.X += e.Speed; });
var packed = Time(() => { for (var i = 0; i < xs.Length; i++) xs[i] += speeds[i]; });

Console.WriteLine($"same result: {objects[0].X == xs[0]}");
Console.WriteLine($"contiguous arrays are faster: {packed < scattered}");

static double Time(Action update)
{
    update();                                         // warm up
    var watch = Stopwatch.StartNew();
    for (var i = 0; i < 9; i++) update();
    return watch.Elapsed.TotalMilliseconds;
}

class Enemy { public float X, Speed; public string Name = "enemy"; public double A, B, C, D; }
```

```text
same result: True
contiguous arrays are faster: True
```

The result is the same, but dense arrays are read faster: the processor loads memory in cache lines and predicts sequential access.

## Three parts

| Part | Task |
|---|---|
| Job System | parallel work without races |
| Burst | compiling a subset of C# into fast machine code |
| Entities (ECS) | data storage and systems |

The first two can be used without ECS.

## What to remember

- Keep data dense
- Jobs without races
- Burst needs simple types
- ECS keeps data apart from logic
- Needed at large scale

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Entities](https://docs.unity3d.com/Packages/com.unity.entities@latest)
- [Unity: Job system](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Burst](https://docs.unity3d.com/Packages/com.unity.burst@latest)
