---
title: "Quiz: DPI and theming"
lang: en
track: winforms
kind: module
doc: quiz
slug: 13-dpi-and-theming
part: 2
tags: [winforms, high-dpi, autoscale, dark-mode, theming]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Quiz: DPI and theming

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What scaling is 120 DPI?

<details><summary>Answer</summary>

125%. → [Basics](basics.en.md)

</details>

## 2. 🟢 What DPI are sizes written for with `AutoScaleDimensions = 96, 96`?

<details><summary>Answer</summary>

96. → [Basics](basics.en.md)

</details>

## 3. 🟢 What turns on dark mode?

<details><summary>Answer</summary>

`Application.SetColorMode`. → [Basics](basics.en.md)

</details>

## 4. 🟢 Does `Color.White` follow the theme?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 5. 🟢 Where is the project's DPI mode set?

<details><summary>Answer</summary>

`ApplicationHighDpiMode`. → [Basics](basics.en.md)

</details>

## 6. 🟡 Which mode follows moves between monitors?

<details><summary>Answer</summary>

`PerMonitorV2`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What do you recreate by hand on `DpiChanged`?

<details><summary>Answer</summary>

Cached images, icons, fonts. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you choose a color by theme?

<details><summary>Answer</summary>

`IsDarkModeEnabled`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does a DPI-unaware application get?

<details><summary>Answer</summary>

A virtual 96 DPI and stretching. → [Expert](expert.en.md)

</details>

## 10. 🔴 What does `AutoScaleMode.Font` scale by?

<details><summary>Answer</summary>

Font size. → [Expert](expert.en.md)

</details>
