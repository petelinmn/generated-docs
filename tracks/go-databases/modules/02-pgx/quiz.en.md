---
title: "Quiz: 02 · pgx"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 02-pgx
part: 1
tags: [golang, pgx, postgresql, jsonb, batch]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Quiz: 02 · pgx

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `CollectRows` do?

- A) only closes rows
- B) reads all rows, converts and closes
- C) opens a transaction
- D) creates a pool

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 A `[]string` slice goes into a column of type:

<details>
<summary>Answer</summary>


`text[]`. → [Basics](basics.en.md)


</details>

## 3. 🟢 `RowToStructByName` and a field without a column:

- A) stays zero
- B) an error
- C) a panic
- D) the whole row is ignored

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `CollectExactlyOneRow` with no rows:

<details>
<summary>Answer</summary>


`pgx.ErrNoRows`. → [Basics](basics.en.md)


</details>

## 5. 🟡 `@name` in a query:

<details>
<summary>Answer</summary>


A named argument of `pgx.NamedArgs`. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 The second batch command failed. The first one:

- A) stays
- B) is cancelled
- C) runs twice
- D) is unknown

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A `NOTIFY` without listeners:

<details>
<summary>Answer</summary>


Is lost. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 The default execution mode:

- A) `SimpleProtocol`
- B) `CacheStatement`
- C) `Exec`
- D) `DescribeExec`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 9. 🔴 The first `SELECT *` after `ALTER TABLE ADD COLUMN` on the same connection:

<details>
<summary>Answer</summary>


The "cached plan must not change result type" error. → [Expert](expert.en.md)


</details>

## 10. 🔴 Is `*pgx.Conn` concurrency safe?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
