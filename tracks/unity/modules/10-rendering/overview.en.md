---
title: "Rendering"
lang: en
track: unity
kind: module
doc: overview
slug: 10-rendering
part: 2
levels: [1, 2, 3, 4]
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Rendering

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A frame is built by a **render pipeline**: usually **URP** (a wide range of platforms) or **HDRP** (high-end graphics). The look of an object is set by a **material** and a shader, the picture by cameras and lights.

## Key ideas

- The pipeline is chosen early
- A material is a shader and values
- Material copies are expensive
- Count calls and overdraw
- Measure on the device

## Minimal example

```csharp
// A model of why materials matter: the renderer switches state between different ones.
string[] mixed = ["rock", "wood", "rock", "wood", "rock", "wood", "rock", "wood"];
Console.WriteLine($"mixed order:          {Switches(mixed)} state changes");
Console.WriteLine($"sorted by material:   {Switches(mixed.Order().ToArray())} state changes");
Console.WriteLine($"one atlas material:   {Switches(mixed.Select(_ => "atlas").ToArray())} state changes");

static int Switches(string[] draws) => draws.Where((m, i) => i == 0 || m != draws[i - 1]).Count();
```

```text
mixed order:          8 state changes
sorted by material:   2 state changes
one atlas material:   1 state changes
```

## When you need this

- **Always:** the pipeline choice defines a project.
- **2D games:** URP with the 2D renderer.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | camera and materials |
| [2. Advanced](advanced.en.md) | pipelines, calls, light |
| [3. Expert](expert.en.md) | frame order, bottlenecks |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Shaders](../15-shaders/overview.en.md)
- [Performance](../13-performance/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
- [Track glossary](../../glossary.en.md)
