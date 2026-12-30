---
title: "Quiz: Queries and mutations"
lang: en
track: graphql
kind: module
doc: quiz
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Queries and mutations

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to declare a variable?

<details><summary>Answer</summary>

`($id: ID!)` in the operation header.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a fragment?

<details><summary>Answer</summary>

A field set.

</details>

## 3. 🟢 What is an alias for?

<details><summary>Answer</summary>

Two calls of one field.

</details>

## 4. 🟢 What `quantity` did the first order get?

<details><summary>Answer</summary>

1.

</details>

## 5. 🟡 Where is the refusal for `quantity: 0`?

<details><summary>Answer</summary>

In `userErrors`.

</details>

## 6. 🟡 Was the resolver called without `item`?

<details><summary>Answer</summary>

No.

</details>

## 7. 🟡 Why is `second` `null`?

<details><summary>Answer</summary>

No second order was created.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a mutation returns `Boolean`

<details><summary>Answer</summary>

The client gets no object and no reason.

</details>

## 9. 🔴 What if the second mutation in a document fails?

<details><summary>Answer</summary>

The first stays done.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design order cancellation

<details><summary>Answer</summary>

`cancelOrder(input)` → payload with the order and `userErrors`, an idempotency key.

</details>
