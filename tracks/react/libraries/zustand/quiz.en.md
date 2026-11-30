---
title: "Quiz: Zustand"
lang: en
track: react
kind: library
doc: quiz
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Quiz: Zustand

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `create` return?

- A) A store hook
- B) A component
- C) A context
- D) A promise

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 `setState({ label: 'y' })` with state `{ n, label }`

- A) Removes `n`
- B) Changes only `label`
- C) Errors
- D) Resets everything

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟡 Find the bug: `useStore((s) => ({ a: s.a, b: s.b }))`

<details><summary>Answer</summary>

A new object each time: an infinite loop. Use `useShallow`. → [Advanced](advanced.en.md)

</details>

## 4. 🟡 What does `partialize` do?

- A) Chooses what to save
- B) Splits the store
- C) Memoizes
- D) Cancels writing

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 5. 🔴 Why a store per request in SSR?

<details><summary>Answer</summary>

A module singleton is shared by all server requests. → [Expert](expert.en.md)

</details>
