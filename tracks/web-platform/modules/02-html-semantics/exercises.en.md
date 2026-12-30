---
title: "Exercises: HTML semantics"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 02-html-semantics
part: 1
tags: [web-platform, html, semantic-html, landmarks, accessibility-tree]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: HTML semantics

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Fix the menu

**Task:** rewrite `<div class="menu"><div onclick="location.hash='catalog'">Catalog</div></div>` by meaning.

**Expected result:** the link is reachable with Tab, the block is seen as navigation.

<details><summary>Hint</summary>

`nav`, a list and `a href`.

</details>

<details><summary>Solution</summary>

```html
<nav aria-label="Main">
  <ul>
    <li><a href="#catalog">Catalog</a></li>
  </ul>
</nav>
```

</details>

## 2. 🟡 A page outline

**Task:** print the page headings indented by level.

**Expected result:** for the product page — `Green tea`, and `Brewing` indented under it.

<details><summary>Hint</summary>

The level number is the second character of `localName`.

</details>

<details><summary>Solution</summary>

```js
document.querySelectorAll('h1, h2, h3, h4, h5, h6').forEach(h => {
  console.log('  '.repeat(Number(h.localName[1]) - 1) + h.textContent);
});
```

```text
Green tea
  Brewing
```

</details>

## 3. 🔴 Find images without alt

**Task:** print `src` of all images without an `alt` attribute, telling them from decorative ones with `alt=""`.

**Expected result:** for `<img src="a.png" alt=""><img src="b.png">` only `b.png`.

<details><summary>Hint</summary>

The `:not([alt])` selector.

</details>

<details><summary>Solution</summary>

```js
document.querySelectorAll('img:not([alt])').forEach(img => console.log(img.getAttribute('src')));
```

</details>
