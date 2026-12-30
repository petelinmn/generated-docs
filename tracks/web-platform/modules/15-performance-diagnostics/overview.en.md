---
title: "Performance diagnostics"
lang: en
track: web-platform
kind: module
doc: overview
slug: 15-performance-diagnostics
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Performance diagnostics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Diagnostics is finding the cause of slowness from measurements rather than guesses: what exactly is slow (loading, response, scrolling, memory), who takes the time and what holds on to it.

## Key ideas

- Reproduce and measure first.
- Network is loading; Performance is thread work; Memory is memory.
- A long task is more than 50 ms.
- A leak is objects that are not needed but reachable.
- A change is checked with the same measurement.

## Minimal example

```js
performance.mark('start');
renderCatalog();
performance.measure('render', 'start');
console.log(performance.getEntriesByName('render')[0].duration);
```

## When you need it

- ✅ A metric is bad or the page is sluggish.
- ❌ Optimizing without a measurement and without complaints.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the search order, DevTools tabs, long tasks, memory leaks |
| [2. Advanced](advanced.en.md) | Long Animation Frames, marks, heap snapshots, retaining chains |
| [3. Expert](expert.en.md) | method, measuring in CI, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 15-performance-diagnostics level 5` |
| 6. Tests | not generated yet — `/learn web-platform 15-performance-diagnostics level 6` |

## Related materials

- Before: [14 · Core Web Vitals](../14-web-vitals/overview.en.md)
- Next: [16 · Caching and service workers](../16-caching-and-service-workers/overview.en.md)
