---
title: "Quiz: 10 · The data access layer"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 10-design
part: 3
tags: [go, repository-pattern, transactions, outbox, clean-architecture]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · The data access layer

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is it better to declare the interface `Store` in Go?

- A) next to the PostgreSQL implementation
- B) in the package that uses it
- C) in a common package `interfaces`
- D) in `main`

<details>
<summary>Answer</summary>


**B.** The consumer lists only what is needed. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `orderspg` return if there is no such tea?

<details>
<summary>Answer</summary>


`orders.ErrNoTea` and not `pgx.ErrNoRows`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does the function in `InTx` receive `Store` as a parameter?

<details>
<summary>Answer</summary>


This `Store` is tied to the transaction; another one would go past it. → [Basics](basics.en.md)


</details>

## 4. 🟢 How do you check a discount without a database?

<details>
<summary>Answer</summary>


With an in-memory fake of `Store`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Who must call `Commit`?

<details>
<summary>Answer</summary>


The border of an operation, `InTx`, and not a store method. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why not send a message to the warehouse right after `COMMIT`?

<details>
<summary>Answer</summary>


The program may crash between the steps, and it is lost. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A message from the outbox came twice. Is it an error?

<details>
<summary>Answer</summary>


No, the delivery is "at least once"; the receiver drops the repeat by the number. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How do you assemble a page from three tables?

<details>
<summary>Answer</summary>


With one query and a structure for reading. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is dangerous about calling a bank inside a transaction?

<details>
<summary>Answer</summary>


It holds locks and a connection, and a payment cannot be undone by a rollback. → [Expert](expert.en.md)


</details>

## 10. 🔴 `InTx` repeats the function on `40001`. What must not be in it?

<details>
<summary>Answer</summary>


External actions: they would be done twice. → [Expert](expert.en.md)


</details>
