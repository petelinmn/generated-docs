---
title: "Quiz: TanStack Query"
lang: en
track: react
kind: library
doc: quiz
slug: tanstack-query
part: 2
tags: [tanstack-query,react,server-state,caching,mutations]
versions: "TanStack Query 5.108, React 19.3"
status: verified
updated: 2026-11-30
---

# Quiz: TanStack Query

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What must be in a key?

- A) Everything the request depends on
- B) Only a name
- C) The time
- D) Nothing

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 How many requests do two components with one key make?

- A) 2
- B) 1
- C) 4
- D) 0

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟡 How many attempts does a failing query make by default?

- A) 1
- B) 3
- C) 4
- D) Forever

<details><summary>Answer</summary>

**C.** The first plus three retries. → [Advanced](advanced.en.md)

</details>

## 4. 🟡 Background refresh: `status` and `isFetching`

<details><summary>Answer</summary>

`success` and `true`. → [Advanced](advanced.en.md)

</details>

## 5. 🔴 Where is the snapshot taken in an optimistic update?

- A) `onMutate`
- B) `onSuccess`
- C) `queryFn`
- D) `onSettled`

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>
