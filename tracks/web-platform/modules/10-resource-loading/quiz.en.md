---
title: "Quiz: Resource loading"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Resource loading

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What blocks the first view by default?

- A) images
- B) CSS in `head`
- C) a `defer` script
- D) `prefetch`

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is `loading="lazy"` for?

<details><summary>Answer</summary>

To postpone loading what is far from the screen.

</details>

## 3. 🟢 Does the main image need `lazy`?

<details><summary>Answer</summary>

No.

</details>

## 4. 🟢 Why `width` and `height` on `img`?

<details><summary>Answer</summary>

To reserve space.

</details>

## 5. 🟡 Which hint opens a connection to a CDN in advance?

<details><summary>Answer</summary>

`preconnect`.

</details>

## 6. 🟡 Select the correct statements

- [ ] A) `preload` executes a script.
- [ ] B) `preload` requires `as`.
- [ ] C) `media="print"` does not block screen rendering.
- [ ] D) `@import` speeds up style loading.

<details><summary>Answer</summary>

**B, C.**

</details>

## 7. 🟡 Find the mistake: `<link rel="preload" href="t.woff2" as="font">`

<details><summary>Answer</summary>

No `crossorigin`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to load a module only on click?

<details><summary>Answer</summary>

`await import(...)`.

</details>

## 9. 🔴 What is `103 Early Hints`?

<details><summary>Answer</summary>

A preliminary response with hints before the main one.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to reduce the time to first view?

<details><summary>Key points of a good answer</summary>

- fewer blocking resources and a shorter chain;
- a fast server response, compression, cache;
- hints after measuring.

</details>
