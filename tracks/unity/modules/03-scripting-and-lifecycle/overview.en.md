---
title: "Scripting and the life cycle"
lang: en
track: unity
kind: module
doc: overview
slug: 03-scripting-and-lifecycle
part: 1
levels: [1, 2, 3, 4]
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Scripting and the life cycle

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A script component inherits `MonoBehaviour`, and the engine calls its methods at set moments. **`Update`** runs once per frame, **`FixedUpdate`** on a fixed step.

## Key ideas

- The engine calls your methods
- `Awake` for itself, `Start` for links
- Physics lives on a fixed step
- Speeds are multiplied by `deltaTime`
- The inspector overrides the code

## Minimal example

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

## When you need this

- **Always:** every script lives by these events.
- **Mass objects:** one manager instead of thousands of `Update`.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a script, the order, deltaTime |
| [2. Advanced](advanced.en.md) | the fixed step and serialization |
| [3. Expert](expert.en.md) | order between objects, statics |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: physics](../04-physics/overview.en.md)
- [Asynchrony](../08-async/overview.en.md)
- [Track glossary](../../glossary.en.md)
