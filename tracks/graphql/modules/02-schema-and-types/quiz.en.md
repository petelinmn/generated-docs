---
title: "Quiz: Schema and types"
lang: en
track: graphql
kind: module
doc: quiz
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Schema and types

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which type may be `null` by default?

<details><summary>Answer</summary>

Any without `!`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What for an order status?

<details><summary>Answer</summary>

`enum`.

</details>

## 3. 🟢 How to select a field only of `Tea`?

<details><summary>Answer</summary>

`... on Tea`.

</details>

## 4. 🟢 Does a union have shared fields?

<details><summary>Answer</summary>

No.

</details>

## 5. 🟡 What does `partly` return in the example?

<details><summary>Answer</summary>

`["a", null]`.

</details>

## 6. 🟡 Why did `data` become `null`?

<details><summary>Answer</summary>

All levels are non-null.

</details>

## 7. 🟡 What does the error `path` show?

<details><summary>Answer</summary>

The place in the response.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `price: Float!` for money

<details><summary>Answer</summary>

Binary fraction imprecision.

</details>

## 9. 🔴 What goes null if `me.avatar: String!` is missing and `me: User`?

<details><summary>Answer</summary>

The whole `me`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 When is an interface better than a union?

<details><summary>Answer</summary>

When clients need shared fields.

</details>
