---
title: "Performance diagnostics: expert"
lang: en
track: web-platform
kind: module
doc: expert
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Performance diagnostics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Lab measurements in CI

Pin the browser version, throttling and network, make several runs, compare the median with a budget. Variance on shared agents is large, so take the threshold with a margin; most reliable is comparing "before" and "after" on one machine.

## Sampling profiling

The `Document-Policy: js-profiling` header lets the `Profiler` API collect stacks from users (Chromium). It is enabled for a share of visits.

## Memory

`performance.measureUserAgentSpecificMemory()` requires cross-origin isolation (COOP and COEP). `performance.memory` is non-standard and coarse.

## Reference

| Tool | For |
|---|---|
| Performance | processor, frames |
| Performance monitor | live counters |
| Memory: Heap snapshot | what is in memory |
| Allocation timeline | when allocated and not freed |
| Rendering: Paint flashing | excess painting |
| Coverage | unused code |

## Gotchas

- An open DevTools itself holds objects printed with `console.log`.
- Extensions add tasks to a profile.
- Timer precision is limited for security reasons.
- A background tab slows timers.
- The first run includes code compilation.

## Trade-offs and alternatives

A profiler gives details on one machine; field entries a picture across all but poorer. Synthetic monitoring catches regressions but does not see real actions.

## Code review

Bad:

```js
const seen = new Map();
export function showProduct(id, node) {
  seen.set(id, node);
  window.addEventListener('resize', () => resize(node));
}
```

Comments: the `Map` grows without limit and holds nodes; each call adds a new handler that cannot be removed.

Better:

```js
export function showProduct(node) {
  const observer = new ResizeObserver(() => resize(node));
  observer.observe(node);
  return () => observer.disconnect();
}
```

## Code review checklist

- Are handlers, timers, observers removed?
- Do caches have a limit?
- Is there no work longer than 50 ms in a handler?
- Is there no layout read in a loop with writes?
- Is there a measurement confirming the speed-up?

## Interview questions

**1. Where to start if a page is sluggish?**

<details><summary>Answer</summary>

Reproduce and measure.

</details>

**2. What is a long task?**

<details><summary>Answer</summary>

A main-thread task longer than 50 ms.

</details>

**3. How to read a flame chart?**

<details><summary>Answer</summary>

Width is time, nesting is the stack.

</details>

**4. What is a leak in a garbage-collected language?**

<details><summary>Answer</summary>

An unneeded object stays reachable.

</details>

**5. What is a detached node?**

<details><summary>Answer</summary>

A node outside the document that is still referenced.

</details>

**6. Does `WeakMap` help?**

<details><summary>Answer</summary>

It does not hold the key: the entry disappears with it.

</details>

**7. How does a Web Worker help?**

<details><summary>Answer</summary>

It moves computation off the main thread.

</details>

**8. Why throttle the processor?**

<details><summary>Answer</summary>

To get closer to users' devices.

</details>

**9. How to find unused code?**

<details><summary>Answer</summary>

Coverage.

</details>

**10. Why can `console.log` disturb a memory measurement?**

<details><summary>Answer</summary>

The console keeps references to printed objects.

</details>

**11. What does Long Animation Frames report?**

<details><summary>Answer</summary>

Slow frames and the scripts that took them up.

</details>

## Cheat sheet

- Response — Performance; memory — two snapshots and `Detached`.

## Related materials

- [Images and media](../11-images-fonts-media/overview.en.md)

## Sources

- [W3C: Long Animation Frames](https://w3c.github.io/long-animation-frames/)
- [MDN: measureUserAgentSpecificMemory](https://developer.mozilla.org/en-US/docs/Web/API/Performance/measureUserAgentSpecificMemory)
