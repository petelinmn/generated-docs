---
title: "Core Web Vitals"
lang: en
track: web-platform
kind: module
doc: overview
slug: 14-web-vitals
part: 3
levels: [1, 2, 3, 4]
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Core Web Vitals are three metrics of what a user feels: how fast the main thing appears (LCP), how fast the page responds (INP) and whether it jumps (CLS). They are measured with real users and in the lab.

## Key ideas

- LCP up to 2.5 s; INP up to 200 ms; CLS up to 0.1.
- The 75th percentile of visits is assessed.
- Field data show the truth, lab data help find the cause.
- Each metric has its own causes and remedies.

## Minimal example

```js
new PerformanceObserver(list => console.log(list.getEntries().at(-1)))
  .observe({ type: 'largest-contentful-paint', buffered: true });
```

## When you need it

- ✅ A public site: users and search ranking depend on the metrics.
- ❌ Chasing a tool's score instead of people's experience.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the three metrics, thresholds, field and lab, measuring |
| [2. Advanced](advanced.en.md) | breaking LCP and INP into parts, data collection, budgets |
| [3. Expert](expert.en.md) | definitions and subtleties, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn web-platform 14-web-vitals level 5` |
| 6. Tests | not generated yet — `/learn web-platform 14-web-vitals level 6` |

## Related materials

- Before: [09 · Rendering](../09-browser-rendering/overview.en.md), [10 · Loading](../10-resource-loading/overview.en.md), [11 · Images and fonts](../11-images-fonts-media/overview.en.md)
- Next: [15 · Diagnostics](../15-performance-diagnostics/overview.en.md)
- [13 · Rendering and performance (Vue)](../../../vue/modules/13-rendering-and-performance/overview.en.md)
- [09 · Size and speed (Rust Wasm)](../../../rust-wasm/modules/09-size-and-performance/overview.en.md)
