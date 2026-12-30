---
title: "Exercises: Forms"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 07-forms
part: 1
tags: [web-platform, html, forms, constraint-validation, form-data]
versions: "HTML Living Standard; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Forms

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A search form

**Task:** a search whose result can be shared as a link.

**Expected result:** an address like `/search?q=tea`.

<details><summary>Hint</summary>

The default method.

</details>

<details><summary>Solution</summary>

```html
<form action="/search" role="search">
  <label>Search <input type="search" name="q" required></label>
  <button>Find</button>
</form>
```

</details>

## 2. 🟡 Passwords match

**Task:** show a built-in message if the `password` and `repeat` fields differ.

**Expected result:** `checkValidity()` returns `false` while the passwords differ.

<details><summary>Hint</summary>

`setCustomValidity` on the `input` event.

</details>

<details><summary>Solution</summary>

```js
const { password, repeat } = form.elements;
const check = () => repeat.setCustomValidity(password.value === repeat.value ? '' : 'Passwords differ');
password.addEventListener('input', check);
repeat.addEventListener('input', check);
```

</details>

## 3. 🔴 Protection against double submission

**Task:** send with `fetch` without allowing a second request while the first is running.

**Expected result:** two quick clicks give one request.

<details><summary>Hint</summary>

A flag in the `submit` handler.

</details>

<details><summary>Solution</summary>

```js
let sending = false;
form.addEventListener('submit', async e => {
  e.preventDefault();
  if (sending) return;
  sending = true;
  try {
    await fetch(form.action, { method: 'POST', body: new URLSearchParams(new FormData(form, e.submitter)) });
  } finally {
    sending = false;
  }
});
```

This is a convenience for the user; repeats at the data level are prevented by the server.

</details>
