---
title: "Quiz: 04 · Transactions"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 04-transactions
part: 1
tags: [golang, transactions, isolation, serializable, retry]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 04 · Transactions

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What do a transaction's queries go through?

<details>
<summary>Answer</summary>


Through `tx`. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `BeginFunc` do if the function returned an error?

- A) `Commit`
- B) `Rollback`
- C) a retry
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Does another connection see an uncommitted `INSERT`?

<details>
<summary>Answer</summary>


No. → [Basics](basics.en.md)


</details>

## 4. 🟢 What follows a query error inside a transaction?

<details>
<summary>Answer</summary>


All commands are rejected until a rollback. → [Basics](basics.en.md)


</details>

## 5. 🟡 `read committed`, two read-then-write in the program:

<details>
<summary>Answer</summary>


A lost update is possible. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 Which codes are retried?

<details>
<summary>Answer</summary>


40001 and 40P01. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `FOR UPDATE` do?

<details>
<summary>Answer</summary>


Locks the selected rows. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `Begin` inside a pgx transaction:

<details>
<summary>Answer</summary>


A savepoint. → [Expert](expert.en.md)


</details>

## 9. 🔴 The connection broke at `Commit`. Were the changes applied?

<details>
<summary>Answer</summary>


Unknown. → [Expert](expert.en.md)


</details>

## 10. 🔴 How to reduce deadlocks?

<details>
<summary>Answer</summary>


One order of updating rows. → [Expert](expert.en.md)


</details>
