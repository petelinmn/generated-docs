---
title: "Exercises: How a page works"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 01-how-a-page-works
part: 1
tags: [web-platform, html, dom, html-parsing, script-loading, devtools]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: How a page works

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Counting elements

**Task:** print the number of elements inside `body` of the Tea Shop page.

**Expected result:** a number for your markup (4 for the original).

<details><summary>Hint</summary>

`querySelectorAll('*')`.

</details>

<details><summary>Solution</summary>

```js
console.log(document.body.querySelectorAll('*').length);
```

Four elements: `h1`, `p`, `strong`, `script`.

</details>

## 2. 🟡 A safe greeting

**Task:** show the name from the `?name=` parameter so that markup in it does not execute.

**Expected result:** for `?name=<b>x</b>` the page shows the text `<b>x</b>`.

<details><summary>Hint</summary>

`URLSearchParams` and `textContent`.

</details>

<details><summary>Solution</summary>

```js
const name = new URLSearchParams(location.search).get('name') ?? 'guest';
document.querySelector('h1').textContent = `Hello, ${name}`;
```

</details>

## 3. 🔴 A loading timeline

**Task:** print when `DOMContentLoaded` and `load` happen, counted from the start of navigation.

**Expected result:** two lines, the second not less than the first.

<details><summary>Hint</summary>

`performance.getEntriesByType('navigation')`; the values are filled after `load`.

</details>

<details><summary>Solution</summary>

```js
addEventListener('load', () => setTimeout(() => {
  const [nav] = performance.getEntriesByType('navigation');
  console.log('DOMContentLoaded', Math.round(nav.domContentLoadedEventEnd));
  console.log('load', Math.round(nav.loadEventEnd));
}));
```

`setTimeout` lets the `load` handler finish first.

</details>
