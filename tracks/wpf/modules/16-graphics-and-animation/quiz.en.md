---
title: "Quiz: Graphics and animation"
lang: en
track: wpf
kind: module
doc: quiz
slug: 16-graphics-and-animation
part: 3
tags: [wpf, graphics, geometry, animation, storyboard]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: Graphics and animation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `Path.Data` describe?

<details><summary>Answer</summary>

The geometry of an outline. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does an animation do after it ends by default?

<details><summary>Answer</summary>

Holds the value. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you remove an animation?

<details><summary>Answer</summary>

`BeginAnimation(property, null)`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What do you animate to move an element?

- A) `Margin`
- B) `TranslateTransform`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟢 What is easing?

<details><summary>Answer</summary>

A function of non-uniform progress over time. → [Basics](basics.en.md)

</details>

## 6. 🟡 An element of the `Values` array changed. Is the chart repainted?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What enables repainting on a property change?

<details><summary>Answer</summary>

`AffectsRender`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many visual children has an element drawing in `OnRender`?

<details><summary>Answer</summary>

Zero unless it has its own. → [Advanced](advanced.en.md)

</details>

## 9. 🟡 How do you make an image of an element?

<details><summary>Answer</summary>

`RenderTargetBitmap`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 A brush is frozen. Can its color be animated?

<details><summary>Answer</summary>

No, only a copy. → [Expert](expert.en.md)

</details>

## 11. 🔴 How do you draw 10,000 selectable points?

<details><summary>Key points of a good answer</summary>

- `DrawingVisual`s in a custom host;
- hit testing with `VisualTreeHelper.HitTest`.

</details>
