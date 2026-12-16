---
title: "Quiz: shaders"
lang: en
track: unity
kind: module
doc: quiz
slug: 15-shaders
part: 3
tags: [unity, shaders, shader-graph, hlsl, lighting]
status: draft
updated: 2026-12-16
---

# Quiz: shaders

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a fragment shader compute?

- A) Physics
- B) Sound
- C) A pixel color
- D) The camera position

<details><summary>Answer</summary>

**C.** A fragment.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to make a shader without code?

- A) Animator
- B) Timeline
- C) Profiler
- D) Shader Graph

<details><summary>Answer</summary>

**D.** Nodes.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where is the sphere lighter in the model?

- A) On the left
- B) On the right
- C) Equally everywhere
- D) At the bottom

<details><summary>Answer</summary>

**A.** Light from the left.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `discard` mean in the model?

- A) A repeat
- B) The pixel is not drawn
- C) An error
- D) White

<details><summary>Answer</summary>

**B.** Outside the sphere.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is UV?

- A) A normal
- B) Depth
- C) Texture coordinates
- D) A color

<details><summary>Answer</summary>

**C.** 0..1.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is proportional to the cosine of the angle?

- A) Size
- B) Time
- C) Transparency
- D) Diffuse light

<details><summary>Answer</summary>

**D.** Lambert.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why are mobiles sensitive?

- A) A weak GPU and fill rate
- B) No shaders
- C) No textures
- D) No screen

<details><summary>Answer</summary>

**A.** Pixels.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is `SubShader`?

- A) A camera
- B) A ShaderLab part for a target
- C) A scene
- D) A prefab

<details><summary>Answer</summary>

**B.** Variants for devices.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where does the variant explosion come from?

- A) Screen size
- B) The number of cameras
- C) Keyword combinations
- D) The vertex count

<details><summary>Answer</summary>

**C.** 2^n.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why `half`?

- A) More exact
- B) Mandatory
- C) For integers
- D) Cheaper where precision is enough

<details><summary>Answer</summary>

**D.** Performance.
→ [Expert](expert.en.md)

</details>
