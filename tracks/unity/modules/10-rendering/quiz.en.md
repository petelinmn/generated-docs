---
title: "Quiz: rendering"
lang: en
track: unity
kind: module
doc: quiz
slug: 10-rendering
part: 2
tags: [unity, rendering, urp, hdrp, material, lighting, camera]
status: draft
updated: 2026-12-16
---

# Quiz: rendering

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a material?

- A) A model
- B) A camera
- C) A script
- D) A shader and its values

<details><summary>Answer</summary>

**D.** The look of a surface.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where on screen is the distant point?

- A) Closer to the center
- B) Farther from the center
- C) The same place
- D) Off screen

<details><summary>Answer</summary>

**A.** Perspective.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What about a point behind the camera?

- A) Enlarged
- B) It is not projected
- C) It is mirrored
- D) In the center

<details><summary>Answer</summary>

**B.** w ≤ 0.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 A pipeline for mobile?

- A) Neither
- B) Both equally
- C) URP
- D) HDRP

<details><summary>Answer</summary>

**C.** Wide coverage.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many changes in the mixed order?

- A) 2
- B) 1
- C) 4
- D) 8

<details><summary>Answer</summary>

**D.** A different one each time.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does an atlas do?

- A) One material for different objects
- B) Always doubles memory
- C) Switches light off
- D) Speeds up physics

<details><summary>Answer</summary>

**A.** Fewer switches.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to set the color of one object without a copy?

- A) A tag
- B) `MaterialPropertyBlock`
- C) `renderer.material`
- D) `sharedMaterial.color`

<details><summary>Answer</summary>

**B.** Per-object values.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does editing `sharedMaterial` change?

- A) Nothing
- B) The camera
- C) Everyone who uses it
- D) Only one object

<details><summary>Answer</summary>

**C.** A shared asset.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 The frame got faster at low resolution. What does it mean?

- A) A CPU bottleneck
- B) Little memory
- C) The network
- D) A GPU pixel bottleneck

<details><summary>Answer</summary>

**D.** It depends on pixels.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why are transparent objects drawn far first?

- A) For correct blending
- B) It is always faster
- C) Because of physics
- D) For shadows

<details><summary>Answer</summary>

**A.** Order matters.
→ [Expert](expert.en.md)

</details>
