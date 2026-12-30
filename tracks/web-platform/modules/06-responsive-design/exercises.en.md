---
title: "Exercises: Responsive design"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 06-responsive-design
part: 1
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Responsive design

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Two columns from a tablet

**Task:** the catalog in one column, from 700px in two.

**Expected result:** one column at 699px, two at 700px.

<details><summary>Hint</summary>

`@media (width >= 700px)`.

</details>

<details><summary>Solution</summary>

```css
.catalog { display: grid; gap: 1rem; }
@media (width >= 700px) { .catalog { grid-template-columns: 1fr 1fr; } }
```

</details>

## 2. 🟡 A card by its place

**Task:** the card is horizontal if it got at least 450px.

**Expected result:** vertical in the side column.

<details><summary>Hint</summary>

A container wrapper is needed.

</details>

<details><summary>Solution</summary>

```css
.slot { container-type: inline-size; }
@container (width >= 450px) { .card { display: flex; gap: 1rem; } }
```

</details>

## 3. 🔴 Watching a breakpoint

**Task:** print `wide: true/false` when crossing 900px.

**Expected result:** a message only when the boundary is crossed, not on every resize.

<details><summary>Hint</summary>

`matchMedia` and the `change` event.

</details>

<details><summary>Solution</summary>

```js
const wide = matchMedia('(width >= 900px)');
wide.addEventListener('change', e => console.log('wide: ' + e.matches));
```

</details>
