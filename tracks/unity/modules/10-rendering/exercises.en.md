---
title: "Exercises: rendering"
lang: en
track: unity
kind: module
doc: exercises
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
status: draft
updated: 2026-12-16
---

# Exercises: rendering

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A color

Paint one of two objects sharing a material.

<details><summary>Hint</summary>

A property block.

</details>

<details><summary>Solution</summary>

```csharp
var block = new MaterialPropertyBlock();
block.SetColor("_BaseColor", Color.green);
renderer.SetPropertyBlock(block);
```

</details>

## 2. LOD

What to set up for distant trees?

<details><summary>Hint</summary>

A group.

</details>

<details><summary>Solution</summary>

A `LOD Group` with a simplified model and, far away, switching off.

</details>

## 3. Diagnosis

How to tell the CPU from the GPU?

<details><summary>Hint</summary>

Resolution and the Profiler.

</details>

<details><summary>Solution</summary>

Compare CPU and GPU time in the Profiler; lower the resolution and see whether the frame time changed.

</details>
