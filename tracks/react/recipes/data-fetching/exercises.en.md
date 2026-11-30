---
title: "Exercises: data fetching"
lang: en
track: react
kind: recipe
doc: exercises
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Exercises: data fetching

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 A retry button

**Task:** let the hook retry.

<details><summary>Solution</summary>

Add an `attempt` counter to state, put it in the effect dependencies and return `retry: () => setAttempt(a => a + 1)`.

</details>

## 2. 🟡 A timeout

**Task:** abort after 5 seconds and when `id` changes.

<details><summary>Solution</summary>

```ts
const controller = new AbortController();
const signal = AbortSignal.any([controller.signal, AbortSignal.timeout(5000)]);
fetch(url, { signal });
// cleanup: controller.abort()
```

A timeout raises `TimeoutError`, a cancel raises `AbortError`.

</details>
