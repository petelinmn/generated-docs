---
title: "Quiz: Responsive design"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Responsive design

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens on a phone without `meta viewport`?

- A) the page does not open
- B) the width is about 980px, everything shrinks
- C) styles switch off
- D) nothing

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to keep an image inside its parent?

<details><summary>Answer</summary>

`max-width: 100%; height: auto`.

</details>

## 3. 🟢 What is `clamp(20px, 5vw, 40px)` at width 600?

<details><summary>Answer</summary>

30px.

</details>

## 4. 🟢 What is mobile first?

<details><summary>Answer</summary>

Styles for the narrow screen first.

</details>

## 5. 🟡 What does `@container` look at?

<details><summary>Answer</summary>

The nearest container ancestor.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select the correct statements

- [ ] A) A container can style itself by its own query.
- [ ] B) `(hover: hover)` says hovering exists.
- [ ] C) `dvh` accounts for collapsing bars.
- [ ] D) Window width says a finger is used.

<details><summary>Answer</summary>

**B, C.**

</details>

## 7. 🟡 What is `prefers-reduced-motion` for?

<details><summary>Answer</summary>

To reduce animation for those whom motion disturbs.

</details>

## 8. 🟡 Find the mistake: `@media (width >= var(--tablet))`

<details><summary>Answer</summary>

Variables do not work in a condition.

</details>

## 9. 🔴 What is `em` counted from inside a media query?

<details><summary>Answer</summary>

The browser's initial font size.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How does the layout viewport differ from the visual one?

<details><summary>Key points of a good answer</summary>

- layout is computed from the first;
- the second is the visible part under zoom and keyboard.

</details>
