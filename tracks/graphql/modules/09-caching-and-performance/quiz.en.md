---
title: "Quiz: Caching and performance"
lang: en
track: graphql
kind: module
doc: quiz
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Caching and performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is sent instead of text?

<details><summary>Answer</summary>

A hash.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What did the server answer to an unknown hash?

<details><summary>Answer</summary>

`PersistedQueryNotFound`.

</details>

## 3. 🟢 How many times was the query parsed?

<details><summary>Answer</summary>

Once.

</details>

## 4. 🟢 Why check the hash?

<details><summary>Answer</summary>

Against planting.

</details>

## 5. 🟡 Where are objects cached by `id`?

<details><summary>Answer</summary>

In the client.

</details>

## 6. 🟡 What should a mutation return?

<details><summary>Answer</summary>

The changed object with `id`.

</details>

## 7. 🟡 What does `stripIgnoredCharacters` do?

<details><summary>Answer</summary>

Removes spare characters.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a key without variables

<details><summary>Answer</summary>

Wrong responses.

</details>

## 9. 🔴 Does APQ protect from arbitrary queries?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Plan caching for the home page

<details><summary>Answer</summary>

A trusted query, `GET`, a CDN with a short TTL, a data cache.

</details>
