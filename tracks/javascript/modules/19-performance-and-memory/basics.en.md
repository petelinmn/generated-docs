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
updated: 2026-12-24
---

# Performance and memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A first acquaintance. The examples were run on Node.js 24.15 (V8 13.6).

## What this module is about

Fast code is not always needed, but when a service answers slowly or memory grows without stopping, a method is needed: measure, find the bottleneck, fix and measure again. The module teaches measuring time and memory, comparing data structures and finding leaks. Data structures (`Array`, `Set`, `Map`) are covered in [module 07](../07-arrays-and-collections/basics.en.md), closures are the cause of many leaks ([module 10](../10-closures-and-functional/basics.en.md)) and a blocking loop is the topic of [module 13](../13-event-loop-and-concurrency/basics.en.md).

By the end of the module the reader can:

- measure code time (`performance.now`, warm-up, the minimum of several runs);
- choose a data structure by operation complexity (`Set.has` versus `Array.includes`);
- watch memory through `process.memoryUsage()` and `--expose-gc`;
- recognize leaks: growing caches, handlers, closures, and apply `WeakMap`.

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

## An analogy: a warehouse and finding goods

Searching for goods in an unfamiliar warehouse by opening every box in turn is `Array.includes`: the more boxes, the longer. A card index by number is `Set.has`: the time almost does not depend on size. If the card index is never cleaned, the warehouse grows until space runs out: this is a memory leak. Optimizing the "wall painting" (micro-optimizations) while goods are searched for 40 minutes is pointless: first measure where the time goes.

```mermaid
flowchart LR
    M["measure"] --> F["find the bottleneck"]
    F --> X["change one thing"]
    X --> R["measure again"]
    R -->|"not enough"| F
    R -->|"enough"| D["stop"]
```

## A scenario: finding duplicates, a cache and a leak

The script `perf.js` measures four things: searching a SKU in an array and in a `Set`, building a string, finding duplicates in O(n²) and O(n), and then memory growth from an unbounded cache and the behaviour of `WeakMap`. Run: `node --expose-gc perf.js` (the flag gives `global.gc()` for precise measurements). The numbers depend on the machine; the ratios matter:

```js
// Performance and memory. Run with: node --expose-gc perf.js
import { performance } from 'node:perf_hooks';

const time = (fn, runs = 5) => {
  fn(); // warm-up: lets the engine optimize
  const t = [];
  for (let i = 0; i < runs; i++) { const s = performance.now(); fn(); t.push(performance.now() - s); }
  return Math.min(...t); // the minimum is the least noisy estimate
};

// 1. the same question, two data structures: "is this sku already in the cart?"
const skus = Array.from({ length: 20_000 }, (_, i) => `sku-${i}`);
const asSet = new Set(skus);
const probes = Array.from({ length: 2_000 }, (_, i) => `sku-${i * 10}`);
const tArray = time(() => probes.filter((p) => skus.includes(p)).length);
const tSet = time(() => probes.filter((p) => asSet.has(p)).length);
console.log(`Array.includes: ${tArray.toFixed(2)} ms | Set.has: ${tSet.toFixed(3)} ms | ratio: ~${Math.round(tArray / tSet)}x`);

// 2. building a string: += in a loop vs join (the engine optimizes both; the point is to measure, not to assume)
const parts = Array.from({ length: 50_000 }, (_, i) => `line ${i}`);
const tConcat = time(() => { let s = ''; for (const p of parts) s += p + '\n'; return s.length; });
const tJoin = time(() => parts.join('\n').length);
console.log(`+= in a loop: ${tConcat.toFixed(2)} ms | join: ${tJoin.toFixed(2)} ms`);

// 3. algorithmic complexity beats micro-optimization: O(n^2) vs O(n)
const nums = Array.from({ length: 5_000 }, (_, i) => i % 1000);
const dupSlow = () => nums.filter((x, i) => nums.indexOf(x) !== i).length;
const dupFast = () => { const seen = new Set(); let d = 0; for (const x of nums) { if (seen.has(x)) d++; else seen.add(x); } return d; };
console.log('same answer:', dupSlow() === dupFast(), `| O(n^2): ${time(dupSlow).toFixed(2)} ms | O(n): ${time(dupFast).toFixed(2)} ms`);

// 4. memory: a cache that grows forever vs a bounded one
const mb = () => Math.round(process.memoryUsage().heapUsed / 1e6);
global.gc();
const before = mb();
const leaky = new Map();
for (let i = 0; i < 200_000; i++) leaky.set(`order-${i}`, { id: i, payload: 'x'.repeat(100) });
global.gc();
const withCache = mb();
console.log(`heap before: ${before} MB | with 200k cached objects: ${withCache} MB`);
leaky.clear();
global.gc();
console.log(`after clear() and gc: ${mb()} MB`);

// 5. WeakMap: the cache entry disappears together with the key object
const wm = new WeakMap();
let key = { big: new Array(1e6).fill(0) };
wm.set(key, 'metadata');
console.log('has before:', wm.has(key));
key = null; // nothing else refers to the object now
await new Promise((r) => setTimeout(r, 0)); global.gc();
console.log('WeakMap cannot be iterated or sized:', typeof wm.size, typeof wm[Symbol.iterator]);

// 6. the event loop must not be blocked: measure how long a sync task runs
const t0 = performance.now();
let x = 0; for (let i = 0; i < 5e7; i++) x += i;
console.log(`a sync loop of 50 million additions blocked the thread for ${Math.round(performance.now() - t0)} ms`);
```

```text
$ node --expose-gc perf.js
Array.includes: 58.49 ms | Set.has: 0.173 ms | ratio: ~338x
+= in a loop: 1.98 ms | join: 2.49 ms
same answer: true | O(n^2): 3.96 ms | O(n): 0.24 ms
heap before: 8 MB | with 200k cached objects: 71 MB
after clear() and gc: 8 MB
has before: true
WeakMap cannot be iterated or sized: undefined undefined
a sync loop of 50 million additions blocked the thread for 54 ms
```

### Walkthrough

- The function `time` does three things without which a measurement is unreliable: a "warm-up" (the first run is slower while the engine optimizes the code), several repetitions and the minimum, the least noisy. A single `Date.now()` before and after is a poor measurement.
- `Array.includes` over 20,000 elements walks the array for each of 2,000 queries, while `Set.has` answers in almost constant time: the difference is hundreds of times (`~338x` on this machine). The choice of data structure gives more than any micro-optimization. Duplicates are the same: `indexOf` inside `filter` is O(n²) (`3.96 ms`), one pass with a `Set` is O(n) (`0.24 ms`), and with an array twice as large the first variant slows down about four times.
- Building a string through `+=` and through `join` differs by units of milliseconds: modern engines optimize concatenation well and the dogma "`+=` in a loop is evil" is outdated. Conclusion: do not trust advice without a measurement on your own data.
- A cache of 200,000 objects raised the heap from `8 MB` to `71 MB`: the Map holds references and the garbage collector cannot free the objects. A memory leak is not lost memory but data that still has references: unbounded caches, global arrays, forgotten event handlers and timers, closures holding big objects. After `leaky.clear()` and `gc()` the heap returned to `8 MB`.
- A `WeakMap` holds keys weakly: when the key object has no other references the entry disappears with it. That is why a `WeakMap` has no `size` and no iteration (`undefined undefined`): its contents depend on the garbage collector and are unpredictable. It suits attaching service data to foreign objects without a leak.
- A synchronous loop of 50 million additions blocked the thread for tens of milliseconds (`54 ms` on this machine): during that time events and requests were not processed, while 16 ms is the budget of one interface frame. Heavy computation is moved to a worker thread or cut into pieces ([module 13](../13-event-loop-and-concurrency/basics.en.md)).

## Profiling instead of guessing

When it is unclear where time is spent, a profiler is used. In Node.js running `node --cpu-prof app.js` writes a CPU profile to a `.cpuprofile` file that opens in Chrome DevTools (the Performance tab) or VS Code: it shows which functions take the most time. For memory `node --heap-prof` and heap snapshots in DevTools show which objects exist and who holds them. The typical order of work: reproduce the slow scenario, take a profile, find one or two functions with the biggest contribution, fix them and take a profile again. What gives 1% of the time is not worth optimizing, even if it looks sloppy.

## When to use what

| Task | Solution | Why |
|---|---|---|
| measure time | `performance.now`, warm-up, minimum | less noise |
| a membership check in a large collection | `Set`/`Map` | O(1) instead of O(n) |
| an unbounded cache | a size limit, TTL or `WeakMap` | no leak |
| attach data to an object | `WeakMap` | disappears with the object |
| find where time is spent | a profiler (`node --prof`, `--cpu-prof`) | data instead of guesses |
| memory grows | a heap snapshot (`--heap-prof`, DevTools) | who holds references |
| a heavy computation | `worker_threads` | does not block the loop |
| "what if it is slow" | measure first | do not optimize at random |

Comparison: Python and C# have a similar picture: the choice of data structure matters more than micro-optimizations ([Python: performance](../../../python/modules/18-performance/basics.en.md)) and leaks are retained references, though there are unmanaged resources too. JavaScript's peculiarity is one thread: slow synchronous code slows the whole application, not one request. Garbage collection is automatic but not instant: `global.gc()` in scripts is only for measurements and is not called in production.

## Try it yourself

1. Double `skus`. How will the times of `Array.includes` and `Set.has` change?
2. Replace `Map` with `WeakMap` in the "leak" and keys with objects. What changes in memory after `gc()` if references to the keys are not kept?
3. Why can the result of a single `performance.now()` before and after not be considered reliable?

<details>
<summary>Answers</summary>

1. The time of `includes` will grow about twice (linearly) while the time of `Set.has` will hardly change (constant).
2. The entries disappear with the key objects and memory after `gc()` returns almost to the original even without `clear()`.
3. The first run includes compilation and warm-up and the background (other processes, the garbage collector) adds noise: a warm-up, several repetitions and the minimum or median are needed.

</details>

## Beginner mistakes

- Measuring one run without a warmup.
- Comparing different things: one measurement prints to the console, the other does not.
- A micro-optimization instead of changing the algorithm.
- Thinking memory "leaks" if `heapUsed` grew: the collector does not work instantly.

## Summary

- First measure (warm-up, repetitions, minimum), then optimize, then measure again.
- The choice of data structure and algorithm gives more than micro-optimizations: `Set.has` versus `Array.includes`, O(n) versus O(n²).
- A leak is references that were forgotten to be removed: unbounded caches, handlers, timers, global collections.
- `WeakMap` attaches data to an object without holding it; it has no iteration and no size.
- Heavy synchronous code blocks the whole thread: it is moved to a worker or cut into pieces.

**Next:** a fast application remains vulnerable if it accepts data without checking. How to defend against injections, XSS and unsafe dependencies is explained by [module 20](../20-security/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md) · [Expert theory](expert.en.md)
- [13 · Event loop and concurrency](../13-event-loop-and-concurrency/overview.en.md)
- [07 · Arrays and collections](../07-arrays-and-collections/overview.en.md)

## Sources

- [Node.js: perf_hooks](https://nodejs.org/api/perf_hooks.html)
- [Node.js: process.memoryUsage()](https://nodejs.org/api/process.html#processmemoryusage)
- [V8: elements kinds](https://v8.dev/blog/elements-kinds)
