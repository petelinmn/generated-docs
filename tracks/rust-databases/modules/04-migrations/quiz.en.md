---
title: "Quiz: 04 · Migrations"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 04 · Migrations

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a second call of `migrate!().run(&pool)` do?

- A) runs everything again
- B) returns an error
- C) changes nothing
- D) drops the tables

<details>
<summary>Answer</summary>


**C.** The versions are already in the log. → [Basics](basics.en.md)


</details>

## 2. 🟢 Must the `migrations` folder be copied to the server with `migrate!()`?

<details>
<summary>Answer</summary>


No, the SQL is embedded in the program. → [Basics](basics.en.md)


</details>

## 3. 🟢 There is a typo in an applied migration. What to do?

<details>
<summary>Answer</summary>


Add a new migration with the fix. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why a `DEFAULT` when adding a `NOT NULL` column?

<details>
<summary>Answer</summary>


For the rows that already exist. → [Basics](basics.en.md)


</details>

## 5. 🟢 In what order do the files run?

<details>
<summary>Answer</summary>


In ascending order of version. → [Basics](basics.en.md)


</details>

## 6. 🟡 What remains of a migration that failed on its second statement?

<details>
<summary>Answer</summary>


In PostgreSQL, nothing. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `undo(&pool, 1)` mean?

<details>
<summary>Answer</summary>


Revert everything newer than version 1. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why can a column not simply be renamed?

<details>
<summary>Answer</summary>


Old code is still running and uses the previous name. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What does `lock_timeout` give?

<details>
<summary>Answer</summary>


The migration fails instead of stopping all queries on the table. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is the `-- no-transaction` line for?

<details>
<summary>Answer</summary>


For statements forbidden in a transaction, such as `CREATE INDEX CONCURRENTLY`. → [Expert](expert.en.md)


</details>
