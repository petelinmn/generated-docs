---
title: "Quiz: Flexbox and Grid"
lang: en
track: web-platform
kind: module
doc: quiz
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Quiz: Flexbox and Grid

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is needed for equal card height in a row?

- A) `height: 100%`
- B) nothing beyond `display: flex`
- C) `position: absolute`
- D) `float: left`

<details><summary>Answer</summary>

**B.** `align-items: stretch` is the default.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Widths of two items with `flex: 1` and `flex: 2` in a 620px container with `gap: 20px`?

<details><summary>Answer</summary>

200 and 400.

</details>

## 3. 🟢 Where is `gap` written?

<details><summary>Answer</summary>

On the container.

</details>

## 4. 🟢 What does `grid-column: 1 / -1` do?

<details><summary>Answer</summary>

Stretches the item over all explicit columns.

</details>

## 5. 🟡 Two 400px items in a 600px container without `gap`, `flex-shrink` 1 and 1. Widths?

<details><summary>Answer</summary>

300px each.

</details>

## 6. 🟡 Find the mistake: a long URL breaks the row

```css
.item { flex: 1; }
```

<details><summary>Answer</summary>

`min-width: 0` is needed (and a wrapping or truncation rule).
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Select the correct statements

- [ ] A) `auto-fill` keeps empty columns.
- [ ] B) `order` changes the Tab order.
- [ ] C) Margins of flex items do not collapse.
- [ ] D) `z-index` on a grid item needs `position`.

<details><summary>Answer</summary>

**A, C.**

</details>

## 8. 🟡 What does `minmax(min(200px, 100%), 1fr)` mean?

<details><summary>Answer</summary>

A column no narrower than 200px, but no wider than the container when it is smaller.

</details>

## 9. 🔴 What is `flex: auto`?

<details><summary>Answer</summary>

`1 1 auto`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why do items with different bases shrink differently at equal `flex-shrink`?

<details><summary>Key points of a good answer</summary>

- the shortage is divided in proportion to `shrink × basis`;
- then minimum sizes apply.

</details>
