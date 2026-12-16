---
title: "Rendering: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Rendering: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## A frame step by step

Culling the invisible (frustum and occlusion culling) → opaque → sky → transparent → post-processing → UI. Transparent objects are drawn far to near, and they are more expensive because pixels are redrawn.

## Extending the pipeline

In URP own passes are added through Renderer Features.

## Who is slow

The CPU (many calls, scripts) or the GPU (pixels, shaders): lower the resolution, and if the frame got faster, the matter is pixels.

## Reference

| Term | Meaning |
|---|---|
| draw call | a command to draw |
| overdraw | a pixel drawn several times |
| mipmap | reduced copies of a texture |
| LOD | simplified models far away |
| occlusion culling | not drawing the hidden |

## Gotchas

### Gotcha 1. `renderer.material` in `Update`

Material copies and lost batching.

### Gotcha 2. Pink materials

The shader does not fit the pipeline.

### Gotcha 3. Much transparency

Overdraw kills mobile GPUs.

## Code review checklist

- [ ] The pipeline is chosen deliberately
- [ ] No accidental material copies
- [ ] Textures have mipmaps and compression
- [ ] Light is baked where possible
- [ ] LOD for distant objects
- [ ] Checked on the target device

## Interview questions

**1. URP against HDRP?**

<details><summary>Answer</summary>

Platform coverage against quality.

</details>

**2. What is a draw call?**

<details><summary>Answer</summary>

A command to the GPU to draw a mesh.

</details>

**3. Trick: what does `renderer.material` do?**

<details><summary>Answer</summary>

Creates a copy of the material.

</details>

**4. What is overdraw?**

<details><summary>Answer</summary>

Drawing a pixel repeatedly.

</details>

**5. Why mipmaps?**

<details><summary>Answer</summary>

Fewer artifacts and less memory when sampling far away.

</details>

**6. Why are transparent objects expensive?**

<details><summary>Answer</summary>

Sorting and redrawing.

</details>

**7. What is occlusion culling?**

<details><summary>Answer</summary>

Cutting off hidden objects.

</details>

**8. Baked against dynamic light?**

<details><summary>Answer</summary>

Cheap at run time against flexible.

</details>

**9. How to tell CPU from GPU?**

<details><summary>Answer</summary>

The Profiler; lower the resolution.

</details>

**10. What is instancing?**

<details><summary>Answer</summary>

Many copies in one call.

</details>

## Cheat sheet

```text
URP (broad) / HDRP (high end), not interchangeable
renderer.material clones; use MaterialPropertyBlock
cut draw calls and overdraw
bake lights where you can
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity: Render pipelines](https://docs.unity.com/en-us/engine/current/manual)
- [Unity: What's new in 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67)
