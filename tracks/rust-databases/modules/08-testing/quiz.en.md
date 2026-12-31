---
title: "Quiz: 08 · Testing code with a database"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Testing code with a database

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a test with `#[sqlx::test]` get?

- A) a fake of the database
- B) a pool to a new database with migrations
- C) a connection to the production database
- D) SQLite in memory

<details>
<summary>Answer</summary>


**B.** Every test gets its own database. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why may two tests change one product in parallel?

<details>
<summary>Answer</summary>


The databases differ. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is a fixture?

<details>
<summary>Answer</summary>


A ready data set for a test. → [Basics](basics.en.md)


</details>

## 4. 🟢 Does a fake find a typo in SQL?

<details>
<summary>Answer</summary>


No, it does not execute SQL. → [Basics](basics.en.md)


</details>

## 5. 🟢 What remains after a failed test?

<details>
<summary>Answer</summary>


Its database: the data can be looked at. → [Basics](basics.en.md)


</details>

## 6. 🟡 When is a rollback test impossible?

<details>
<summary>Answer</summary>


The code commits itself or takes another connection. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why did an ordinary test not notice overselling?

<details>
<summary>Answer</summary>


It has no simultaneous customers. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How is a builder better than a shared fixture?

<details>
<summary>Answer</summary>


Only what matters to the test is visible in it. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 After a fixture with explicit `id`s an insert fails on uniqueness. Why?

<details>
<summary>Answer</summary>


The sequence did not move. → [Expert](expert.en.md)


</details>

## 10. 🔴 Can ten rows check that an index is used?

<details>
<summary>Answer</summary>


No: the planner chooses a full scan. → [Expert](expert.en.md)


</details>
