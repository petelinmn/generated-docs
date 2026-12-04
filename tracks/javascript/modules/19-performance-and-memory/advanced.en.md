---
title: "Performance and memory: advanced"
lang: en
track: javascript
kind: module
doc: advanced
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Performance and memory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15; where `gc()` is needed, the process is started with `--expose-gc`.

## The V8 garbage collector

The heap is split into generations. The **young generation** (new space) is a small area of two semi-spaces: objects are created in it, and the copying Scavenge collector quickly moves live objects and drops the rest. Objects that survived collections move to the **old generation** (old space), which is collected by Mark-Compact: marking reachable objects, sweeping and, when needed, compaction. Most of the work is incremental, parallel and concurrent with the main thread to keep pauses short.

Consequences: allocating many short-lived objects is cheap; keeping many objects for a long time and highly branching graphs is expensive. The size of the old generation is limited by `--max-old-space-size` (in MB); when it is exhausted, the process terminates abnormally:

```js
import { getHeapStatistics } from "node:v8";

const s = getHeapStatistics();
console.log(Object.keys(s).slice(0, 6));
console.log("limit in MB:", Math.round(s.heap_size_limit / 1048576) >= 64);
```

```text
[
  'total_heap_size',
  'total_heap_size_executable',
  'total_physical_size',
  'total_available_size',
  'used_heap_size',
  'heap_size_limit'
]
limit in MB: true
```

```js
import { spawnSync } from "node:child_process";

const r = spawnSync(process.execPath, ["--max-old-space-size=32", "-e", "const a = []; while (true) a.push(new Array(1e5).fill(1));"], { encoding: "utf8" });
console.log("exit code is non-zero:", r.status !== 0);
console.log(/heap out of memory/.test(r.stderr));
```

```text
exit code is non-zero: true
true
```

Collections can be observed with the `--trace-gc` flag or through `PerformanceObserver`:

```js
import { spawnSync } from "node:child_process";

const code = "let a = []; for (let i = 0; i < 2e5; i++) a.push({ i }); a = null; gc();";
const r = spawnSync(process.execPath, ["--trace-gc", "--expose-gc", "-e", code], { encoding: "utf8" });
const lines = r.stdout.split(String.fromCharCode(10)).filter(Boolean);
console.log("Scavenge lines:", lines.some((l) => l.includes("Scavenge")));
console.log("Mark-Compact lines:", lines.some((l) => l.includes("Mark-Compact")));
```

```text
Scavenge lines: true
Mark-Compact lines: true
```

```js
import { PerformanceObserver, constants } from "node:perf_hooks";

const obs = new PerformanceObserver((list) => {
  for (const e of list.getEntries()) {
    const major = e.detail.kind === constants.NODE_PERFORMANCE_GC_MAJOR;
    console.log(e.entryType, "major:", major);
  }
});
obs.observe({ entryTypes: ["gc"] });

gc();                                           // forces a full (major) collection
setTimeout(() => obs.disconnect(), 50);
```

```text
gc major: true
```

## Memory leaks

An object reachable from a root (a global variable, the stack, an active timer, a listener) will not be collected. Classic causes:

**1. A cache without eviction.**

```js
const cache = new Map();                       // lives forever, never evicted
function handle(i) {
  cache.set(i, new Array(1000).fill(i));       // about 8 KB per entry
}

gc();
const before = process.memoryUsage().heapUsed;
for (let i = 0; i < 10_000; i++) handle(i);
gc();                                           // everything reachable survives
const grown = process.memoryUsage().heapUsed - before;
console.log("entries:", cache.size, "grew by more than 50 MB:", grown > 50e6);
```

```text
entries: 10000 grew by more than 50 MB: true
```

The fix is to limit the size (here a simple LRU on an ordered `Map`) or to keep values weakly:

```js
class Lru {
  #max; #map = new Map();
  constructor(max) { this.#max = max; }
  get(k) {
    if (!this.#map.has(k)) return undefined;
    const v = this.#map.get(k);
    this.#map.delete(k);
    this.#map.set(k, v);                        // move to the "most recent" end
    return v;
  }
  set(k, v) {
    this.#map.delete(k);
    this.#map.set(k, v);
    if (this.#map.size > this.#max) this.#map.delete(this.#map.keys().next().value);
  }
  get size() { return this.#map.size; }
}

const cache = new Lru(100);
gc();
const before = process.memoryUsage().heapUsed;
for (let i = 0; i < 10_000; i++) cache.set(i, new Array(1000).fill(i));
gc();
const grown = process.memoryUsage().heapUsed - before;
console.log("entries:", cache.size, "grew by less than 10 MB:", grown < 10e6);
```

```text
entries: 100 grew by less than 10 MB: true
```

**2. Event listeners.** A handler on a long-lived object holds everything it closes over. Remove handlers (`removeListener`, `once`) or remove them on an `AbortSignal` abort (through `signal.addEventListener("abort", ...)`):

```js
import { EventEmitter, getEventListeners } from "node:events";

const bus = new EventEmitter();                 // lives as long as the process
const handlers = [];
for (let i = 0; i < 12; i++) {
  const handler = () => i;
  bus.on("tick", handler);                      // added per request, never removed
  handlers.push(handler);
}
// the 11th listener makes Node.js print MaxListenersExceededWarning to stderr
console.log(getEventListeners(bus, "tick").length, bus.getMaxListeners());

for (const h of handlers) bus.off("tick", h);   // remove what you added
console.log(bus.listenerCount("tick"));

const ctl = new AbortController();
const handler = () => {};
bus.on("tick", handler);
ctl.signal.addEventListener("abort", () => bus.off("tick", handler), { once: true });
ctl.abort();                                    // tie the listener to a lifetime
console.log(bus.listenerCount("tick"));
```

```text
12 10
0
0
```

**3. Closures.** All closures of one function share a context: if at least one of them uses a large variable, it lives as long as any of them does:

```js
function leaky() {
  const big = new Array(1_000_000).fill(0);     // 8 MB
  const useBig = () => big.length;              // the second closure shares the scope with the first one
  return () => 1;
}
function tidy() {
  const big = new Array(1_000_000).fill(0);
  return () => 1;                               // nobody refers to big: it can be collected
}

function growth(factory) {
  gc();
  const before = process.memoryUsage().heapUsed;
  const kept = Array.from({ length: 20 }, factory);
  gc();
  return [process.memoryUsage().heapUsed - before > 100e6, kept.length];
}
console.log("leaky:", growth(leaky));
console.log("tidy:", growth(tidy));
```

```text
leaky: [ true, 20 ]
tidy: [ false, 20 ]
```

**4. Timers.** `setInterval` without `clearInterval` (or `unref()`) keeps both the callback and the process.

**5. Weak references.** `WeakMap`, `WeakSet` and `WeakRef` do not prevent collection ([metaprogramming](../18-metaprogramming/overview.en.md)). But the target of a `WeakRef` lives until the end of the current job:

```js
let obj = { big: new Array(1000).fill(0) };
const ref = new WeakRef(obj);
console.log(ref.deref() !== undefined);

obj = null;                                     // drop the only strong reference
await new Promise((r) => setTimeout(r, 0));     // WeakRef targets live until the end of the current job
gc();
console.log(ref.deref());
```

```text
true
undefined
```

## The CPU profile

The `--cpu-prof` flag saves a profile to a `.cpuprofile` file when the process ends (the format is read by Chrome DevTools and VS Code). The profile holds a call tree and samples; the number of samples per function shows where time goes:

```js
import { execFileSync } from "node:child_process";
import { readdirSync, readFileSync } from "node:fs";

execFileSync(process.execPath, ["--cpu-prof", "--cpu-prof-dir=prof", "app.mjs"]);
const [file] = readdirSync("prof");
const profile = JSON.parse(readFileSync(`prof/${file}`, "utf8"));
console.log(file.endsWith(".cpuprofile"), Object.keys(profile));

// self time: count samples per node id
const hits = new Map();
for (const id of profile.samples) hits.set(id, (hits.get(id) ?? 0) + 1);
const top = profile.nodes
  .map((n) => ({ name: n.callFrame.functionName || "(anonymous)", hits: hits.get(n.id) ?? 0 }))
  .sort((a, b) => b.hits - a.hits)[0];
console.log("hottest function:", top.name);
```

```text
true [ 'nodes', 'startTime', 'endTime', 'samples', 'timeDeltas' ]
hottest function: fib
```

The DevTools Performance tab works in much the same way. For memory allocation there is `--heap-prof` (a sampling allocation profile).

## Heap snapshots

```js
import { writeHeapSnapshot } from "node:v8";
import { statSync, readFileSync } from "node:fs";

const keep = Array.from({ length: 1000 }, (_, i) => ({ id: i }));
const file = writeHeapSnapshot("my.heapsnapshot");   // returns the file name
console.log(file, statSync(file).size > 1_000_000);
const snap = JSON.parse(readFileSync(file, "utf8"));
console.log(Object.keys(snap));
console.log(keep.length);
```

```text
my.heapsnapshot true
[
  'snapshot',
  'nodes',
  'edges',
  'trace_function_infos',
  'trace_tree',
  'samples',
  'locations',
  'strings'
]
1000
```

Open a snapshot in the Memory tab of Chrome DevTools: compare two snapshots and look at "Retainers", the chain of references from a root to the object. A snapshot can be requested by a signal (`--heapsnapshot-signal=SIGUSR2`) or before an abnormal exit (`--heapsnapshot-near-heap-limit`). Writing a snapshot pauses the process and needs memory of the order of the heap size.

## Event loop delay

```js
import { monitorEventLoopDelay, performance } from "node:perf_hooks";

const h = monitorEventLoopDelay({ resolution: 10 });
h.enable();
const elu0 = performance.eventLoopUtilization();

setTimeout(() => {
  const end = Date.now() + 200;
  while (Date.now() < end) {}                   // block the loop for ~200 ms
  setTimeout(() => {
    h.disable();
    const elu = performance.eventLoopUtilization(elu0);
    console.log("max delay above 100 ms:", h.max / 1e6 > 100);
    console.log("utilization between 0 and 1:", elu.utilization > 0 && elu.utilization <= 1);
    console.log(Object.keys(elu));
  }, 50);
}, 50);
```

```text
max delay above 100 ms: true
utilization between 0 and 1: true
[ 'idle', 'active', 'utilization' ]
```

`monitorEventLoopDelay` shows how late the event loop is; `eventLoopUtilization` is the share of time it is busy. A large delay means synchronous code blocks request handling: move computations to [worker threads](../13-event-loop-and-concurrency/overview.en.md) or split them up.

## Streams and buffers

Read large data with streams and backpressure instead of loading everything into memory ([module 16](../16-nodejs-files-streams-processes/overview.en.md)).

## Best practices

- Profile in conditions close to production (the same `NODE_ENV`, realistic data).
- Bound the sizes of caches and queues.
- Always remove listeners and timers when an object finishes its work.
- Set the container memory limit and `--max-old-space-size` consistently.
- Watch `heapUsed`, `eventLoopUtilization` and GC pauses in metrics.

## Common mistakes

- A forced `gc()` in production code: it is for tests and diagnostics only.
- Comparing `rss` and `heapUsed`: they are different quantities.
- Profiling with a debugger attached: the numbers are distorted.
- Taking a heap snapshot under load on a single instance.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [13 · Event loop and concurrency](../13-event-loop-and-concurrency/overview.en.md)
- [16 · Node.js: files, streams, processes](../16-nodejs-files-streams-processes/overview.en.md)
- [Pino](../../libraries/pino/overview.en.md)

## Sources

- [Node.js: diagnostics — heap snapshot, profiling](https://nodejs.org/en/learn/diagnostics/memory/using-heap-snapshot)
- [Node.js: v8.writeHeapSnapshot](https://nodejs.org/api/v8.html#v8writeheapsnapshotfilenameoptions)
- [Node.js: --cpu-prof](https://nodejs.org/api/cli.html#--cpu-prof)
- [Node.js: perf_hooks.monitorEventLoopDelay](https://nodejs.org/api/perf_hooks.html#perf_hooksmonitoreventloopdelayoptions)
- [V8: Trash talk — the Orinoco garbage collector](https://v8.dev/blog/trash-talk)
