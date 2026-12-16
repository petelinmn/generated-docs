---
title: "DOTS"
lang: en
track: unity
kind: module
doc: overview
slug: 14-dots
part: 3
levels: [1, 2, 3, 4]
tags: [unity, dots, ecs, job-system, burst]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# DOTS

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**DOTS** is **ECS** (data in components, logic in systems), the **Job System** (parallel tasks) and the **Burst** compiler. The gain is in processing a large number of objects of one kind.

## Key ideas

- Keep data dense
- Jobs without races
- Burst needs simple types
- ECS keeps data apart from logic
- Needed at large scale

## Minimal example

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

## When you need this

- **Needed:** crowds, simulations, big worlds.
- **Not needed:** a small game with dozens of objects.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | data layout, three parts |
| [2. Advanced](advanced.en.md) | jobs and ECS |
| [3. Expert](expert.en.md) | archetypes, Burst, the hybrid |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: shaders](../15-shaders/overview.en.md)
- [Multiplayer](../16-multiplayer/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
- [Threads](../../../operating-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
