---
title: "Responsive design"
lang: en
track: web-platform
kind: module
doc: overview
slug: 06-responsive-design
part: 1
levels: [1, 2, 3, 4]
tags: [web-platform, css, responsive-design, media-queries, container-queries, viewport]
versions: "Media Queries 4, CSS Containment 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Responsive design

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The same page opens on a phone, a laptop and a wide monitor. Responsive design adapts the layout to the available space: with fluid sizes, media queries and container queries.

## Key ideas

- Without `meta viewport` a phone draws a "desktop" page and shrinks it.
- Fluid sizes first, breakpoints second.
- A media query looks at the window, a container query at the parent.
- `clamp()` gives a smooth size with limits.
- Pages adapt to user settings too: dark theme, less motion.

## Minimal example

```html
<meta name="viewport" content="width=device-width, initial-scale=1">
```

```css
h1 { font-size: clamp(1.5rem, 1rem + 2vw, 2.5rem); }
@media (width >= 600px) { .catalog { grid-template-columns: 1fr 1fr; } }
```

## When you need it

- ✅ Any public site.
- ❌ A separate mobile version at another address is almost always extra work.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | viewport, fluid sizes, media queries, images |
| [2. Advanced](advanced.en.md) | container queries, clamp, user preferences, input |
| [3. Expert](expert.en.md) | units and conditions, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 06-responsive-design level 5` |
| 6. Tests | not generated yet — `/learn web-platform 06-responsive-design level 6` |

## Related materials

- Before: [05 · Flexbox and Grid](../05-flexbox-and-grid/overview.en.md)
- Next: [07 · Forms](../07-forms/overview.en.md)
