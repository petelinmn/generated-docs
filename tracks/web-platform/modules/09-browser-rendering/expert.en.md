---
title: "Browser rendering: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Browser rendering: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Processes and threads

Chromium separates the browser process, renderer processes (per site), network and GPU. Inside a renderer: the main thread, the compositor thread, raster threads and workers. Hence an infinite loop hangs the tab but not the browser.

## A frame from inside

Input → handlers → `requestAnimationFrame` → style → layout → `ResizeObserver` → paint → hand-off to the compositor. The browser may skip frames for a hidden tab: in the background `requestAnimationFrame` is not called and timers are slowed.

## What forces a recalculation

`offset*`, `client*`, `scroll*`, `getBoundingClientRect()`, `getComputedStyle()` for layout-dependent properties, `innerText`, `focus()`, `scrollIntoView()`.

## Style invalidation

Changing a class on the root may recalculate thousands of elements. Costly selectors are those that make many nodes be checked; in practice the number of affected elements matters more.

## Gotchas

- `innerText` depends on styles and causes layout, `textContent` does not.
- To start a transition from a just created state a computed style is needed — see [animations](../12-animations/overview.en.md).
- The user does not see changes within one task separately.
- Two `rAF` in a row is an "after paint" trick, not a guarantee.

## Trade-offs and alternatives

Virtualization shrinks the DOM but breaks page search and screen readers; `content-visibility` keeps the nodes. Canvas draws thousands of objects fast but loses accessibility.

## Code review

Bad:

```js
window.addEventListener('scroll', () => {
  document.querySelectorAll('.card').forEach(c => {
    if (c.getBoundingClientRect().top < innerHeight) c.style.marginTop = '0px';
  });
});
```

Comments: reads and writes interleaved on every event; all cards are scanned; the property causes layout.

Better:

```js
const observer = new IntersectionObserver(entries => {
  for (const e of entries) if (e.isIntersecting) { e.target.classList.add('visible'); observer.unobserve(e.target); }
});
document.querySelectorAll('.card').forEach(c => observer.observe(c));
```

## Code review checklist

- Is there no layout read in a loop with writes?
- Are `transform` and `opacity` animated?
- Is long work split?
- Are observers used instead of `scroll`?
- Are there measurements before and after?

## Interview questions

**1. The pipeline stages?**

<details><summary>Answer</summary>

Style, layout, paint, composite.

</details>

**2. Reflow versus repaint?**

<details><summary>Answer</summary>

Recomputing geometry versus redrawing pixels.

</details>

**3. What is layout thrashing?**

<details><summary>Answer</summary>

Alternating writes and reads with forced layout.

</details>

**4. Why is `transform` cheaper?**

<details><summary>Answer</summary>

Only compositing is needed.

</details>

**5. What is a long task?**

<details><summary>Answer</summary>

Longer than 50 ms.

</details>

**6. Where does `requestAnimationFrame` run?**

<details><summary>Answer</summary>

Before style and layout of the next frame.

</details>

**7. Why not a `Promise` for yielding?**

<details><summary>Answer</summary>

Microtasks do not let a frame through.

</details>

**8. What does `content-visibility: auto` do?**

<details><summary>Answer</summary>

Skips work for the invisible.

</details>

**9. Why a Web Worker?**

<details><summary>Answer</summary>

To compute off the main thread.

</details>

**10. Why is `will-change` everywhere harmful?**

<details><summary>Answer</summary>

Memory for layers.

</details>

**11. `innerText` versus `textContent`?**

<details><summary>Answer</summary>

The first depends on layout.

</details>

## Cheat sheet

- Read, then write.
- Move with `transform`.
- Tasks shorter than 50 ms.

## Related materials

- [Performance diagnostics](../15-performance-diagnostics/overview.en.md)

## Sources

- [Chrome: RenderingNG architecture](https://developer.chrome.com/docs/chromium/renderingng-architecture)
- [MDN: Scheduler.yield](https://developer.mozilla.org/en-US/docs/Web/API/Scheduler/yield)
