---
title: "Input: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Input: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Input and physics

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

A press "this frame" belongs to a frame: in `FixedUpdate` it is lost or fires several times. Read it in `Update` and pass it to physics through a flag.

> ⚠️ Verify: the input update mode is configurable (including a fixed step); the model shows the behavior when processing is once per frame.

## Action phases

`started`, `performed`, `canceled`. **Interactions** (hold, tap) change when `performed` happens.

```csharp
void OnEnable() => _jump.performed += OnJump;
void OnDisable() => _jump.performed -= OnJump;
```

## Rebinding

User bindings are saved as overrides and loaded at start.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
