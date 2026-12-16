---
title: "Physics: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Physics: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Who gets messages

| Pair | `OnCollision` |
|---|---|
| dynamic with anything | yes |
| static and static | no |
| static and kinematic | no |
| kinematic and kinematic | no |

A trigger reports if the trigger itself is dynamic or kinematic, or a static trigger overlaps a dynamic or kinematic body.

## Tunneling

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

A fast body jumps over a thin wall between steps. Solutions: the `Continuous`, `ContinuousDynamic` or `ContinuousSpeculative` detection mode, thicker walls, a smaller step, a raycast for bullets.

## Queries

```csharp
if (Physics.Raycast(origin, direction, out RaycastHit hit, 100f, groundMask))
    Debug.Log(hit.point);
```

Layers and the layer collision matrix cut off unneeded pairs.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Interaction between collider types](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collider-interactions/collider-types-interaction)
- [Unity: Rigidbody.collisionDetectionMode](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/collisiondetectionmode)
- [Unity: Rigidbody.interpolation](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/rigidbody/interpolation)
