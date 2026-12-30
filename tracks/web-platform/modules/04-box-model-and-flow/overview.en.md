---
title: "Box model and flow"
lang: en
track: web-platform
kind: module
doc: overview
slug: 04-box-model-and-flow
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, box-model, normal-flow, margin-collapsing, positioning, stacking-context]
versions: "CSS 2.2, CSS Box Sizing 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Box model and flow

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Every element on screen is a rectangular box: content, padding, border, margin. Without special instructions boxes form the normal flow: blocks one under another, inline ones in a line. Positioning takes a box out of this order or shifts it.

## Key ideas

- By default `width` sets only the content; `box-sizing: border-box` includes padding and border.
- Vertical margins of blocks collapse.
- Inline elements cannot be given a width and height.
- `position` changes what coordinates are counted from.
- `z-index` works within its own stacking context.

## Minimal example

```css
*, *::before, *::after { box-sizing: border-box; }
.card { width: 200px; padding: 16px; border: 4px solid; }
```

## When you need it

- ✅ A block is wider than expected, a margin "disappeared", a menu hides under the header.
- ✅ Before Flexbox and Grid.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the element box, box-sizing, block and inline, margins, positioning |
| [2. Advanced](advanced.en.md) | collapsing, formatting and stacking contexts, overflow |
| [3. Expert](expert.en.md) | sizing algorithms, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 04-box-model-and-flow level 5` |
| 6. Tests | not generated yet — `/learn web-platform 04-box-model-and-flow level 6` |

## Related materials

- Before: [03 · Cascade and selectors](../03-css-cascade-and-selectors/overview.en.md)
- Next: [05 · Flexbox and Grid](../05-flexbox-and-grid/overview.en.md)
