---
title: "Animation and audio: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Animation and audio: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [GameObjects and components](../02-gameobjects-and-components/overview.en.md) · **Time:** ~3 h

The module is about character animation, staged scenes and sound. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Animator

A clip is a change of properties over time. An **Animator Controller** is states and transitions with conditions on parameters.

```csharp
public class CharacterAnimation : MonoBehaviour
{
    private static readonly int Speed = Animator.StringToHash("Speed");
    [SerializeField] private Animator animator;

    public void SetSpeed(float value) => animator.SetFloat(Speed, value);
}
```

```csharp
// A model of an Animator state machine: parameters drive transitions between states.
var speed = 0.0;
var grounded = true;
var state = "Idle";

var transitions = new (string From, string To, Func<bool> When)[]
{
    ("Idle", "Run",  () => speed > 0.1),
    ("Run",  "Idle", () => speed <= 0.1),
    ("Idle", "Jump", () => !grounded),
    ("Run",  "Jump", () => !grounded),
    ("Jump", "Idle", () => grounded),
};

foreach (var (s, g) in new[] { (0.0, true), (3.0, true), (3.0, false), (3.0, true), (3.0, true), (0.0, true) })
{
    (speed, grounded) = (s, g);
    var next = transitions.FirstOrDefault(t => t.From == state && t.When()).To;   // at most one per frame
    if (next is not null) state = next;
    Console.WriteLine($"speed {speed:0} grounded {(grounded ? "yes" : "no "),-3} -> {state}");
}
```

```text
speed 0 grounded yes -> Idle
speed 3 grounded yes -> Run
speed 3 grounded no  -> Jump
speed 3 grounded yes -> Idle
speed 3 grounded yes -> Run
speed 0 grounded yes -> Idle
```

## Sound

An `AudioSource` plays an `AudioClip`, the `AudioListener` hears (usually on the camera).

```csharp
source.PlayOneShot(clip);      // may overlap with itself
```

## What to remember

- Animation is a state machine
- Parameters drive transitions
- Exit Time affects the feel
- Volume is logarithmic
- Timed scenes are Timeline

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Animation](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Audio Mixer](https://docs.unity.com/en-us/engine/current/manual)
