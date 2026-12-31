---
title: "Quiz: 09 · Bulk operations and performance"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 09-bulk-and-performance
part: 3
tags: [go, postgresql, performance, bulk-insert, query-optimization, pagination]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Bulk operations and performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 200 thousand rows have to be inserted into an empty table. What is the fastest?

- A) `INSERT` in a loop
- B) `INSERT` in a loop inside a transaction
- C) `Batch`
- D) `CopyFrom`

<details>
<summary>Answer</summary>


**D.** A stream of rows without parsing SQL. → [Basics](basics.en.md)


</details>

## 2. 🟢 A page of 50 orders makes 51 queries. What is it called?

<details>
<summary>Answer</summary>


N+1; the rows are taken with one query with `ANY`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is `unnest` more convenient than `COPY` for updating prices?

<details>
<summary>Answer</summary>


It allows `ON CONFLICT` and `RETURNING`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `Seq Scan` in a plan show?

<details>
<summary>Answer</summary>


The database reads the whole table. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is dangerous about `EXPLAIN ANALYZE DELETE`?

<details>
<summary>Answer</summary>


It performs the deletion. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does page 20,000 open slowly?

<details>
<summary>Answer</summary>


`OFFSET` reads all skipped rows. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 An export of a million rows ate the memory. What do you change?

<details>
<summary>Answer</summary>


`ForEachRow` instead of `CollectRows`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The plan estimates 10 rows, in fact there are 100 thousand. The first step?

<details>
<summary>Answer</summary>


`ANALYZE`: the statistics are outdated. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 A query slowed down after the fifth execution. Why?

<details>
<summary>Answer</summary>


The database switched to a generic plan. → [Expert](expert.en.md)


</details>

## 10. 🔴 The third query of a batch failed, there was no explicit transaction. What about the first two?

<details>
<summary>Answer</summary>


Cancelled: a batch has an implicit common transaction. → [Expert](expert.en.md)


</details>
