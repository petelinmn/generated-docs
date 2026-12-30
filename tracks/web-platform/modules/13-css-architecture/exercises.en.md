---
title: "Exercises: CSS architecture"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 13-css-architecture
part: 2
tags: [web-platform, css, css-architecture, design-tokens, bem, css-modules, theming]
versions: "CSS Cascading and Inheritance 5; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: CSS architecture

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Rename by BEM

**Task:** `.card .title.big` → BEM names.

**Expected result:** one class per rule.

<details><summary>Hint</summary>

A modifier.

</details>

<details><summary>Solution</summary>

```css
.card__title { font-size: 1rem; }
.card__title--big { font-size: 1.5rem; }
```

</details>

## 2. 🟡 A dark theme by setting

**Task:** the theme follows the system, but a `data-theme` attribute overrides it.

**Expected result:** without the attribute it follows the system.

<details><summary>Hint</summary>

`color-scheme` and `light-dark()`.

</details>

<details><summary>Solution</summary>

```css
:root { color-scheme: light dark; --color-accent: light-dark(darkgreen, lightgreen); }
:root[data-theme="light"] { color-scheme: light; }
:root[data-theme="dark"] { color-scheme: dark; }
```

</details>

## 3. 🔴 Migration

**Task:** there is `legacy.css` with `#app .btn`. A new `.button` must win without editing the old file.

**Expected result:** the new class applies to an element with both classes.

<details><summary>Hint</summary>

A layer at import.

</details>

<details><summary>Solution</summary>

```css
@layer legacy, components;
@import url("legacy.css") layer(legacy);
@layer components { .button { background: darkgreen; } }
```

`@import` must come before other rules; a layer order statement before it is allowed.

</details>
