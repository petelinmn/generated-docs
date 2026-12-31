---
title: "Quiz: 07 · Repositories and layers"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Repositories and layers

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is `commit` called?

- A) in every query function
- B) in the scenario
- C) in the error handler
- D) in `Drop`

<details>
<summary>Answer</summary>


**B.** The scenario knows what must happen together. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does a query function take?

<details>
<summary>Answer</summary>


`&mut PgConnection`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why did the stock become 100 in the rollback experiment?

<details>
<summary>Answer</summary>


The query ran through the pool, on another connection, outside the transaction. → [Basics](basics.en.md)


</details>

## 4. 🟢 What happens to a transaction on `return` without `commit`?

<details>
<summary>Answer</summary>


It is rolled back. → [Basics](basics.en.md)


</details>

## 5. 🟢 Is a trait needed for a possible change of the database?

<details>
<summary>Answer</summary>


No: it is extra code now, and the SQL has to be rewritten anyway. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why the same checks for the database and the fake?

<details>
<summary>Answer</summary>


So that the fake does not diverge from the real behaviour. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is `Duplicate` given outside and not the code `23505`?

<details>
<summary>Answer</summary>


Rules must not know of database codes. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to save two objects atomically through traits?

<details>
<summary>Answer</summary>


With one method for the whole operation or a shared transaction. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why does `impl PgExecutor` not suit a function with two queries?

<details>
<summary>Answer</summary>


The first query consumes it. → [Expert](expert.en.md)


</details>

## 10. 🔴 What does `UPDATE … AND status = 'active' RETURNING` check?

<details>
<summary>Answer</summary>


That only one of simultaneous calls makes the transition. → [Expert](expert.en.md)


</details>
