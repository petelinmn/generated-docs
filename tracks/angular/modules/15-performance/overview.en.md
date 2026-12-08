---
title: "15 · Performance"
lang: en
track: angular
kind: module
doc: overview
slug: 15-performance
part: 3
levels: [1, 2, 3, 4]
tags: [angular, performance, defer, lazy-loading]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 15 · Performance

🌐 [Русский](overview.ru.md) · **English**

> Two different goals: load the application faster (less code up front) and update it faster (less work per change). Measure first, then fix.

## In short

The sizes come from `ng build` (Angular CLI 22.3) in an `ng new` project with an added report page and its data file. Behaviour was checked in jsdom; browser speed was not measured.

## Key ideas

- Lazy routes and `@defer` move code out of the initial bundle.
- Budgets keep it from growing unnoticed.
- `track` by id preserves the DOM.
- `computed` does not recompute without a reason.
- Profile before optimizing.

## Minimal example

```text
Initial chunk files | Names         |  Raw size | Estimated transfer size
chunk-2X4FM6DO.js   | -             | 110.40 kB |                33.22 kB
main-MRNZSVQO.js    | main          |  90.08 kB |                22.80 kB
styles-5INURTSO.css | styles        |   0 bytes |                 0 bytes
                    | Initial total | 200.47 kB |                56.03 kB
Lazy chunk files    | Names         |  Raw size | Estimated transfer size
chunk-2QK3E2BY.js   | report        |  42.37 kB |                 6.39 kB
```

## When to use and when not

| Symptom | What to check |
|---|---|
| slow first load | initial bundle size, lazy routes, images |
| a heavy block below the fold | `@defer (on viewport)` |
| a list flickers and loses focus | the `track` expression |
| typing is slow | computations in templates, frequent events |
| thousands of rows | virtual scrolling or paging |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | bundle size and lazy loading |
| [2. Advanced theory](advanced.en.md) | rendering, images, profiling |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn angular 15-performance level 5` |
| 6. Tests | not created yet — `/learn angular 15-performance level 6` |

## Related materials

- [07 · Routing](../../modules/07-routing/overview.en.md)
- [12 · Change detection](../../modules/12-change-detection/overview.en.md)
- [React performance](../../../react/modules/11-performance/overview.en.md)
- [JavaScript performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md)
- [Angular SSR and hydration](../16-ssr-and-hydration/overview.en.md)
- [Angular dynamic components and DI](../17-dynamic-components-and-advanced-di/overview.en.md)
