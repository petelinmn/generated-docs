---
title: "Exercises: Browser rendering"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Exercises: Browser rendering

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 One recalculation

**Task:** rewrite `for (const c of cards) c.style.width = box.offsetWidth + 'px';`.

**Expected result:** one forced layout.

<details><summary>Hint</summary>

Move the read out.

</details>

<details><summary>Solution</summary>

```js
const width = box.offsetWidth + 'px';
for (const c of cards) c.style.width = width;
```

</details>

## 2. 🟡 A frame counter

**Task:** count frames in a second.

**Expected result:** about the screen rate on an idle page.

<details><summary>Hint</summary>

`requestAnimationFrame` and a timestamp.

</details>

<details><summary>Solution</summary>

```js
let frames = 0;
const start = performance.now();
function tick(now) {
  frames++;
  if (now - start < 1000) requestAnimationFrame(tick);
  else console.log(frames);
}
requestAnimationFrame(tick);
```

</details>

## 3. 🔴 Processing in chunks

**Task:** process 100,000 items without creating tasks longer than 50 ms.

**Expected result:** `PerformanceObserver` reports no long tasks, input responds.

<details><summary>Hint</summary>

Yield by time, not by item count.

</details>

<details><summary>Solution</summary>

```js
async function run(n, work) {
  let last = performance.now();
  for (let i = 0; i < n; i++) {
    work(i);
    if (performance.now() - last > 30) {
      await new Promise(r => setTimeout(r));
      last = performance.now();
    }
  }
}
```

</details>
