---
title: "Quiz: GraphQL basics"
lang: en
track: graphql
kind: module
doc: quiz
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: GraphQL basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Who chooses the response fields?

<details><summary>Answer</summary>

The client.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a schema describe?

<details><summary>Answer</summary>

Types and operations.

</details>

## 3. 🟢 What if a missing field is asked?

<details><summary>Answer</summary>

A validation error without `data`.

</details>

## 4. 🟢 What does `product(id: "9")` return in the example?

<details><summary>Answer</summary>

`null` without an error.

</details>

## 5. 🟡 What HTTP code did the wrong query get in the example?

<details><summary>Answer</summary>

200.

</details>

## 6. 🟡 Can an object be asked without selecting fields?

<details><summary>Answer</summary>

No.

</details>

## 7. 🟡 What are `variables` for?

<details><summary>Answer</summary>

Passing values apart from the text.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a client checks only `response.ok`

<details><summary>Answer</summary>

It misses `errors`.

</details>

## 9. 🔴 Why is HTTP caching harder than with REST?

<details><summary>Answer</summary>

One address and `POST`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 When not to choose GraphQL?

<details><summary>Answer</summary>

A simple API, files, reliance on HTTP caching.

</details>
