---
title: "Quiz: 05 · sqlc"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 05 · sqlc

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does sqlc read?

<details>
<summary>Answer</summary>


A schema and queries in SQL. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does an `:execrows` method return?

- A) a row
- B) a slice
- C) the number of changed rows
- D) nothing

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 The type of a nullable `text` with pgx?

<details>
<summary>Answer</summary>


`pgtype.Text`. → [Basics](basics.en.md)


</details>

## 4. 🟢 When is a typo in a column name found?

<details>
<summary>Answer</summary>


At `sqlc generate`. → [Basics](basics.en.md)


</details>

## 5. 🟢 How to call methods in a transaction?

<details>
<summary>Answer</summary>


`queries.WithTx(tx)`. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `sqlc.embed` do?

<details>
<summary>Answer</summary>


Nests the table struct in the result row. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to check in CI that the code is not stale?

<details>
<summary>Answer</summary>


`sqlc diff`. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 What does an empty `:many` return by default?

<details>
<summary>Answer</summary>


`nil`. → [Expert](expert.en.md)


</details>

## 9. 🔴 How to pass a list of identifiers?

<details>
<summary>Answer</summary>


`= ANY($1::bigint[])`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does sqlc check queries against a real database by default?

<details>
<summary>Answer</summary>


No: against the schema in files. → [Expert](expert.en.md)


</details>
