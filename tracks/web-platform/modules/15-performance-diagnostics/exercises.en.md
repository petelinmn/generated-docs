---
title: "Exercises: Performance diagnostics"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Exercises: Performance diagnostics

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Measure a section

**Task:** print the time of building a list of 5000 rows.

**Expected result:** a number of milliseconds.

<details><summary>Hint</summary>

`performance.measure`.

</details>

<details><summary>Solution</summary>

```js
performance.mark('list');
for (let i = 0; i < 5000; i++) document.body.append(Object.assign(document.createElement('p'), { textContent: i }));
document.body.offsetHeight; // include layout in the measurement
console.log(performance.measure('list', 'list').duration);
```

</details>

## 2. 🟡 A long task observer

**Task:** report every task longer than 50 ms.

**Expected result:** the duration in the console.

<details><summary>Hint</summary>

`type: 'longtask'`.

</details>

<details><summary>Solution</summary>

```js
new PerformanceObserver(l => {
  for (const e of l.getEntries()) console.log('long task', Math.round(e.duration));
}).observe({ type: 'longtask', buffered: true });
```

</details>

## 3. 🔴 A bounded cache

**Task:** a cache of at most 100 entries, evicting the least recently used.

**Expected result:** the size never grows above 100.

<details><summary>Hint</summary>

`Map` remembers insertion order.

</details>

<details><summary>Solution</summary>

```js
const cache = new Map();
function get(key, make) {
  const value = cache.has(key) ? cache.get(key) : make(key);
  cache.delete(key);
  cache.set(key, value);
  if (cache.size > 100) cache.delete(cache.keys().next().value);
  return value;
}
```

</details>
