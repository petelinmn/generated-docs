---
title: "Performance and memory: expert"
lang: en
track: javascript
kind: module
doc: expert
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Performance and memory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15 (V8 13.6) with the `--allow-natives-syntax` flag wherever `%…` functions are used — an internal V8 debugging interface that can change between versions.

## Reference

### Tools and flags

| Tool | Purpose |
|---|---|
| `performance.now()`, `mark`, `measure` | time measurements |
| `PerformanceObserver` (`gc`, `measure`, `function`) | subscribing to performance events |
| `monitorEventLoopDelay`, `eventLoopUtilization` | event loop delay and load |
| `process.memoryUsage()`, `memoryUsage.rss()` | process memory |
| `v8.getHeapStatistics()`, `getHeapSpaceStatistics()` | heap state |
| `v8.writeHeapSnapshot()` | a heap snapshot |
| `--cpu-prof`, `--cpu-prof-dir`, `--cpu-prof-interval`, `--cpu-prof-name` | the CPU profile |
| `--heap-prof`, `--heap-prof-dir`, `--heap-prof-interval`, `--heap-prof-name` | the allocation profile |
| `--heapsnapshot-signal`, `--heapsnapshot-near-heap-limit` | a snapshot on a signal or before the heap is exhausted |
| `--max-old-space-size`, `--max-semi-space-size` | sizes of the old and young generations |
| `--trace-gc`, `--expose-gc` | a GC log; the `gc()` function |
| `--inspect`, `--inspect-brk` | attaching DevTools |
| `--report-on-fatalerror`, `--diagnostic-dir` | a diagnostic report on a crash |

### Array elements kinds

| Kind | Content |
|---|---|
| `PACKED_SMI_ELEMENTS` | only small integers, no holes |
| `PACKED_DOUBLE_ELEMENTS` | floating-point numbers |
| `PACKED_ELEMENTS` | arbitrary values |
| `HOLEY_*` | the same, but with "holes" |

Transitions only go to the right and are not reversed: Smi → Double → arbitrary, PACKED → HOLEY.

## Internals

**The execution pipeline.** JavaScript is parsed and executed by the Ignition interpreter; hot functions are compiled by the Sparkplug baseline compiler, then by the optimizing Maglev and TurboFan. Optimization relies on **assumptions** (object shapes, types) gathered through feedback. If an assumption is violated, deoptimization happens: a return to slow code.

**Shapes and inline caches.** An object holds a pointer to a shape (a Map); the access `obj.x` at a specific place in code remembers shapes and the property offset. One shape is a monomorphic access, 2–4 polymorphic, more megamorphic (a shared table, slower).

**Fast properties and dictionary mode.** While properties are added in order, the object has fast properties. Deleting a non-last property and many dynamic operations move the object to dictionary mode:

```js
const fast = { a: 1, b: 2, c: 3 };
console.log(%HasFastProperties(fast));
delete fast.a;                                   // deleting a non-last property
console.log(%HasFastProperties(fast));

const clean = { a: 1, b: 2, c: 3 };
clean.a = undefined;                             // keeps the shape
console.log(%HasFastProperties(clean));
```

```text
true
false
true
```

**Elements kinds.**

```js
const a = [1, 2, 3];
console.log(%HasSmiElements(a));
a.push(1.5);
console.log(%HasSmiElements(a), %HasDoubleElements(a));
a.push("text");
console.log(%HasDoubleElements(a), %HasObjectElements(a));
```

```text
true
false true
false true
```

**Garbage collection.** Young generation: semi-spaces, the copying (parallel) Scavenge; old: incremental and concurrent marking, parallel sweeping and page compaction. The stop-the-world pause is shortened but does not disappear.

## Gotchas

### 1. Holes do not go away

```js
const a = [1, 2, 3];
console.log(%HasHoleyElements(a));
a[5] = 6;                                       // writing past the end leaves holes
console.log(%HasHoleyElements(a));
a.length = 3;                                   // the holes are gone, the kind is not
console.log(%HasHoleyElements(a));
```

```text
false
true
true
```

### 2. `delete` breaks fast properties

See the example above: `delete fast.a` moved the object to dictionary mode, and assigning `undefined` did not.

### 3. A pooled buffer holds the shared pool

```js
console.log(Buffer.poolSize);
console.log(Buffer.allocUnsafe(10).buffer.byteLength);   // a slice of a shared 8 KiB pool
console.log(Buffer.alloc(10).buffer.byteLength);         // its own memory
console.log(Buffer.allocUnsafe(10000).buffer.byteLength);
```

```text
8192
8192
10
10000
```

For small sizes `Buffer.allocUnsafe` slices a piece of a shared 8 KiB pool (that is why it is fast and "unsafe": the memory is not zeroed). A slice of such a buffer holds the whole pool. For long-lived data copy: `Buffer.from(buf)`.

### 4. One measurement proves nothing

The JIT, the GC and CPU caches distort single measurements. You need a warmup, several runs and statistics.

### 5. Closures share a context

One large variable in a shared context is held by all closures (the `leaky` and `tidy` example above).

### 6. `gc()` does not guarantee clearing a `WeakRef`

The target of a `WeakRef` lives until the end of the current job, so you must first yield to the event loop (see the example above).

### 7. `--trace-gc` and profiles are not for production "forever"

Profiling adds overhead; enable it for the time of diagnostics.

### 8. `heapUsed` grows without a leak

Collection is not instant: look at the value after several collections and at the trend.

## Trade-offs and alternatives

- **Clinic.js**, **0x** — tools on top of the same profiles (flame graphs).
- **Chrome DevTools** — the main interface for profiles and snapshots.
- **Production metrics**: `prom-client`, OpenTelemetry — event loop delay, GC, memory.
- **Worker threads** instead of optimization when a task is CPU-bound.
- **Native addons / WebAssembly** for hot computations.

## Interview questions

<details><summary>1. How do you measure the execution time of code in Node.js correctly?</summary>

`performance.now()` (monotonic milliseconds) or `performance.mark`/`measure`. Measure several runs after a warmup and take the median: the JIT compiler does not optimize code at once.

→ [basics](basics.en.md#measurements)

</details>

<details><summary>2. What is the "shape" (hidden class, Map) of an object in V8?</summary>

An internal description of the set and order of properties. Objects of the same shape share inline caches and fast access; a different property order gives a different shape.

→ [basics](basics.en.md#object-shapes)

</details>

<details><summary>3. How does the V8 garbage collector work in a nutshell?</summary>

It is generational: the young generation is collected by a fast copying collector (Scavenge), survivors move to the old generation, which is collected by Mark-Compact (mark, sweep, compact) with incremental and parallel work.

→ [advanced](advanced.en.md#the-v8-garbage-collector)

</details>

<details><summary>4. Name typical causes of memory leaks in Node.js.</summary>

Global caches without eviction, event listeners that are added and never removed, timers and intervals, closures with a shared context, data accumulating in arrays and `Map`s.

→ [advanced](advanced.en.md#memory-leaks)

</details>

<details><summary>5. How do you find a leak?</summary>

Take heap snapshots (`v8.writeHeapSnapshot`, DevTools) at different moments, compare them and look at the retaining chain (retainers); watch `heapUsed` after a forced `gc()` in a test environment.

→ [advanced](advanced.en.md#heap-snapshots)

</details>

<details><summary>6. How does `--cpu-prof` differ from `--heap-prof`?</summary>

`--cpu-prof` saves a CPU profile (where the time goes), `--heap-prof` — a sampling profile of memory allocations (who allocates).

→ [advanced](advanced.en.md#the-cpu-profile)

</details>

<details><summary>7. What is `monitorEventLoopDelay` for?</summary>

It measures event loop delay: if it is large, synchronous code blocks request handling. It complements `eventLoopUtilization`.

→ [advanced](advanced.en.md#event-loop-delay)

</details>

<details><summary>8. What are an inline cache and monomorphism?</summary>

A property access site remembers object shapes. One shape is the monomorphic (fast) case, 2–4 are polymorphic, more are megamorphic (slow).

→ [expert](expert.en.md#internals)

</details>

<details><summary>9. Why is `delete obj.prop` considered bad practice?</summary>

Deleting a non-last property moves the object to slow dictionary mode. Assign `undefined` instead or create a new object without the property.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. What are array "elements kinds"?</summary>

The internal representation: Smi, double, arbitrary values, with and without holes. Transitions only go towards a more general kind and are never undone.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>11. What happens to an array's kind after a write past its end?</summary>

Holes appear, the array becomes HOLEY, and even after reducing `length` it does not return to PACKED. The difference is usually small; measure, do not guess.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>12. When to optimize and when not?</summary>

First measure and find the bottleneck with a profiler. Readable code with the right data structures and algorithm matters more than micro-optimizations.

→ [basics](basics.en.md#when-to-optimize)

</details>


## Cheat sheet

```text
Measure     performance.now() / mark / measure, median after a warmup
CPU         node --cpu-prof app.js  -> .cpuprofile -> DevTools
Memory      v8.writeHeapSnapshot() -> DevTools -> Retainers
Event loop  monitorEventLoopDelay, eventLoopUtilization
GC          --trace-gc, PerformanceObserver("gc")
Limit       --max-old-space-size=<MB>
```

## Related materials

- [Advanced theory](advanced.en.md)
- [13 · Event loop and concurrency](../13-event-loop-and-concurrency/overview.en.md)
- [18 · Metaprogramming](../18-metaprogramming/overview.en.md)

## Sources

- [V8: Elements kinds](https://v8.dev/blog/elements-kinds)
- [V8: Maglev — V8's fastest optimizing JIT](https://v8.dev/blog/maglev)
- [V8: Fast properties in V8](https://v8.dev/blog/fast-properties)
- [Node.js: CLI options](https://nodejs.org/api/cli.html)
- [Node.js: Buffer.allocUnsafe](https://nodejs.org/api/buffer.html#static-method-bufferallocunsafesize)
