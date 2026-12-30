---
title: "Exercises: Cascade and selectors"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 03-css-cascade-and-selectors
part: 1
tags: [web-platform, css, cascade, specificity, selectors, inheritance, custom-properties]
versions: "CSS Cascading and Inheritance Level 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Cascade and selectors

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Without !important

**Task:** there is `#sidebar .link { color: gray; }` and a link with classes `link active` inside `#sidebar`. Make the active link black.

**Expected result:** the active one is black, the others gray.

<details><summary>Hint</summary>

You need specificity above 1-1-0.

</details>

<details><summary>Solution</summary>

```css
#sidebar .link.active { color: black; }
```

Better: remove the ID from the original rule — `.sidebar .link` and `.link.active` after it.

</details>

## 2. 🟡 A theme with variables

**Task:** the accent colour is set once, the `.promo` block changes it only inside itself.

**Expected result:** links outside `.promo` are green, inside red, with one rule for links.

<details><summary>Hint</summary>

Variables are inherited.

</details>

<details><summary>Solution</summary>

```css
:root { --accent: darkgreen; }
.promo { --accent: firebrick; }
a { color: var(--accent); }
```

</details>

## 3. 🔴 A library below your styles

**Task:** a library sets `#app .btn { background: gray; }`. Override it with one class `.buy` without touching the library code.

**Expected result:** a button with `class="btn buy"` is green.

<details><summary>Hint</summary>

Include the library inside a layer.

</details>

<details><summary>Solution</summary>

```css
@layer library, app;
@layer library { #app .btn { background: gray; } }
@layer app { .buy { background: darkgreen; } }
```

With a file: `@import url("library.css") layer(library);`.

</details>
