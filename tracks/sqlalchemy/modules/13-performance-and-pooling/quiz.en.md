---
title: "Quiz: 13 · Performance and pooling"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 13 · Performance and pooling

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is inserting one row at a time slow?

- A) `INSERT` locks the table
- B) every row is a separate trip to the database
- C) the ORM creates objects
- D) there is no index

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `pool_size=2, max_overflow=1`. How many queries go at once?

<details>
<summary>Answer</summary>


Three. → [Basics](basics.en.md)


</details>

## 3. 🟢 A sum over a table is needed. What is the fastest?

<details>
<summary>Answer</summary>


`select(func.sum(...))`: rows do not leave the database. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `yield_per` save?

<details>
<summary>Answer</summary>


Memory and not time. → [Basics](basics.en.md)


</details>

## 5. 🟢 How many `Engine`s does a process need?

<details>
<summary>Answer</summary>


Usually one per database. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does a value in the text of a query slow things down?

<details>
<summary>Answer</summary>


Every text is new: the compilation cache does not help. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The database restarted, the first query failed. What do you turn on?

<details>
<summary>Answer</summary>


`pool_pre_ping=True`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Does the length of a list in `IN` change the cache key?

<details>
<summary>Answer</summary>


No: the list is expanded later. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 100 requests per second, a connection is taken for 50 ms. How many connections are taken on average?

<details>
<summary>Answer</summary>


Five: 100 × 0.05. → [Expert](expert.en.md)


</details>

## 10. 🔴 After a `fork` two processes get each other's answers. The reason?

<details>
<summary>Answer</summary>


They share one connection; each must have its own pool. → [Expert](expert.en.md)


</details>
