---
title: "Quiz: 07 · The database"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 07-database
part: 2
tags: [fastapi, sqlalchemy, database-session, transactions, connection-pool]
versions: "FastAPI 0.170, SQLAlchemy 2.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · The database

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many engines and sessions does an application need?

- A) an engine and a session per request
- B) one engine, a session per request
- C) one session for everyone
- D) an engine per table

<details>
<summary>Answer</summary>


**B.** The engine keeps the connection pool, a session the state of one request. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why did `cost` not get into the response?

<details>
<summary>Answer</summary>


It is not in the schema `TeaOut`. → [Basics](basics.en.md)


</details>

## 3. 🟢 What happens to uncommitted changes?

<details>
<summary>Answer</summary>


They are rolled back when the session is closed. → [Basics](basics.en.md)


</details>

## 4. 🟢 Which code to return for a repeated unique name?

<details>
<summary>Answer</summary>


`409 Conflict`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why are handlers with a synchronous session declared with `def`?

<details>
<summary>Answer</summary>


FastAPI runs them in a thread pool without blocking the event loop. → [Basics](basics.en.md)


</details>

## 6. 🟡 `commit` stands after `yield` and failed. What did the client get?

<details>
<summary>Answer</summary>


By default a successful response: it is already sent. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The handler made one query, but there are 11 in the log. Where from?

<details>
<summary>Answer</summary>


The response schema read a lazy relationship of every object. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Can one `AsyncSession` be passed to three `gather` tasks?

<details>
<summary>Answer</summary>


No, each needs its own session. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Forty threads and the default pool. What happens with an influx?

<details>
<summary>Answer</summary>


There are at most 15 connections; the others wait and may get a `TimeoutError`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why `exclude_unset=True` in a `PATCH`?

<details>
<summary>Answer</summary>


To change only the passed fields. → [Expert](expert.en.md)


</details>
