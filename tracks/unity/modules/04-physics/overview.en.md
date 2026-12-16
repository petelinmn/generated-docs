---
title: "Physics"
lang: en
track: unity
kind: module
doc: overview
slug: 04-physics
part: 1
levels: [1, 2, 3, 4]
tags: [unity, physics, rigidbody, collider, trigger, raycast]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Physics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **collider** sets the shape, a **Rigidbody** makes a body movable by physics. **Collisions** push bodies, **triggers** only report an overlap.

## Key ideas

- Shape and mobility are different components
- A trigger does not push
- Messages need a dynamic body
- A fast thing may fly through
- Forces on the physics step

## Minimal example

```csharp
// A model of tunneling: a fast body jumps over a thin wall between two physics steps.
const double Step = 0.02, WallAt = 5.0, WallThickness = 0.1;

foreach (var speed in new[] { 4.0, 100.0 })
{
    Console.WriteLine($"speed {speed,3} m/s: discrete {Discrete(speed)}, swept {Swept(speed)}");
}

string Discrete(double speed)        // look only at the position after each step
{
    for (double x = 0, i = 0; i < 1000; i++)
    {
        x += speed * Step;
        if (x >= WallAt && x <= WallAt + WallThickness) return "HIT ";
        if (x > WallAt + WallThickness) return "MISS";
    }
    return "none";
}

string Swept(double speed)           // test the whole segment travelled during the step
{
    for (double x = 0, i = 0; i < 1000; i++)
    {
        var next = x + speed * Step;
        if (x <= WallAt + WallThickness && next >= WallAt) return "HIT ";
        x = next;
    }
    return "none";
}
```

```text
speed   4 m/s: discrete HIT , swept HIT
speed 100 m/s: discrete MISS, swept HIT
```

## When you need this

- **Needed:** collisions, falls, shots, zones.
- **Not necessary:** turn-based and interface games.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | bodies and messages |
| [2. Advanced](advanced.en.md) | the matrix, tunneling, rays |
| [3. Expert](expert.en.md) | the step, modes, determinism |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: input](../05-input/overview.en.md)
- [Performance](../13-performance/overview.en.md)
- [Algorithms](../../../algorithms/overview.en.md)
- [Track glossary](../../glossary.en.md)
