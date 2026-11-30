---
title: "Quiz: data fetching"
lang: en
track: react
kind: recipe
doc: quiz
slug: data-fetching
part: 2
tags: [data-fetching,abort-controller,race-condition,react]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Quiz: data fetching

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [production](advanced.en.md) · 🔴 [scale](expert.en.md).

## 1. 🟢 `fetch` on a 500 response

- A) Rejects
- B) Resolves with `ok` equal to `false`
- C) Retries
- D) Hangs

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 What does the recipe's effect cleanup do?

<details><summary>Answer</summary>

Aborts the previous request. → [Minimal solution](basics.en.md)

</details>

## 3. 🟡 Find the bug: `useEffect(async () => { ... }, [])`

<details><summary>Answer</summary>

The callback returns a promise instead of a cleanup function. → [Production](advanced.en.md)

</details>

## 4. 🔴 What is a request waterfall?

<details><summary>Answer</summary>

Loads that wait for each other in sequence, adding up delays. → [Scale](expert.en.md)

</details>
