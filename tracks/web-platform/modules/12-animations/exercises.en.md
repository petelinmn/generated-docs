---
title: "Exercises: Animations and transitions"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 12-animations
part: 2
tags: [web-platform, css, animations, transitions, web-animations-api, view-transitions]
versions: "CSS Transitions, CSS Animations, Web Animations 1; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Animations and transitions

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A button response

**Task:** a button shrinks slightly when pressed.

**Expected result:** smoothly over 100 ms, without moving neighbours.

<details><summary>Hint</summary>

`:active` and `scale`.

</details>

<details><summary>Solution</summary>

```css
button { transition: transform 100ms ease-out; }
button:active { transform: scale(0.95); }
```

</details>

## 2. 🟡 A counter "bump"

**Task:** enlarge the cart badge and return it from script without CSS classes.

**Expected result:** a repeated call animates again.

<details><summary>Hint</summary>

`animate()`.

</details>

<details><summary>Solution</summary>

```js
const bump = () => badge.animate(
  [{ transform: 'scale(1)' }, { transform: 'scale(1.4)' }, { transform: 'scale(1)' }],
  { duration: 250, easing: 'ease-out' });
```

</details>

## 3. 🔴 Remove after fading

**Task:** fade a cart row out and remove it from the DOM.

**Expected result:** removal after the animation ends, without `setTimeout`.

<details><summary>Hint</summary>

`finished`.

</details>

<details><summary>Solution</summary>

```js
async function removeRow(row) {
  const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;
  await row.animate([{ opacity: 1 }, { opacity: 0 }], { duration: reduce ? 0 : 200, fill: 'forwards' }).finished;
  row.remove();
}
```

</details>
