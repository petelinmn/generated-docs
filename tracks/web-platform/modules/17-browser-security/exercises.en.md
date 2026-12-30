---
title: "Exercises: Security in the browser"
lang: en
track: web-platform
kind: module
doc: exercises
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Exercises: Security in the browser

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A safe list

**Task:** output an array of reviews without `innerHTML`.

**Expected result:** tags are visible as text.

<details><summary>Hint</summary>

`replaceChildren`.

</details>

<details><summary>Solution</summary>

```js
list.replaceChildren(...reviews.map(r => Object.assign(document.createElement('li'), { textContent: r })));
```

</details>

## 2. 🟡 Checking a link

**Task:** allow only `http` and `https` in a user's site address.

**Expected result:** `javascript:` is rejected.

<details><summary>Hint</summary>

The `URL` class.

</details>

<details><summary>Solution</summary>

```js
function safeUrl(value) {
  try {
    const url = new URL(value, location.href);
    return ['http:', 'https:'].includes(url.protocol) ? url.href : null;
  } catch { return null; }
}
```

</details>

## 3. 🔴 CORS with a list

**Task:** allow two origins with cookies.

**Expected result:** others get no headers; the cache tells origins apart.

<details><summary>Hint</summary>

`Vary`.

</details>

<details><summary>Solution</summary>

```js
const ALLOWED = new Set(['https://shop.example', 'https://admin.example']);
function cors(req, res) {
  res.setHeader('Vary', 'Origin');
  if (!ALLOWED.has(req.headers.origin)) return;
  res.setHeader('Access-Control-Allow-Origin', req.headers.origin);
  res.setHeader('Access-Control-Allow-Credentials', 'true');
}
```

</details>
