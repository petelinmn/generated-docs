---
title: "Performance diagnostics: advanced"
lang: en
track: web-platform
kind: module
doc: advanced
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Performance diagnostics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Your own marks

```js
performance.mark('total');
computeCart();
performance.measure('total', 'total');
```

Measures are visible on the Timings track of a Performance recording and are available through `PerformanceObserver` for sending to a server.

## Typical findings in a profile

| In the profile | Cause |
|---|---|
| many short Layouts inside a function | [forced layout](../09-browser-rendering/overview.en.md) in a loop |
| a long Evaluate Script at load | a bundle that is too large |
| frequent GC | many temporary objects |
| a long Recalculate Style | a huge DOM and complex selectors |

## Retaining chains

In a heap snapshot the Retainers panel shows who references an object. Common culprits: global arrays and unbounded caches, handlers on `window` never removed, timers, closures holding DOM, observers without `disconnect()`.

```js
const controller = new AbortController();
window.addEventListener('resize', onResize, { signal: controller.signal });
// when the component is removed
controller.abort();
```

## Move off the main thread

Heavy computation goes into a Web Worker: `worker.postMessage(data)`, the result arrives as a message. The DOM is not available inside a worker.

## Best practices

- Keep "before" and "after" profile recordings.
- Check on a weak device, not only with throttling.
- One measurement is not a conclusion: look at the median of several.

## Common mistakes

- ❌ A cache without a limit or expiry.
- ❌ Micro-optimizing a loop when the problem is the network.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [MDN: Performance API](https://developer.mozilla.org/en-US/docs/Web/API/Performance_API)
- [MDN: Web Workers](https://developer.mozilla.org/en-US/docs/Web/API/Web_Workers_API/Using_web_workers)
