---
title: "Exercises: Box model and flow"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 04-box-model-and-flow
part: 1
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Box model and flow

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A square tile

**Task:** a tile exactly 200×200 with 16px padding and a 2px border.

**Expected result:** `getBoundingClientRect()` gives 200 and 200.

<details><summary>Hint</summary>

`box-sizing`.

</details>

<details><summary>Solution</summary>

```css
.tile { box-sizing: border-box; width: 200px; height: 200px; padding: 16px; border: 2px solid; }
```

</details>

## 2. 🟡 A tag on a card

**Task:** "new" in the top right corner of a card with an 8px offset.

**Expected result:** the tag moves with the card.

<details><summary>Hint</summary>

A positioned parent is needed.

</details>

<details><summary>Solution</summary>

```css
.card { position: relative; }
.badge { position: absolute; inset-block-start: 8px; inset-inline-end: 8px; }
```

</details>

## 3. 🔴 A menu under a window

**Task:** a menu inside a header (`z-index: 1`) must be above a block with `z-index: 2`.

**Expected result:** `elementFromPoint` returns the menu.

<details><summary>Hint</summary>

Change the header, not the menu.

</details>

<details><summary>Solution</summary>

Raise the header itself or remove its context:

```css
#header { z-index: 3; }
```

Raising the menu's `z-index` will not help.

</details>
