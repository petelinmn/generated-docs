---
title: "Input"
lang: en
track: unity
kind: module
doc: overview
slug: 05-input
part: 1
levels: [1, 2, 3, 4]
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Input

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The **Input System** separates **actions** ("jump") from devices (a key, a gamepad button). The code reads actions, and bindings change without editing scripts.

## Key ideas

- Actions are separated from devices
- Bindings are configurable
- One-off presses belong to a frame
- Subscriptions are symmetric
- An intent is easy to test

## Minimal example

```csharp
// A model of why a key press read in FixedUpdate gets lost or doubled.
const double Fixed = 0.02;
var frames = new (double Duration, bool Pressed)[]
{
    (0.008, false), (0.008, true), (0.008, false),   // pressed in a frame without a physics step
    (0.008, false), (0.050, true), (0.008, false),   // pressed in a long frame with several steps
};

double accumulator = 0;
var frame = 0;
foreach (var (duration, pressed) in frames)
{
    frame++;
    accumulator += duration;
    int steps = 0, jumps = 0;
    while (accumulator >= Fixed - 1e-9) { accumulator -= Fixed; steps++; if (pressed) jumps++; }
    if (pressed) Console.WriteLine($"press in frame {frame}: {steps} physics step(s), read in FixedUpdate -> {jumps} jump(s)");
}

// the fix: remember the press in Update and consume it in FixedUpdate
accumulator = 0;
var requested = false;
var total = 0;
foreach (var (duration, pressed) in frames)
{
    requested |= pressed;                              // Update
    accumulator += duration;
    while (accumulator >= Fixed - 1e-9)                // FixedUpdate
    {
        accumulator -= Fixed;
        if (requested) { total++; requested = false; }
    }
}
Console.WriteLine($"buffered in Update: {total} jumps for 2 presses");
```

```text
press in frame 2: 0 physics step(s), read in FixedUpdate -> 0 jump(s)
press in frame 5: 3 physics step(s), read in FixedUpdate -> 3 jump(s)
buffered in Update: 2 jumps for 2 presses
```

## When you need this

- **Needed:** any game with controls.
- **Especially:** several platforms and devices.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | actions and bindings |
| [2. Advanced](advanced.en.md) | input and physics, phases |
| [3. Expert](expert.en.md) | layouts, multiplayer, tests |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: UI](../06-ui/overview.en.md)
- [Physics](../04-physics/overview.en.md)
- [Multiplayer](../16-multiplayer/overview.en.md)
- [Track glossary](../../glossary.en.md)
