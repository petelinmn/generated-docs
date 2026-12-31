---
title: "Quiz: 06 · Asynchrony"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 06 · Asynchrony

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does a `def` handler run?

<details>
<summary>Answer</summary>


In the thread pool. → [Basics](basics.en.md)


</details>

## 2. 🟢 Five requests to an `async def` with `time.sleep(0.2)` take about:

- A) 0.2 s
- B) 1 s
- C) 0.04 s
- D) 5 s

<details>
<summary>Answer</summary>


**B.** The loop serves them in turn. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which status fits when an external service did not answer in time?

<details>
<summary>Answer</summary>


504. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to wait for the price and the stock at once?

<details>
<summary>Answer</summary>


`TaskGroup` or `gather`. → [Basics](basics.en.md)


</details>

## 5. 🟡 80 requests of 0.2 s to a `def` handler:

<details>
<summary>Answer</summary>


About 0.4 s: the pool has 40 threads. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 How to call a blocking function from `async def`?

<details>
<summary>Answer</summary>


`await run_in_threadpool(func, ...)`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Does a background task survive a server restart?

<details>
<summary>Answer</summary>


No. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Does `asyncio.timeout` interrupt a blocking call in a thread?

<details>
<summary>Answer</summary>


The thread finishes its work: it cannot be cancelled. → [Expert](expert.en.md)


</details>

## 9. 🔴 A counter in a variable with 4 workers:

<details>
<summary>Answer</summary>


Each process has its own. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why keep a reference to a `create_task` task?

<details>
<summary>Answer</summary>


Otherwise the garbage collector may remove it. → [Expert](expert.en.md)


</details>
