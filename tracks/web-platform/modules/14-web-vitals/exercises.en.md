---
title: "Exercises: Core Web Vitals"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Core Web Vitals

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 What is the LCP

**Task:** print the tag and time of LCP candidates.

**Expected result:** the last line is the final element.

<details><summary>Hint</summary>

`buffered: true`.

</details>

<details><summary>Solution</summary>

```js
new PerformanceObserver(l => {
  for (const e of l.getEntries()) console.log(e.element?.localName, Math.round(e.startTime));
}).observe({ type: 'largest-contentful-paint', buffered: true });
```

</details>

## 2. 🟡 What shifted

**Task:** print the elements that took part in shifts.

**Expected result:** the score and the elements.

<details><summary>Hint</summary>

`entry.sources`.

</details>

<details><summary>Solution</summary>

```js
new PerformanceObserver(l => {
  for (const e of l.getEntries())
    if (!e.hadRecentInput) console.log(e.value.toFixed(3), e.sources.map(s => s.node?.localName ?? s.node?.nodeName));
}).observe({ type: 'layout-shift', buffered: true });
```

</details>

## 3. 🔴 A custom metric

**Task:** measure when the user is shown a price loaded by a request.

**Expected result:** a `measure` entry named `price-visible`.

<details><summary>Hint</summary>

Mark after a frame.

</details>

<details><summary>Solution</summary>

```js
const price = await (await fetch('/price')).text();
document.querySelector('#price').textContent = price;
requestAnimationFrame(() => setTimeout(() => performance.measure('price-visible', { start: 0 })));
```

This is an approximation: the moment right after the frame is painted.

</details>
