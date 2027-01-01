---
title: "Browser rendering"
lang: en
track: web-platform
kind: module
doc: overview
slug: 09-browser-rendering
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Browser rendering

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

From the DOM and styles the browser computes styles and layout, paints and composites a frame. All of this and scripts share the main thread. While it is busy the page does not respond.

## Key ideas

- The pipeline: style → layout → paint → composite.
- Different changes trigger different stages.
- A frame at 60 Hz is about 16.7 ms.
- Reading sizes after a write forces layout at once.
- A task longer than 50 ms is long.

## Minimal example

```js
requestAnimationFrame(() => box.style.transform = 'translateX(100px)');
```

## When you need it

- ✅ Scrolling, input or animation stutters.
- ❌ Optimizing without measuring.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | frame stages, what triggers them, the main thread |
| [2. Advanced](advanced.en.md) | forced layout, rAF, long tasks, layers |
| [3. Expert](expert.en.md) | processes and threads, scheduling, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 09-browser-rendering level 5` |
| 6. Tests | not generated yet — `/learn web-platform 09-browser-rendering level 6` |

## Related materials

- Before: [01 · How a page works](../01-how-a-page-works/overview.en.md), [04 · Box model](../04-box-model-and-flow/overview.en.md)
- Next: [10 · Resource loading](../10-resource-loading/overview.en.md)
- [04 · Web APIs (Rust Wasm)](../../../rust-wasm/modules/04-web-apis/overview.en.md)
