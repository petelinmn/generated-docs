---
title: "Quiz: Resolvers"
lang: en
track: graphql
kind: module
doc: quiz
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Resolvers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a resolver's first argument?

<details><summary>Answer</summary>

The parent value.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where do request-wide objects live?

<details><summary>Answer</summary>

In the context.

</details>

## 3. 🟢 Which resolver was called first in the example?

<details><summary>Answer</summary>

`products`.

</details>

## 4. 🟢 What happened to the black tea reviews?

<details><summary>Answer</summary>

`null` and an error.

</details>

## 5. 🟡 Why both `start` before `end`?

<details><summary>Answer</summary>

Siblings run concurrently.

</details>

## 6. 🟡 What does `path` show?

<details><summary>Answer</summary>

Where the error is.

</details>

## 7. 🟡 Does `Review.text` need a resolver?

<details><summary>Answer</summary>

No.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a module-level cache for all requests

<details><summary>Answer</summary>

Leaks of other and stale data.

</details>

## 9. 🔴 How to keep internal messages from clients?

<details><summary>Answer</summary>

Mask unexpected errors.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What type for a field from an unreliable service?

<details><summary>Answer</summary>

A nullable type.

</details>
