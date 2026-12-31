---
title: "Quiz: 13 · Production"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 13-production
part: 3
tags: [fastapi, uvicorn, deployment, graceful-shutdown, structured-logging, opentelemetry, health-check, docker]
versions: "FastAPI 0.170, Uvicorn 0.58; Python 3.12+; Linux"
status: draft
updated: 2026-12-31
---

# Quiz: 13 · Production

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What do two processes started with `--workers 2` share?

- A) global variables
- B) an `lru_cache` cache
- C) the port on which requests arrive
- D) the connection pool

<details>
<summary>Answer</summary>


**C.** Everything in memory is each process's own. → [Basics](basics.en.md)


</details>

## 2. 🟢 The database is unavailable. Which check must fail?

<details>
<summary>Answer</summary>


Readiness. A restart does not bring the database back. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does the server do with a started request on `SIGTERM`?

<details>
<summary>Answer</summary>


Finishes it, within `--timeout-graceful-shutdown`. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is `CMD` written as a list?

<details>
<summary>Answer</summary>


Otherwise the shell and not Uvicorn gets the signal. → [Basics](basics.en.md)


</details>

## 5. 🟢 When is `--reload` appropriate?

<details>
<summary>Answer</summary>


Only during development. → [Basics](basics.en.md)


</details>

## 6. 🟡 The supplier hung. How not to hang yourself?

<details>
<summary>Answer</summary>


`asyncio.timeout` around the call and a `504` response. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does the server return above `--limit-concurrency`?

<details>
<summary>Answer</summary>


`503` at once, without a queue. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is `x-request-id` in a response useful for?

<details>
<summary>Answer</summary>


All log lines are found by the number from a client's complaint. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 After an update rare `502`s are seen behind a balancer. What should be checked?

<details>
<summary>Answer</summary>


That `--timeout-keep-alive` is longer than the balancer's idle time, and the pause before the stop. → [Expert](expert.en.md)


</details>

## 10. 🔴 4 processes, a 5+10 pool, 10 pods. How many connections are possible?

<details>
<summary>Answer</summary>


600: 4 × 15 × 10. That is too many for PostgreSQL with a limit of 100. → [Expert](expert.en.md)


</details>
