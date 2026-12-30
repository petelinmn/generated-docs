---
title: "Quiz: Box model and flow"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Box model and flow

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 On-screen width with `width: 100px; padding: 10px; border: 5px solid`?

- A) 100px
- B) 115px
- C) 130px
- D) 120px

<details><summary>Answer</summary>

**C.** 100 + 20 + 10.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 And with `box-sizing: border-box`?

<details><summary>Answer</summary>

100px, the content is 70px.

</details>

## 3. 🟢 The distance between blocks with `margin-bottom: 30px` and `margin-top: 20px`?

<details><summary>Answer</summary>

30px.

</details>

## 4. 🟢 Why does `width` not apply to `a`?

<details><summary>Answer</summary>

It is an inline element; `inline-block` or `block` is needed.

</details>

## 5. 🟡 What is `absolute` counted from?

<details><summary>Answer</summary>

The nearest positioned ancestor.

</details>

## 6. 🟡 Select what creates a stacking context

- [ ] A) `opacity: 0.99`
- [ ] B) `position: relative` without `z-index`
- [ ] C) `transform: translateX(0)`
- [ ] D) `isolation: isolate`

<details><summary>Answer</summary>

**A, C, D.**
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Height of a parent with one `float` 60px tall and a 20px line?

<details><summary>Answer</summary>

20px; with `display: flow-root` — 60px.

</details>

## 8. 🟡 Find the mistake

```css
.side { overflow: hidden; }
.side .filters { position: sticky; }
```

<details><summary>Answer</summary>

No `top`, and the ancestor with `overflow: hidden` became a scroll container.

</details>

## 9. 🔴 `#header { z-index: 1 }`, inside it a menu with `z-index: 9999`, next to it a window with `z-index: 2`. What is on top?

<details><summary>Answer</summary>

The window.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is there a gap under an image in a block?

<details><summary>Key points of a good answer</summary>

- an image is inline and sits on the baseline;
- space below is left for descenders;
- `display: block` removes it.

</details>
