---
title: "Quiz: Browser rendering"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Quiz: Browser rendering

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens after changing only `color`?

- A) layout and paint
- B) style, paint, composite
- C) compositing only
- D) nothing

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How much time per frame at 60 Hz?

<details><summary>Answer</summary>

About 16.7 ms.

</details>

## 3. 🟢 What causes layout?

- [ ] A) `offsetWidth` after a write
- [ ] B) `textContent`
- [ ] C) `getBoundingClientRect` after a write
- [ ] D) `childElementCount`

<details><summary>Answer</summary>

**A, C.**

</details>

## 4. 🟢 What to move an element with in an animation?

<details><summary>Answer</summary>

`transform`.

</details>

## 5. 🟡 What prints first: `microtask` or `rAF 1`?

<details><summary>Answer</summary>

`microtask`.

</details>

## 6. 🟡 How to yield inside a long loop?

<details><summary>Answer</summary>

`scheduler.yield()` or `setTimeout`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the mistake

```js
for (const c of cards) c.style.height = box.offsetHeight + 'px';
```

<details><summary>Answer</summary>

The height must be read once before the loop.

</details>

## 8. 🟡 What does the compositor thread do when the main one is busy?

<details><summary>Answer</summary>

Continues `transform`/`opacity` animations and scrolling without blocking handlers.

</details>

## 9. 🔴 Is `requestAnimationFrame` called in a hidden tab?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to find the cause of scroll jank?

<details><summary>Key points of a good answer</summary>

- record a Performance profile;
- find long tasks and forced layouts;
- check scroll handlers and expensive paint.

</details>
