---
title: "Flexbox and Grid"
lang: en
track: web-platform
kind: module
doc: overview
slug: 05-flexbox-and-grid
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, flexbox, css-grid, layout]
versions: "CSS Flexible Box Layout 1, CSS Grid Layout 2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Flexbox and Grid

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Flexbox lays elements out along one axis and shares free space among them. Grid sets rows and columns at once and places elements into cells. Together they replace tricks with `float` and manual calculations.

## Key ideas

- Flexbox is one dimension, Grid two.
- `flex: grow shrink basis` describes how an element grows and shrinks.
- `gap` sets spacing without margins.
- `fr` is a share of free space in a grid.
- `repeat(auto-fill, minmax(200px, 1fr))` gives an adaptive grid without media queries.

## Minimal example

```css
.catalog { display: grid; gap: 20px; grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)); }
```

## When you need it

- ✅ Menus, button bars, cards, the page frame.
- ❌ Tabular data is a `table`.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | axes, flex-grow/shrink/basis, gap, alignment, grid and areas |
| [2. Advanced](advanced.en.md) | auto-fill and auto-fit, min-width, subgrid, order |
| [3. Expert](expert.en.md) | the space distribution algorithm, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 05-flexbox-and-grid level 5` |
| 6. Tests | not generated yet — `/learn web-platform 05-flexbox-and-grid level 6` |

## Related materials

- Before: [04 · Box model and flow](../04-box-model-and-flow/overview.en.md)
- Next: [06 · Responsive design](../06-responsive-design/overview.en.md)
