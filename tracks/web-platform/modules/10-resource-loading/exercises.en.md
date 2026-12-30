---
title: "Exercises: Resource loading"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 10-resource-loading
part: 2
tags: [web-platform, performance, resource-loading, preload, lazy-loading, render-blocking]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Resource loading

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 List blocking resources

**Task:** print resources that delayed rendering.

**Expected result:** addresses with `renderBlockingStatus === 'blocking'`.

<details><summary>Hint</summary>

Resource Timing.

</details>

<details><summary>Solution</summary>

```js
performance.getEntriesByType('resource')
  .filter(e => e.renderBlockingStatus === 'blocking')
  .forEach(e => console.log(e.name));
```

The property exists in Chromium; other browsers may lack it.

</details>

## 2. 🟡 A map on demand

**Task:** load `map.js` only after a click, without loading it twice.

**Expected result:** one request in Network for two clicks.

<details><summary>Hint</summary>

A module is cached by itself.

</details>

<details><summary>Solution</summary>

```js
document.querySelector('#map').addEventListener('click', async () => {
  const { openMap } = await import('./map.js');
  openMap();
});
```

</details>

## 3. 🔴 Fix the page

**Task:** `head` has a synchronous third-party script, a font from CSS arrives late, the main image is lazy. Rewrite the markup.

**Expected result:** the script does not block, the font is requested early, the image is not deferred.

<details><summary>Hint</summary>

`async`, `preload`, `fetchpriority`.

</details>

<details><summary>Solution</summary>

```html
<head>
  <link rel="preload" href="tea.woff2" as="font" type="font/woff2" crossorigin>
  <link rel="stylesheet" href="styles.css">
  <script src="https://example.com/analytics.js" async></script>
</head>
<body>
  <img src="hero.jpg" width="800" height="400" fetchpriority="high" alt="Green tea">
</body>
```

</details>
