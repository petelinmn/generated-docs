---
title: "Shaders"
lang: en
track: unity
kind: module
doc: overview
slug: 15-shaders
part: 3
levels: [1, 2, 3, 4]
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Shaders

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **shader** is a program for the graphics card. The **vertex** one transforms vertices, the **fragment** one computes a pixel color. They are written as a graph (**Shader Graph**) or in **HLSL**.

## Key ideas

- A program on the GPU
- Pixels are independent
- Light is vector geometry
- Samples cost
- Watch variants

## Minimal example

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

## When you need this

- **Needed:** a special look, effects, optimization.
- **Usually enough:** the pipeline's standard shaders.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | pixel by pixel, Shader Graph |
| [2. Advanced](advanced.en.md) | HLSL, light, cost |
| [3. Expert](expert.en.md) | variants, precision, compute |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: multiplayer](../16-multiplayer/overview.en.md)
- [Performance](../13-performance/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
- [Track glossary](../../glossary.en.md)
