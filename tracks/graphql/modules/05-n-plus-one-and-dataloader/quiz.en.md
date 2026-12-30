---
title: "Quiz: N+1 and DataLoader"
lang: en
track: graphql
kind: module
doc: quiz
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: N+1 and DataLoader

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many author queries did the naive version make?

<details><summary>Answer</summary>

Five.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 And with the loader?

<details><summary>Answer</summary>

One.

</details>

## 3. 🟢 Why only 1 and 2 in `IN`?

<details><summary>Answer</summary>

The per-key cache.

</details>

## 4. 🟢 What does a batch function take?

<details><summary>Answer</summary>

An array of keys.

</details>

## 5. 🟡 In which order to return?

<details><summary>Answer</summary>

Key order.

</details>

## 6. 🟡 Where to create a loader?

<details><summary>Answer</summary>

For every request.

</details>

## 7. 🟡 What does `maxBatchSize` do?

<details><summary>Answer</summary>

Limits a batch.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: return database rows as is

<details><summary>Answer</summary>

The order is broken.

</details>

## 9. 🔴 Why does `await` in a loop hurt?

<details><summary>Answer</summary>

Keys leave one by one.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to protect the fix from regression?

<details><summary>Answer</summary>

A test counting queries.

</details>
