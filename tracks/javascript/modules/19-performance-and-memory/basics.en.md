---
title: "Performance and memory: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Performance and memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A first acquaintance. The examples were run on Node.js 24.15 (V8 13.6).

## Measurements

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

`performance.now()` returns monotonic time in milliseconds (it does not jump when the system clock changes, unlike `Date.now()`). `performance.mark` puts a mark, `performance.measure` computes the interval between marks. The text does not quote the values themselves: they depend on the machine and load.

One measurement says almost nothing: the first runs are slower until the JIT compiler (just-in-time) has optimized the code. Do a warmup and take the median:

```js
function bench(fn, { warmup = 5, runs = 15 } = {}) {
  for (let i = 0; i < warmup; i++) fn();        // let the JIT warm up
  const times = [];
  for (let i = 0; i < runs; i++) {
    const t0 = performance.now();
    fn();
    times.push(performance.now() - t0);
  }
  times.sort((a, b) => a - b);
  return times[Math.floor(times.length / 2)];   // the median ignores outliers
}

const data = Array.from({ length: 100_000 }, (_, i) => i);
let sink = 0;                                    // keep the result alive: dead code can be removed
const median = bench(() => { sink += data.map((x) => x * 2).filter((x) => x % 3 === 0).length; });
console.log(typeof median, median > 0, sink > 0);
```

```text
number true true
```

The result of the computation must be used (`sink`), otherwise the optimizer may remove "dead" code together with the work being measured.

## Process memory

```js
console.log(Object.keys(process.memoryUsage()));
console.log(typeof process.memoryUsage.rss());
```

```text
[ 'rss', 'heapTotal', 'heapUsed', 'external', 'arrayBuffers' ]
number
```

`heapUsed` is the occupied V8 heap (JavaScript objects), `heapTotal` is the allocated one, `rss` is the whole process memory in RAM, `external` and `arrayBuffers` are memory outside the heap (buffers). `process.memoryUsage.rss()` is faster than the full call when only `rss` is needed.

## Object shapes

V8 describes the set and order of an object's properties with a hidden class (inside V8 it is called a Map, not to be confused with the JavaScript `Map`). Objects of the same shape work faster. The shape can be observed with the `--allow-natives-syntax` flag (an internal debugging feature, not for production code):

```js
const a = { x: 1, y: 2 };
const b = { x: 3, y: 4 };      // same keys, same order
const c = { y: 2, x: 1 };      // same keys, another order
console.log(%HaveSameMap(a, b), %HaveSameMap(a, c));
```

```text
true false
```

The rule: create objects with one property order (for example in a constructor or a factory) and initialize all properties at once.

## Arrays

Arrays are faster when they are dense and homogeneous. "Holes" move an array to a slower kind:

```js
console.log(%HasHoleyElements([1, 2, 3]));
console.log(%HasHoleyElements(new Array(3)));
console.log(%HasHoleyElements([1, , 3]));
```

```text
false
true
true
```

Do not create sparse arrays without need; to fill use `Array.from({ length: n }, fn)` or `push`.

## Data structures matter more than micro-optimizations

The right structure gives orders of magnitude. A `Set` lookup is by hash, in an array it is linear:

```js
const N = 10_000;
const arr = Array.from({ length: N }, (_, i) => i);
const set = new Set(arr);

function time(fn) {
  const t0 = performance.now();
  fn();
  return performance.now() - t0;
}

const tArr = time(() => { for (let i = 0; i < N; i++) arr.includes(N - 1); });
const tSet = time(() => { for (let i = 0; i < N; i++) set.has(N - 1); });
console.log("Set faster than Array#includes:", tSet < tArr);
```

```text
Set faster than Array#includes: true
```

## When to optimize

1. There is a measurable problem (a slow request, memory growth).
2. A profiler showed where the time goes.
3. You fixed exactly that place and measured again.

Premature optimization makes code more complex with no guarantee of a gain.

## Beginner mistakes

- Measuring one run without a warmup.
- Comparing different things: one measurement prints to the console, the other does not.
- A micro-optimization instead of changing the algorithm.
- Thinking memory "leaks" if `heapUsed` grew: the collector does not work instantly.

## Related materials

- [Advanced theory](advanced.en.md) · [Expert theory](expert.en.md)
- [13 · Event loop and concurrency](../13-event-loop-and-concurrency/overview.en.md)
- [07 · Arrays and collections](../07-arrays-and-collections/overview.en.md)

## Sources

- [Node.js: perf_hooks](https://nodejs.org/api/perf_hooks.html)
- [Node.js: process.memoryUsage()](https://nodejs.org/api/process.html#processmemoryusage)
- [V8: elements kinds](https://v8.dev/blog/elements-kinds)
