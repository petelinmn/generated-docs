---
title: "Input: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Input: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Scripting and the life cycle](../03-scripting-and-lifecycle/overview.en.md) · **Time:** ~2 h

The module is about actions, bindings and reading input. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Actions

In current versions the package is part of the editor (a core package). Project actions are described in the editor and divided into **maps** (`Player`, `UI`).

```csharp
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    private InputAction _move, _jump;

    void Awake()
    {
        _move = InputSystem.actions.FindAction("Move");
        _jump = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {
        Vector2 direction = _move.ReadValue<Vector2>();
        if (_jump.WasPressedThisFrame()) { /* jump */ }
    }
}
```

## Bindings

One action has several bindings: `WASD` and the left stick. A **composite** binding assembles a vector from four keys.

## What to remember

- Actions are separated from devices
- Bindings are configurable
- One-off presses belong to a frame
- Subscriptions are symmetric
- An intent is easy to test

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
