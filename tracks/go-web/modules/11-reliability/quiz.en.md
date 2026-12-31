---
title: "Quiz: 11 · Reliability"
lang: en
track: go-web
kind: module
doc: quiz
slug: 11-reliability
part: 3
tags: [go, reliability, rate-limiting, graceful-shutdown, circuit-breaker, timeouts]
versions: "Go 1.27, golang.org/x/time"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Reliability

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The server is overloaded by everyone at once. With which code do you refuse an extra request?

- A) 400
- B) 429
- C) 500
- D) 503

<details>
<summary>Answer</summary>


**D.** 429 is for when a particular client exceeded a limit. → [Basics](basics.en.md)


</details>

## 2. 🟢 A bucket holds 3 tokens. How many requests in a row pass for a new client?

<details>
<summary>Answer</summary>


Three. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does `RemoteAddr` not suit as a key behind a proxy?

<details>
<summary>Answer</summary>


It is the address of the proxy, common for all. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `Shutdown` do with started requests?

<details>
<summary>Answer</summary>


Waits for them until the deadline is over. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why remove readiness before `Shutdown`?

<details>
<summary>Answer</summary>


So that the balancer stops sending new requests. → [Basics](basics.en.md)


</details>

## 6. 🟡 The supplier is down, the stall's requests wait 5 seconds each. What helps?

<details>
<summary>Answer</summary>


A circuit breaker and a short deadline. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The limit is 100 per minute, there are 4 copies of the server, the count is in memory. How much does a client get?

<details>
<summary>Answer</summary>


Up to 400. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Does `WriteTimeout` cancel the request context?

<details>
<summary>Answer</summary>


No; a context deadline is set separately. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 A handler started a goroutine, and it panicked. Does `recover` in middleware save it?

<details>
<summary>Answer</summary>


No: it catches a panic only of its own goroutine. → [Expert](expert.en.md)


</details>

## 10. 🔴 `Shutdown` returned `context deadline exceeded`. What next?

<details>
<summary>Answer</summary>


Some requests are still running; call `Close` and exit. → [Expert](expert.en.md)


</details>
