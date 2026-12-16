---
title: "Rendering: advanced theory"
lang: en
track: unity
kind: module
doc: advanced
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Rendering: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Choosing a pipeline

| | URP | HDRP |
|---|---|---|
| platforms | mobile, PC, consoles, XR | powerful PCs and consoles |
| goal | performance and flexibility | realism |

Shaders and materials of different pipelines are incompatible: the choice is made at the start of a project.

> ⚠️ Verify: the status of the Built-in Render Pipeline in your Unity version; new projects take URP or HDRP.

## Draw calls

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

State changes cost CPU time. The SRP Batcher, GPU instancing, static batching and atlases help.

## Light

Baked light (lightmaps) is cheap at run time, dynamic light is flexible and expensive. Shadows and the number of lights are set in the pipeline settings.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Render pipelines](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
