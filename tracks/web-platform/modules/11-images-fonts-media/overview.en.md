---
title: "Images, fonts and media"
lang: en
track: web-platform
kind: module
doc: overview
slug: 11-images-fonts-media
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, responsive-images, srcset, web-fonts, video, layout-shift]
versions: "HTML Living Standard, CSS Fonts 4; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Images, fonts and media

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Images, fonts and video make up most of a page's weight. The right format, a size fit for the screen and reserved space make a page lighter and keep it from jumping.

## Key ideas

- The format follows content: photo, graphics, animation.
- `srcset` and `sizes` give different files to different screens.
- `picture` gives a different crop or format.
- `width` and `height` reserve space.
- `font-display` decides what is visible while a font loads.

## Minimal example

```html
<img src="tea-400.jpg" srcset="tea-400.jpg 400w, tea-800.jpg 800w" sizes="(width < 600px) 100vw, 400px"
     width="400" height="300" alt="Tin of green tea">
```

## When you need it

- ✅ Any page with photos or its own font.
- ❌ Icons and logos as raster images — SVG is better.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | formats, sizes, srcset and picture, web fonts, video |
| [2. Advanced](advanced.en.md) | font swapping, subsets, lazy, SVG |
| [3. Expert](expert.en.md) | source selection, font metrics, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 11-images-fonts-media level 5` |
| 6. Tests | not generated yet — `/learn web-platform 11-images-fonts-media level 6` |

## Related materials

- Before: [10 · Resource loading](../10-resource-loading/overview.en.md)
- Next: [12 · Animations and transitions](../12-animations/overview.en.md)
