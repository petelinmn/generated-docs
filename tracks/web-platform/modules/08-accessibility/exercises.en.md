---
title: "Exercises: Accessibility"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 08-accessibility
part: 2
tags: [web-platform, accessibility, wcag, aria, keyboard-navigation, focus-management]
versions: "WCAG 2.2, WAI-ARIA 1.2; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Accessibility

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A name for a button

**Task:** name the "×" button in the cart "Remove green tea".

**Expected result:** `button "Remove green tea"` in the accessibility tree.

<details><summary>Hint</summary>

`aria-label`.

</details>

<details><summary>Solution</summary>

```html
<button type="button" aria-label="Remove green tea">×</button>
```

</details>

## 2. 🟡 Find nameless buttons

**Task:** print buttons without text, `aria-label` or an image with `alt`.

**Expected result:** only the problem buttons.

<details><summary>Hint</summary>

This is a simplified check, not the full name algorithm.

</details>

<details><summary>Solution</summary>

```js
document.querySelectorAll('button').forEach(b => {
  const named = b.textContent.trim() || b.getAttribute('aria-label') || b.getAttribute('aria-labelledby') || b.querySelector('img[alt]:not([alt=""])');
  if (!named) console.log(b.outerHTML);
});
```

</details>

## 3. 🔴 Focus after deletion

**Task:** after deleting a cart row move focus to the next row's button, or to the heading if there are no rows.

**Expected result:** focus never goes to `body`.

<details><summary>Hint</summary>

Find the neighbour before removing.

</details>

<details><summary>Solution</summary>

```js
list.addEventListener('click', e => {
  const button = e.target.closest('button');
  if (!button) return;
  const row = button.closest('li');
  const next = row.nextElementSibling ?? row.previousElementSibling;
  row.remove();
  (next?.querySelector('button') ?? document.querySelector('h2[tabindex="-1"]')).focus();
});
```

</details>
