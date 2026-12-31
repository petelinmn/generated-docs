---
title: "Quiz: 03 · Transactions"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 03 · Transactions

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens on leaving a function through `?` before `commit`?

- A) the changes are kept
- B) a rollback
- C) a panic
- D) the transaction stays open forever

<details>
<summary>Answer</summary>


**B.** `tx` is dropped. → [Basics](basics.en.md)


</details>

## 2. 🟢 How to run a query inside a transaction?

<details>
<summary>Answer</summary>


Pass `&mut *tx`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Does a query through `&pool` see an uncommitted insert?

<details>
<summary>Answer</summary>


No. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why the `stock >= $2` condition in `UPDATE`?

<details>
<summary>Answer</summary>


To check and write off in one action. → [Basics](basics.en.md)


</details>

## 5. 🟢 Does sqlx report a forgotten `commit`?

<details>
<summary>Answer</summary>


No, the changes just vanish. → [Basics](basics.en.md)


</details>

## 6. 🟡 How does "read and write" by two buyers end under `READ COMMITTED`?

<details>
<summary>Answer</summary>


With a lost update. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `NOWAIT` do?

<details>
<summary>Answer</summary>


Returns an error instead of waiting for a lock. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 From what point is a transaction retried?

<details>
<summary>Answer</summary>


From the start, including the read. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What does `begin` on a transaction create?

<details>
<summary>Answer</summary>


A savepoint. → [Expert](expert.en.md)


</details>

## 10. 🔴 Are `bigserial` values rolled back?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
