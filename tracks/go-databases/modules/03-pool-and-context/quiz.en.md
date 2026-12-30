---
title: "Quiz: 03 · Pool and context"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 03-pool-and-context
part: 1
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Quiz: 03 · Pool and context

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many connections does a pool with `MaxConns = 3` open under nine queries?

<details>
<summary>Answer</summary>


No more than three. → [Basics](basics.en.md)


</details>

## 2. 🟢 The pool is busy, the context has a deadline. What happens?

- A) an extra connection opens
- B) waiting, then a deadline error
- C) a panic
- D) the query runs without a connection

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What to call after `Acquire`?

<details>
<summary>Answer</summary>


`defer conn.Release()`. → [Basics](basics.en.md)


</details>

## 4. 🟢 `pgx.Conn` from several goroutines:

<details>
<summary>Answer</summary>


Not allowed; a pool is needed. → [Basics](basics.en.md)


</details>

## 5. 🟡 The default `MaxConns` in pgxpool:

- A) 1
- B) max(4, number of CPUs)
- C) 100
- D) unlimited

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 The SQLSTATE code on `statement_timeout`:

<details>
<summary>Answer</summary>


`57014`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to change a setting safely for one operation?

<details>
<summary>Answer</summary>


`SET LOCAL` in a transaction. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Where to register your own types?

<details>
<summary>Answer</summary>


In `AfterConnect`. → [Expert](expert.en.md)


</details>

## 9. 🔴 A query inside a loop over `pool.Query` with a small pool:

<details>
<summary>Answer</summary>


May lead to a deadlock. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does `pgxpool.New` connect at once?

<details>
<summary>Answer</summary>


Not necessarily; check with `Ping`. → [Expert](expert.en.md)


</details>
