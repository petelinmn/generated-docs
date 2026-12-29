---
title: "Quiz: GDI+ drawing"
lang: en
track: winforms
kind: module
doc: quiz
slug: 12-drawing
part: 2
tags: [winforms, gdi-plus, painting, double-buffering, graphics]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: GDI+ drawing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where is a control drawn?

<details><summary>Answer</summary>

`OnPaint` / `Paint`. → [Basics](basics.en.md)

</details>

## 2. 🟢 How do you request a repaint?

<details><summary>Answer</summary>

`Invalidate()`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What removes flicker?

<details><summary>Answer</summary>

`DoubleBuffered = true`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What draws lines?

<details><summary>Answer</summary>

`Pen`. → [Basics](basics.en.md)

</details>

## 5. 🟢 Do you dispose `Brushes.Red`?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 6. 🟡 What will the collector not release after `GetHbitmap`?

<details><summary>Answer</summary>

The GDI `HBITMAP` object. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you undo a coordinate transform?

<details><summary>Answer</summary>

`Save` / `Restore`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What draws text like standard controls?

<details><summary>Answer</summary>

`TextRenderer`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is `WM_PAINT`?

<details><summary>Answer</summary>

The message asking to repaint. → [Expert](expert.en.md)

</details>

## 10. 🔴 What does `Refresh` do?

<details><summary>Answer</summary>

`Invalidate` + `Update`. → [Expert](expert.en.md)

</details>
