---
title: "Scripting and the life cycle: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Scripting and the life cycle: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [GameObjects and components](../02-gameobjects-and-components/overview.en.md), [C#](../../../csharp/overview.en.md) · **Time:** ~3 h

The module is about life cycle events, time and serialization. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## A script

```csharp
public class Spinner : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 90f;   // visible in the Inspector

    void Update() => transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
}
```

The file name must match the class name.

## The order of events

| Method | When |
|---|---|
| `Awake` | when the object is created; initializing itself |
| `OnEnable` | on enabling |
| `Start` | before the first frame of the component; links with others |
| `FixedUpdate` | on the physics step |
| `Update` | once per frame |
| `LateUpdate` | after all `Update`; for example a camera |
| `OnDisable`, `OnDestroy` | disabling and destruction |

## deltaTime

```csharp
// Moving "per frame" depends on the frame rate; moving "per second" does not.
foreach (var fps in new[] { 30, 60, 144 })
{
    double perFrame = 0, perSecond = 0;
    for (var frame = 0; frame < fps; frame++)          // exactly one second of game time
    {
        perFrame += 0.1;                               // position += speed;
        perSecond += 5.0 * (1.0 / fps);                // position += speed * Time.deltaTime;
    }
    Console.WriteLine($"{fps,3} fps: per frame {perFrame:0.0} m, with deltaTime {perSecond:0.0} m");
}
```

```text
 30 fps: per frame 3.0 m, with deltaTime 5.0 m
 60 fps: per frame 6.0 m, with deltaTime 5.0 m
144 fps: per frame 14.4 m, with deltaTime 5.0 m
```

Movement "per frame" depends on the frame rate, so speeds are multiplied by `Time.deltaTime`.

## What to remember

- The engine calls your methods
- `Awake` for itself, `Start` for links
- Physics lives on a fixed step
- Speeds are multiplied by `deltaTime`
- The inspector overrides the code

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Event function execution order](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-update-order/execution-order)
- [Unity: Fixed updates](https://docs.unity.com/en-us/engine/6000.3/manual/scripting/managing-time-and-frame-rate/fixed-updates)
- [Unity: Time.maximumDeltaTime](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/time/maximumdeltatime)
