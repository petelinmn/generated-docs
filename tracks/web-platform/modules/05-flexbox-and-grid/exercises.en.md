---
title: "Exercises: Flexbox and Grid"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 05-flexbox-and-grid
part: 1
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Flexbox and Grid

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A header

**Task:** the name on the left, the menu on the right, vertically centred.

**Expected result:** at any width the menu is pinned to the right edge.

<details><summary>Hint</summary>

`justify-content` or `margin-inline-start: auto`.

</details>

<details><summary>Solution</summary>

```css
header { display: flex; align-items: center; gap: 16px; }
header nav { margin-inline-start: auto; }
```

</details>

## 2. 🟡 A catalog without media queries

**Task:** cards no narrower than 220px, a 16px gap, as many columns as fit, no overflow on a 200px screen.

**Expected result:** 3 columns at 900px, one without horizontal scrolling at 200px.

<details><summary>Hint</summary>

`min()` inside `minmax()`.

</details>

<details><summary>Solution</summary>

```css
.catalog { display: grid; gap: 16px; grid-template-columns: repeat(auto-fill, minmax(min(220px, 100%), 1fr)); }
```

</details>

## 3. 🔴 Buttons on one level

**Task:** in cards with descriptions of different length the "Add to cart" buttons sit at the bottom of the row.

**Expected result:** buttons of one row have the same `y`.

<details><summary>Hint</summary>

The card itself is a flex column.

</details>

<details><summary>Solution</summary>

```css
.card { display: flex; flex-direction: column; }
.card button { margin-top: auto; align-self: start; }
```

</details>
