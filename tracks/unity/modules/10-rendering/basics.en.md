---
title: "Rendering: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Rendering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [GameObjects and components](../02-gameobjects-and-components/overview.en.md) · **Time:** ~3 h

The module is about pipelines, materials, light and the cost of a frame. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Camera and projection

A vertex goes through transformations: model → view → projection → screen. A model:

```csharp
// A model of what a vertex shader does: model -> view -> projection -> screen.
using System.Numerics;

var view = Matrix4x4.CreateLookAt(new Vector3(0, 0, 10), Vector3.Zero, Vector3.UnitY);
var projection = Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI / 3, 16f / 9, 0.3f, 100f);

foreach (var point in new[] { new Vector3(2, 1, 0), new Vector3(2, 1, -10), new Vector3(2, 1, 20) })
{
    var clip = Vector4.Transform(new Vector4(point, 1), view * projection);
    if (clip.W <= 0) { Console.WriteLine($"z {point.Z,3}: behind the camera"); continue; }
    var x = (clip.X / clip.W + 1) / 2 * 1920;
    var y = (1 - clip.Y / clip.W) / 2 * 1080;
    Console.WriteLine($"z {point.Z,3}: screen ({x:0}, {y:0})");
}
```

```text
z   0: screen (1147, 446)
z -10: screen (1054, 493)
z  20: behind the camera
```

A distant point projects closer to the center: that is perspective.

## A material

A material = a shader + values (color, textures, smoothness). Changing one shared material changes all objects with it.

```csharp
var block = new MaterialPropertyBlock();   // per-object values without a new material
block.SetColor("_BaseColor", Color.red);
GetComponent<Renderer>().SetPropertyBlock(block);
```

Accessing `renderer.material` creates a **copy** of the material.

## What to remember

- The pipeline is chosen early
- A material is a shader and values
- Material copies are expensive
- Count calls and overdraw
- Measure on the device

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Render pipelines](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
