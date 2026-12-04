---
title: "Exercises: Performance and memory"
lang: en
track: javascript
kind: module
doc: exercises
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Exercises: Performance and memory

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Node.js 24.

## 1. 🟢 The median of measurements

**Task:** write `median(fn, runs)` that warms up `fn`, runs it `runs` times and returns the median time. Check that the result is a positive number and that `fn` was called `warmup + runs` times.

**Expected result:** `number true 8`

<details><summary>Hint</summary>

Sort the array of measurements and take the middle element.

</details>

<details><summary>Solution</summary>

```js
function median(fn, runs, warmup = 3) {
  for (let i = 0; i < warmup; i++) fn();
  const times = [];
  for (let i = 0; i < runs; i++) {
    const t0 = performance.now();
    fn();
    times.push(performance.now() - t0);
  }
  times.sort((a, b) => a - b);
  return times[Math.floor(times.length / 2)];
}

let calls = 0;
const m = median(() => { calls++; let s = 0; for (let i = 0; i < 1e5; i++) s += i; return s; }, 5);
console.log(typeof m, m >= 0, calls);
```

```text
number true 8
```

</details>

## 2. 🟡 A listener leak

**Task:** in the code a subscriber is added on every request and never removed. Fix it using `AbortSignal` so that the number of listeners returns to zero after a "request".

**Expected result:** `before: 3`, `after: 0`

<details><summary>Hint</summary>

In the signal's `abort` event handler call `bus.off(...)`.

</details>

<details><summary>Solution</summary>

```js
import { EventEmitter } from "node:events";

const bus = new EventEmitter();
const controllers = [];
for (let i = 0; i < 3; i++) {
  const ctl = new AbortController();
  const handler = () => {};
  bus.on("data", handler);
  ctl.signal.addEventListener("abort", () => bus.off("data", handler), { once: true });
  controllers.push(ctl);
}
console.log("before:", bus.listenerCount("data"));
controllers.forEach((c) => c.abort());
console.log("after:", bus.listenerCount("data"));
```

```text
before: 3
after: 0
```

</details>

## 3. 🔴 The hottest function

**Task:** run a program with `--cpu-prof` from a script and print the name of the function with the most samples (self time) — it must be `heavy`.

**Expected result:** `heavy`

<details><summary>Hint</summary>

Count `profile.samples` by id and match them with `profile.nodes[].callFrame.functionName`.

</details>

<details><summary>Solution</summary>

`app.mjs`:

```js
function heavy() { let s = 0; for (let i = 0; i < 3e8; i++) s += i % 7; return s; }
function light() { return 1; }
light();
heavy();
```

```js
import { execFileSync } from "node:child_process";
import { readdirSync, readFileSync } from "node:fs";

execFileSync(process.execPath, ["--cpu-prof", "--cpu-prof-dir=prof", "app.mjs"]);
const profile = JSON.parse(readFileSync("prof/" + readdirSync("prof")[0], "utf8"));
const hits = new Map();
for (const id of profile.samples) hits.set(id, (hits.get(id) ?? 0) + 1);
const byName = new Map();
for (const n of profile.nodes) {
  const name = n.callFrame.functionName || "(anonymous)";
  byName.set(name, (byName.get(name) ?? 0) + (hits.get(n.id) ?? 0));
}
console.log([...byName].sort((a, b) => b[1] - a[1])[0][0]);
```

```text
heavy
```

</details>
