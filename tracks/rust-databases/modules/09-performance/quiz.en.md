---
title: "Quiz: 09 · Performance"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 09-performance
part: 3
tags: [rust, sqlx, performance, bulk-insert, n-plus-one, connection-pool, explain]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A page has 50 products, with a query for reviews for each. How many queries?

- A) 1
- B) 50
- C) 51
- D) 100

<details>
<summary>Answer</summary>


**C.** One for the list and fifty for the reviews. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is inserting in one transaction faster?

<details>
<summary>Answer</summary>


The log is written to disk once. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `UNNEST($1::text[], $2::int[])` do?

<details>
<summary>Answer</summary>


Turns arrays into table rows. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does a `Seq Scan` on a large table with a selective condition mean?

<details>
<summary>Answer</summary>


Looking through all rows: probably an index is missing. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why did the sort disappear in the second plan?

<details>
<summary>Answer</summary>


The index already keeps the rows in the needed order. → [Basics](basics.en.md)


</details>

## 6. 🟡 What replaces `OFFSET 190000`?

<details>
<summary>Answer</summary>


The condition `id > last`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The database processor is 100% busy. Does a larger pool help?

<details>
<summary>Answer</summary>


No, it gets worse. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Both `COPY` and `ON CONFLICT` are needed. What to do?

<details>
<summary>Answer</summary>


`COPY` into a temporary table, then `INSERT … SELECT … ON CONFLICT`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Does `= ANY($1)` keep the order of the array?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is `IN` of varying length worse than `ANY`?

<details>
<summary>Answer</summary>


Every text is prepared separately and litters the cache. → [Expert](expert.en.md)


</details>
