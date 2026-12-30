---
title: "Browser rendering: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Browser rendering: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Splitting long work

```js
async function processAll(items) {
  let last = performance.now();
  for (const item of items) {
    process(item);
    if (performance.now() - last > 30) {
      await (globalThis.scheduler?.yield?.() ?? new Promise(r => setTimeout(r)));
      last = performance.now();
    }
  }
}
```

`scheduler.yield()` gives up control and returns with priority; `setTimeout` is the fallback. A microtask does not work: all microtasks run before the frame.

| Tool | When |
|---|---|
| `requestAnimationFrame` | a visual update |
| `requestIdleCallback` | unimportant work when idle |
| `scheduler.postTask` | tasks with priority |
| Web Worker | computation without DOM |

## Layers and compositing

An element with `will-change: transform`, a 3D transform or a running `transform`/`opacity` animation usually gets its own layer. Its movement is done by the compositor thread and does not stop when the main thread is busy. Layers cost memory; `will-change` on everything hurts.

## Narrowing the work area

```css
.card { contain: layout paint; }
.row  { content-visibility: auto; contain-intrinsic-size: auto 80px; }
```

`contain` promises that changes inside do not affect the rest. `content-visibility: auto` skips layout and paint off screen; `contain-intrinsic-size` gives the expected size so scrolling does not jump.

## Observers

`IntersectionObserver` and `ResizeObserver` report changes after layout and do not force computing it again.

## Scroll listeners

`addEventListener('touchstart', handler, { passive: true })` promises not to call `preventDefault`, and scrolling does not wait for the handler.

## Best practices

- Measure on a weak device or with CPU throttling.
- Fewer DOM nodes.
- Change classes in a batch rather than styles one property at a time.

## Common mistakes

- ❌ Splitting work with `Promise.then`.
- ❌ `will-change` forever.

## Related materials

- [Animations](../12-animations/overview.en.md)

## Sources

- [web.dev: Optimize long tasks](https://web.dev/articles/optimize-long-tasks)
- [MDN: content-visibility](https://developer.mozilla.org/en-US/docs/Web/CSS/Reference/Properties/content-visibility)
