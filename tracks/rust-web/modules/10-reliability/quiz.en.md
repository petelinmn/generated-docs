---
title: "Quiz: 10 · Reliability"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Reliability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a concurrency limiter do without `load_shed`?

- A) refuses the extra ones
- B) makes the extra ones wait
- C) turns the route off
- D) restarts the service

<details>
<summary>Answer</summary>


**B.** Waiting becomes a refusal only with `load_shed`. → [Basics](basics.en.md)


</details>

## 2. 🟢 The database is unavailable. What does `/live` answer?

<details>
<summary>Answer</summary>


200: the process is fine, a restart does not help. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is `/health` not under the shared limit?

<details>
<summary>Answer</summary>


Otherwise an overloaded service is considered dead and restarted. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does a shutdown start with?

<details>
<summary>Answer</summary>


Withdrawing readiness. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is `Retry-After` for?

<details>
<summary>Answer</summary>


It tells the client when to retry. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does a full token bucket allow?

<details>
<summary>Answer</summary>


A short burst of requests. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Two requests with one idempotency key came at once. How many payments?

<details>
<summary>Answer</summary>


One: the second waits for the result of the first. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is an IP a bad key for a limit?

<details>
<summary>Answer</summary>


Many people stand behind one address, and the proxy header can be forged. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is surprising about `ConcurrencyLimitLayer` in `Router::layer`?

<details>
<summary>Answer</summary>


Every route has its own limit. → [Expert](expert.en.md)


</details>

## 10. 🔴 300 requests per second of 100 ms each. How many at once?

<details>
<summary>Answer</summary>


30. → [Expert](expert.en.md)


</details>
