---
title: "Exercises: shaders"
lang: en
track: unity
kind: module
doc: exercises
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
status: draft
updated: 2026-12-16
---

# Exercises: shaders

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A color

Multiply a texture by a color in the graph.

<details><summary>Hint</summary>

Multiply.

</details>

<details><summary>Solution</summary>

Sample Texture 2D → Multiply with Color → Base Color.

</details>

## 2. Blinking

How to make an object pulse?

<details><summary>Hint</summary>

Time.

</details>

<details><summary>Solution</summary>

A Time node → Sine → Remap into 0..1 → multiply into Emission.

</details>

## 3. A calculation

How many variants do 5 independent keywords give?

<details><summary>Hint</summary>

2^n.

</details>

<details><summary>Solution</summary>

32.

</details>
