---
title: "Scripting and the life cycle: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Scripting and the life cycle: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The fixed step

```csharp
// A model of the frame loop: FixedUpdate runs on a fixed step, Update once per frame.
const double Fixed = 0.02;       // fixed timestep, seconds
const double MaxDelta = 0.1;     // the clamp that stops the "spiral of death"

double accumulator = 0;
foreach (var frameTime in new[] { 0.016, 0.016, 0.050, 0.007, 0.500 })
{
    var delta = Math.Min(frameTime, MaxDelta);
    accumulator += delta;
    var steps = 0;
    while (accumulator >= Fixed - 1e-9) { accumulator -= Fixed; steps++; }   // FixedUpdate
    Console.WriteLine($"frame {frameTime * 1000,3:0} ms -> FixedUpdate x{steps}, Update x1 (deltaTime {delta * 1000:0} ms)");
}
```

```text
frame  16 ms -> FixedUpdate x0, Update x1 (deltaTime 16 ms)
frame  16 ms -> FixedUpdate x1, Update x1 (deltaTime 16 ms)
frame  50 ms -> FixedUpdate x3, Update x1 (deltaTime 50 ms)
frame   7 ms -> FixedUpdate x0, Update x1 (deltaTime 7 ms)
frame 500 ms -> FixedUpdate x5, Update x1 (deltaTime 100 ms)
```

In one frame `FixedUpdate` may run not at all or several times. A long frame is capped: otherwise physics could not catch up and frames would get even longer.

> ⚠️ Verify: the values of `Fixed Timestep` (0.02 s) and `Maximum Allowed Timestep` in the model are taken as an example; look at the Time settings of your project.

## What goes where

- Forces and `Rigidbody` movement go to `FixedUpdate`.
- Reading input goes to `Update`.
- The camera follow goes to `LateUpdate`.

## Serialization

Values of `public` and `[SerializeField]` fields are stored in the scene or prefab and **override** the initializer in code. Changing a default in the script does not change existing objects.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
- [Unity: Fixed updates](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-time-and-frame-rate/fixed-updates)
- [Unity: Time.maximumDeltaTime](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time/maximumdeltatime)
