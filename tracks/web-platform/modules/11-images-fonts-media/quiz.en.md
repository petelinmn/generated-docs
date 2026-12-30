---
title: "Quiz: Images, fonts and media"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 11-images-fonts-media
part: 2
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Images, fonts and media

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which format for a logo of simple shapes?

- A) JPEG
- B) SVG
- C) GIF
- D) BMP

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What reserves space for an image?

<details><summary>Answer</summary>

`width` and `height` (or `aspect-ratio`).

</details>

## 3. 🟢 What does `font-display: swap` show?

<details><summary>Answer</summary>

The fallback at once, then the swap.

</details>

## 4. 🟢 Does video need captions?

<details><summary>Answer</summary>

Yes, for those who cannot hear or watch without sound.

</details>

## 5. 🟡 A 360px window, DPR 3, `sizes="100vw"`, files 400/800/1600. What does Edge choose?

<details><summary>Answer</summary>

1600.

</details>

## 6. 🟡 Which `source` does `picture` take?

<details><summary>Answer</summary>

The first matching by `media` and `type`.

</details>

## 7. 🟡 Find the mistake: `srcset="a.jpg 400px, b.jpg 800px"`

<details><summary>Answer</summary>

Descriptors are written `400w` and `800w`.

</details>

## 8. 🟡 What is `unicode-range` for?

<details><summary>Answer</summary>

To load a subset only when needed.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Must the browser download a smaller file after the window narrows?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to reduce the jump on font swap?

<details><summary>Key points of a good answer</summary>

- fit a fallback with `size-adjust` and metric overrides;
- or `font-display: optional`;
- load the font early.

</details>
