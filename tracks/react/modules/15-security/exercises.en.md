---
title: "Exercises: Security of a React application"
lang: en
track: react
kind: module
doc: exercises
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Exercises: Security of a React application

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A safe URL

**Task:** a function that lets through only `http` and `https`.

**Expected result:** `javascript:alert(1)` → `undefined`.

<details><summary>Hint</summary>

`new URL(value, base).protocol`.

</details>

<details><summary>Solution</summary>

```ts
function safeUrl(value: string): string | undefined {
  try {
    const url = new URL(value, 'https://teashop.example');
    return ['http:', 'https:'].includes(url.protocol) ? url.href : undefined;
  } catch {
    return undefined;
  }
}
```

An allow list instead of a deny list.

</details>

## 2. 🟡 Serializing state

**Task:** a `toScriptJson` function safe for insertion into `<script>`.

**Expected result:** the result has no `<` character, and `JSON.parse` gives the original object.

<details><summary>Hint</summary>

Replace `<` with `\u003c`.

</details>

<details><summary>Solution</summary>

```ts
const toScriptJson = (value: unknown) => JSON.stringify(value).replace(/</g, '\\u003c');
```

The escape inside a JSON string means the same character.

</details>

## 3. 🔴 Redirect after sign-in

**Task:** accept `?next=` and return only a path of your own site.

**Expected result:** `//evil.example` → `/`.

<details><summary>Hint</summary>

Compare the `origin`.

</details>

<details><summary>Solution</summary>

```ts
function nextPath(next: string, origin = 'https://teashop.example'): string {
  try {
    const url = new URL(next, origin);
    return url.origin === origin ? url.pathname + url.search : '/';
  } catch {
    return '/';
  }
}
```

The result of parsing is checked, not the start of the string.

</details>
