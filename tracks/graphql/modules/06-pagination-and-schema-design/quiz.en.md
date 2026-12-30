---
title: "Quiz: Pagination and schema design"
lang: en
track: graphql
kind: module
doc: quiz
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Quiz: Pagination and schema design

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a cursor?

<details><summary>Answer</summary>

A position mark.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is in the example `pageInfo`?

<details><summary>Answer</summary>

`hasNextPage` and `endCursor`.

</details>

## 3. 🟢 Who parses a cursor?

<details><summary>Answer</summary>

Only the server.

</details>

## 4. 🟢 What did the second page start with?

<details><summary>Answer</summary>

Tea 3.

</details>

## 5. 🟡 What would happen with offset?

<details><summary>Answer</summary>

Tea 3 skipped.

</details>

## 6. 🟡 Why read an extra row?

<details><summary>Answer</summary>

For `hasNextPage`.

</details>

## 7. 🟡 When is offset fine?

<details><summary>Answer</summary>

Page numbers and rare changes.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: no bound on `first`

<details><summary>Answer</summary>

Everything can be asked.

</details>

## 9. 🔴 How to page by price?

<details><summary>Answer</summary>

A cursor of price and id.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is base64 no protection?

<details><summary>Answer</summary>

Easily decoded and forged.

</details>
