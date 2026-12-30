---
title: "Resource loading"
lang: en
track: web-platform
kind: module
doc: overview
slug: 10-resource-loading
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Resource loading

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A page consists of dozens of files. The browser decides what to request first and what can wait. Hints in markup correct that decision: important things earlier, invisible ones later.

## Key ideas

- Styles block rendering, plain scripts block parsing too.
- `preload`: the file is needed by this page but would be found late.
- `preconnect`: open a connection in advance.
- `loading="lazy"`: do not load what is far from the screen.
- The fastest file is the one that does not exist.

## Minimal example

```html
<img src="hero.jpg" fetchpriority="high" alt="Green tea">
<img src="review.jpg" loading="lazy" width="100" height="100" alt="Review">
```

## When you need it

- ✅ The page stays blank for long or the main image arrives late.
- ❌ Putting `preload` on everything.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | what blocks, loading order, preload, lazy loading |
| [2. Advanced](advanced.en.md) | preconnect, priorities, code splitting, Resource Timing |
| [3. Expert](expert.en.md) | Chromium priorities, early hints, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 10-resource-loading level 5` |
| 6. Tests | not generated yet — `/learn web-platform 10-resource-loading level 6` |

## Related materials

- Before: [09 · Browser rendering](../09-browser-rendering/overview.en.md)
- Next: [11 · Images, fonts and media](../11-images-fonts-media/overview.en.md)
- What happens on the network: [networks](../../../networks/overview.en.md)
