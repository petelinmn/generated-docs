---
title: "Performance and memory"
lang: en
track: javascript
kind: module
doc: overview
slug: 19-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-08
---

# Performance and memory

🌐 [Русский](overview.ru.md) · **English**

> How to measure and speed up Node.js programs without losing memory: a profiler instead of guesses, an understanding of the V8 garbage collector and leak hunting.

## In short

Performance is measurement. You first find the bottleneck with a profiler (`--cpu-prof`, DevTools), then fix the algorithm or data structure and only last the fine points of V8. Memory is managed by a garbage collector (GC): a "leak" in JavaScript is an object that is still reachable from a root (a global cache, a listener, a timer, a closure) although it is no longer needed.

## Key ideas

- Measure: `performance.now()`, `mark`/`measure`, the median of several runs after a warmup.
- Bottlenecks are found by a CPU profile, not by intuition.
- V8 builds fast code for objects of the same shape: the same property order, no `delete`.
- The GC is generational: short-lived objects are cheap, long-lived ones cost more.
- A leak is reachability: look for it with heap snapshots and retaining chains.
- Blocking synchronous code hurts event loop delay: watch `monitorEventLoopDelay`.
- Move CPU-heavy work to worker threads.

## Minimal example

```js
import { performance } from "node:perf_hooks";

function work() {
  let s = 0;
  for (let i = 0; i < 1e6; i++) s += i;
  return s;
}

const t0 = performance.now();
work();
const ms = performance.now() - t0;
console.log(typeof ms, ms >= 0);

performance.mark("start");
work();
performance.mark("end");
const m = performance.measure("work", "start", "end");
console.log(m.name, m.entryType, m.duration >= 0);
```

```text
number true
work measure true
```

## When to use and when not to

| Situation | What to do |
|---|---|
| Requests became slower | a CPU profile, event loop delay |
| Memory grows and does not drop | heap snapshots, look for retaining references |
| "It seems faster this way" | do not optimize without measuring |
| A short script | optimization is usually unnecessary |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | measurements, `performance.now`, `memoryUsage`, object shapes, basic techniques |
| [2. Advanced theory](advanced.en.md) | garbage collector, leaks, `--cpu-prof` profiles, heap snapshots, event loop delay |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn javascript 19-performance-and-memory level 5` |
| 6. Tests | not created yet — `/learn javascript 19-performance-and-memory level 6` |

## Related materials

- [13 · Event loop and concurrency](../13-event-loop-and-concurrency/overview.en.md)
- [16 · Node.js: files, streams, processes](../16-nodejs-files-streams-processes/overview.en.md)
- [18 · Metaprogramming](../18-metaprogramming/overview.en.md) — `WeakRef` and `WeakMap`
- [14 · Errors and debugging](../14-errors-and-debugging/overview.en.md)
- [Pino](../../libraries/pino/overview.en.md)
- Analogues: [Python: performance](../../../python/modules/18-performance/overview.en.md)
- [RxJS patterns and pitfalls](../../../rxjs/modules/12-patterns-and-pitfalls/overview.en.md)
- [Angular performance](../../../angular/modules/15-performance/overview.en.md)
- Theory: [garbage collection](../../../compilers/modules/09-runtime-and-gc/overview.en.md) and [JIT compilation](../../../compilers/modules/10-jit/overview.en.md) — generations, inline caches, deoptimizations
