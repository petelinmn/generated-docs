---
title: "Browser rendering: basics"
lang: en
track: web-platform
kind: module
doc: basics
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Browser rendering: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-how-a-page-works/overview.en.md), [module 04](../04-box-model-and-flow/overview.en.md) · **Time:** ~2.5 h

## What this module is about

The Tea Shop catalog has grown to a thousand products, and after pressing "Align cards" the page freezes for almost a second. The code looks innocent. To understand this you need to know what the browser does between a DOM change and pixels.

By the end you can name the frame stages, explain which change triggers which stages and find needless layout recalculations in your code.

## The model: a conveyor

```mermaid
flowchart LR
  JS["JavaScript"] --> S["style"]
  S --> L["layout"]
  L --> P["paint"]
  P --> C["composite"]
```

| Stage | What is computed |
|---|---|
| style | which property values each element has ([cascade](../03-css-cascade-and-selectors/overview.en.md)) |
| layout (reflow) | sizes and positions of boxes |
| paint | drawing commands: backgrounds, text, shadows |
| composite | layers are assembled into a frame, usually on the GPU |

Like a print shop: first the font is chosen, then pages are laid out, then inks are printed, then sheets are assembled. Changing a colour means reprinting; changing a column width means laying out everything again.

## What triggers which stages

| Change | layout | paint | composite |
|---|---|---|---|
| `width`, `height`, `margin`, `top`, font, adding nodes | yes | yes | yes |
| `color`, `background`, `box-shadow` | no | yes | yes |
| `transform`, `opacity` (on its own layer) | no | no | yes |

That is why movement is done with `transform`, not `left`. More in [module 12](../12-animations/overview.en.md).

## The main thread and the frame

Scripts, style, layout and paint run in turn on the tab's main thread. A screen usually updates 60 times a second, leaving about 16.7 ms for everything between frames. The browser postpones recalculation: a hundred style changes in a row give one frame and one layout.

```mermaid
sequenceDiagram
  participant L as event loop
  participant S as script
  participant R as renderer
  L->>S: task (click, timer)
  S->>L: microtasks
  L->>R: time for a frame
  R->>S: requestAnimationFrame callbacks
  R->>R: style, layout, paint
```

The order is visible from the console:

```js
setTimeout(() => console.log('timeout'));
requestAnimationFrame(() => {
  console.log('rAF 1');
  queueMicrotask(() => console.log('microtask in rAF'));
  requestAnimationFrame(() => console.log('rAF 2'));
});
Promise.resolve().then(() => console.log('microtask'));
console.log('sync');
```

```text
sync
microtask
timeout
rAF 1
microtask in rAF
rAF 2
```

`requestAnimationFrame` runs a function before the next frame. One registered inside it goes to the frame after. The order of `timeout` and the first `rAF` is not guaranteed: it depends on when the frame comes.

## Forced layout

If a script reads a size (`offsetWidth`, `getBoundingClientRect`) after changing a style, the browser cannot wait for the frame and computes layout immediately. In a loop this repeats on every step.

```html
<div id="list"></div>
```

```js
for (let i = 0; i < 1000; i++) { const d = document.createElement('div'); d.textContent = 'tea ' + i; list.append(d); }

// interleaved: read, write, read, write...
for (const d of list.children) { d.style.width = list.offsetWidth - 10 + 'px'; }

// batched: one read, then only writes
const w = list.offsetWidth - 20 + 'px';
for (const d of list.children) d.style.width = w;
```

The browser's layout counter and script time for each loop:

```text
interleaved: layouts=1000, script ms=713
batched: layouts=1, script ms=1
```

A thousand layouts against one. The time depends on the computer, the ratio does not. The rule: all reads first, then all writes.

## Long tasks

While a task runs, clicks and frames wait. Tasks longer than 50 ms are called long tasks. `PerformanceObserver` reports them:

```js
new PerformanceObserver(list => {
  for (const e of list.getEntries()) console.log(`longtask ${e.duration >= 50 ? '>=50ms' : e.duration}`);
}).observe({ type: 'longtask' });
setTimeout(() => { const t = performance.now(); while (performance.now() - t < 120) {} });
```

```text
longtask >=50ms
```

## Seeing it in DevTools

The Performance tab: record, act on the page, stop. Yellow is script, purple style and layout, green paint. A forced layout is marked with a warning.

## When to use what

| Task | Fits | Does not fit |
|---|---|---|
| a change before a frame | `requestAnimationFrame` | `setTimeout(…, 16)` |
| reacting to an element's size | `ResizeObserver` | polling in a loop |
| element visibility | `IntersectionObserver` | a `scroll` handler with `getBoundingClientRect` |
| long computations | a Web Worker or chunks | one big loop |
| thousands of rows | virtualization, `content-visibility` | everything in the DOM |

## Try it yourself

<details>
<summary>In the interleaved loop read <code>list.childElementCount</code> instead of <code>offsetWidth</code>.</summary>

No layout is needed: the node count is known from the DOM. One recalculation remains.

</details>

<details>
<summary>Raise the number of rows to 10,000.</summary>

The interleaved loop slows down far more than tenfold: both the number of layouts and the cost of each grow.

</details>

<details>
<summary>Replace <code>width</code> with <code>color</code>.</summary>

No layout is needed in any order, only paint.

</details>

## Beginner mistakes

- ❌ Reading sizes inside a loop that writes.
- ❌ Animating with `top`/`left`.
- ❌ A `scroll` handler doing heavy work on every event.
- ❌ Conclusions without recording a profile.

## Summary

- Style → layout → paint → composite.
- The earlier the affected stage, the costlier.
- The main thread is shared: a long task freezes the page.
- Reads and writes are separated.

**Next:** fast drawing is not enough if files arrive late — [module 10](../10-resource-loading/overview.en.md). Layers and splitting tasks are in [advanced theory](advanced.en.md).

## Related materials

- [JavaScript asynchrony](../../../javascript/overview.en.md)

## Sources

- [web.dev: Rendering performance](https://web.dev/articles/rendering-performance)
- [web.dev: Avoid large, complex layouts and layout thrashing](https://web.dev/articles/avoid-large-complex-layouts-and-layout-thrashing)
- [HTML: event loop processing model](https://html.spec.whatwg.org/multipage/webappapis.html#event-loop-processing-model)
