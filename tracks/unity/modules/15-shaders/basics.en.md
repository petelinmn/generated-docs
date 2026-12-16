---
title: "Shaders: basics"
lang: en
track: unity
kind: module
doc: basics
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Shaders: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Rendering](../10-rendering/overview.en.md) · **Time:** ~3 h

The module is about what the graphics card computes. 

> ⚠️ Verify: the fragments using the Unity API were checked against the documentation but were not run in the Unity editor. The plain C# models (the `*.cs` files with output) were run on .NET SDK 11; they show the principle, not the engine code.

## Fragment by fragment

The same code runs for every pixel independently. A model of a lit sphere:

```csharp
// A model of a fragment shader: the same function runs for every pixel.
const int Width = 24, Height = 8;
var shades = " .:-=+*#";
for (var y = 0; y < Height; y++)
{
    var line = "";
    for (var x = 0; x < Width; x++)
    {
        // uv in 0..1, the light comes from the left
        double u = (x + 0.5) / Width * 2 - 1, v = (y + 0.5) / Height * 2 - 1;
        var z2 = 1 - u * u - v * v;
        if (z2 < 0) { line += " "; continue; }               // discard: outside the sphere
        var diffuse = Math.Max(0, -0.7 * u - 0.2 * v + 0.7 * Math.Sqrt(z2));
        line += shades[(int)Math.Round(Math.Min(diffuse, 1) * (shades.Length - 1))];
    }
    Console.WriteLine(line.TrimEnd());
}
```

```text
      =++===--::.
   *******++===-::.
 *######***++==--::.
*#######***++==--::.
**####****++===-::..
 +*****++++==--::..
   ==+=====--::..
      :::::..
```

## Shader Graph

Nodes are connected visually: texture → multiply by a color → Base Color. Graph properties are visible in the material.

## What to remember

- A program on the GPU
- Pixels are independent
- Light is vector geometry
- Samples cost
- Watch variants

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Unity: Shader Graph](https://docs.unity3d.com/Packages/com.unity.shadergraph@latest)
- [Unity: Writing shaders](https://docs.unity.com/en-us/engine/current/manual)
