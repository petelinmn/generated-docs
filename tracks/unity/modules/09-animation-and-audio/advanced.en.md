---
title: "Animation and audio: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Animation and audio: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Transitions

A transition has a blend duration and an **Exit Time**. With Exit Time on the character waits for the clip to end and feels "mushy".

## Blending and layers

A **Blend Tree** blends walking and running by a parameter. Layers with a mask allow shooting with the upper body while running.

## Volume in the mixer

```csharp
// A slider is linear, an audio mixer works in decibels.
foreach (var slider in new[] { 1.0, 0.5, 0.25, 0.1, 0.0001 })
    Console.WriteLine($"slider {slider,6:0.####} -> {20 * Math.Log10(slider),6:0.0} dB");
```

```text
slider      1 ->    0.0 dB
slider    0.5 ->   -6.0 dB
slider   0.25 ->  -12.0 dB
slider    0.1 ->  -20.0 dB
slider 0.0001 ->  -80.0 dB
```

A slider is converted to decibels before being passed to the mixer:

```csharp
mixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
```

## Timeline

Animation, audio and activation tracks on a common time: cutscenes and intros.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Animation](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: Audio Mixer](https://docs.unity.com/en-us/engine/current/manual)
