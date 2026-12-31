---
title: "Quiz: 11 · Reliability"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 11-reliability
part: 3
tags: [rust, sqlx, resilience, timeout, retry, idempotency, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Reliability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What stops a long query on the server?

- A) `tokio::time::timeout`
- B) `statement_timeout`
- C) `acquire_timeout`
- D) `drop(pool)`

<details>
<summary>Answer</summary>


**B.** The rest only ends the waiting in the program. → [Basics](basics.en.md)


</details>

## 2. 🟢 Who creates an idempotency key and when?

<details>
<summary>Answer</summary>


The sender, before the first attempt. → [Basics](basics.en.md)


</details>

## 3. 🟢 Should a `UNIQUE` violation be retried?

<details>
<summary>Answer</summary>


No, the result does not change. → [Basics](basics.en.md)


</details>

## 4. 🟢 Is `stock = stock - 1` idempotent?

<details>
<summary>Answer</summary>


No: every repeat reduces the stock. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `INSERT … ON CONFLICT DO NOTHING RETURNING id` return on a repeat?

<details>
<summary>Answer</summary>


Zero rows. → [Basics](basics.en.md)


</details>

## 6. 🟡 What is repeated on `40001`?

<details>
<summary>Answer</summary>


The whole transaction starting from the read. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A worker died in the middle of a job in the queue experiment. What happens to the job?

<details>
<summary>Answer</summary>


The deletion is rolled back, and another one takes it. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why may a letter leave twice?

<details>
<summary>Answer</summary>


The process died after sending but before the commit. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The connection was lost at `COMMIT`. Is the order created?

<details>
<summary>Answer</summary>


Unknown: it is checked by the key or `pg_xact_status`. → [Expert](expert.en.md)


</details>

## 10. 🔴 How does `connect_lazy` help?

<details>
<summary>Answer</summary>


The service starts without the database and reports that it is not ready. → [Expert](expert.en.md)


</details>
