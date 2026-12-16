---
title: "Animation and audio"
lang: en
track: unity
kind: module
doc: overview
slug: 09-animation-and-audio
part: 2
levels: [1, 2, 3, 4]
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Animation and audio

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The **Animator** switches clips by a state machine and parameters, **Timeline** assembles scenes over time, the **Audio Mixer** controls groups of sounds.

## Key ideas

- Animation is a state machine
- Parameters drive transitions
- Exit Time affects the feel
- Volume is logarithmic
- Timed scenes are Timeline

## Minimal example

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

## When you need this

- **Animator:** characters with states.
- **Code or tweens:** simple movements and interface.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Animator and sound |
| [2. Advanced](advanced.en.md) | transitions, blending, the mixer |
| [3. Expert](expert.en.md) | cost, root motion, import |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: rendering](../10-rendering/overview.en.md)
- [Asynchrony](../08-async/overview.en.md)
- [Finite automata](../../../theory-of-computation/overview.en.md)
- [Track glossary](../../glossary.en.md)
