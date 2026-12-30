---
title: "Quiz: Federation and evolution"
lang: en
track: graphql
kind: module
doc: quiz
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Federation and evolution

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How is a field removed?

<details><summary>Answer</summary>

Through deprecation.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `@deprecated` do?

<details><summary>Answer</summary>

Warns.

</details>

## 3. 🟢 Why does `Float!` → `Float` break?

<details><summary>Answer</summary>

`null` becomes possible.

</details>

## 4. 🟢 Why does a new `locale: String!` argument break?

<details><summary>Answer</summary>

Old queries do not pass it.

</details>

## 5. 🟡 How is a new enum value classified?

<details><summary>Answer</summary>

Dangerous.

</details>

## 6. 🟡 What is a subgraph?

<details><summary>Answer</summary>

A service schema.

</details>

## 7. 🟡 Who merges responses?

<details><summary>Answer</summary>

The router.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: remove a field in the same PR that adds its replacement

<details><summary>Answer</summary>

Clients have no time to move.

</details>

## 9. 🔴 Does one team need federation?

<details><summary>Answer</summary>

Usually not.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Plan a rename

<details><summary>Answer</summary>

Add, deprecate, move clients, measure, remove.

</details>
