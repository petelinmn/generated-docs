---
title: "Shaders: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Shaders: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Variants

Keywords produce shader **variants**; combinations grow exponentially and increase the build and load time. Unneeded ones are stripped.

## Branches and precision

`half` where the precision is enough pays off on mobile. Branches on constant values are cheaper than on per-pixel ones.

## Compute shaders

General-purpose computations on the GPU: particles, simulations.

## Debugging

The Frame Debugger shows passes and property values.

## Reference

| Stage | Input | Output |
|---|---|---|
| vertex | a mesh vertex | a screen position |
| rasterization | a triangle | fragments |
| fragment | a fragment | a color |

| Type | Precision |
|---|---|
| `float` | 32 bits |
| `half` | 16 bits |

## Gotchas

### Gotcha 1. A pink material

The shader did not compile or is not for this pipeline.

### Gotcha 2. `discard` and transparency

They switch off early depth tests on some devices.

### Gotcha 3. Thousands of variants

A long build and stutters on loading.

## Code review checklist

- [ ] A minimum of texture samples
- [ ] Precision is chosen
- [ ] Variants are under control
- [ ] Compatible with the pipeline
- [ ] Checked on the target GPU
- [ ] The SRP Batcher is supported

## Interview questions

**1. Vertex against fragment?**

<details><summary>Answer</summary>

Vertex positions against pixel colors.

</details>

**2. What is Shader Graph?**

<details><summary>Answer</summary>

A visual shader editor.

</details>

**3. Trick: can a pixel know its neighbor?**

<details><summary>Answer</summary>

Not directly: it is computed independently.

</details>

**4. What is UV?**

<details><summary>Answer</summary>

Coordinates on a texture.

</details>

**5. What is a normal?**

<details><summary>Answer</summary>

The direction of a surface.

</details>

**6. Why are variants dangerous?**

<details><summary>Answer</summary>

They grow combinatorially.

</details>

**7. What is ShaderLab?**

<details><summary>Answer</summary>

Unity's wrapper over shader code.

</details>

**8. Why a compute shader?**

<details><summary>Answer</summary>

Computations outside drawing.

</details>

**9. Why is transparency expensive?**

<details><summary>Answer</summary>

Overdraw.

</details>

**10. `half` against `float`?**

<details><summary>Answer</summary>

Speed against precision.

</details>

## Cheat sheet

```text
vertex -> rasterize -> fragment
same code per pixel, independent
diffuse = max(0, dot(n, l))
watch variants and overdraw
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Shader Graph](https://docs.unity3d.com/Packages/com.unity.shadergraph@latest)
- [Unity: Writing shaders](https://docs.unity.com/en-us/engine/current/manual)
