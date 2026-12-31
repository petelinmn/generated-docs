---
title: "Quiz: 08 · HTTP client"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · HTTP client

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The server returned 500. What does `send().await` return?

- A) `Err`
- B) `Ok` with the response
- C) a panic
- D) it repeats the request

<details>
<summary>Answer</summary>


**B.** A response was received; the status is checked separately. → [Basics](basics.en.md)


</details>

## 2. 🟢 How long does `reqwest::Client::new()` wait?

<details>
<summary>Answer</summary>


Endlessly: there is no default limit. → [Basics](basics.en.md)


</details>

## 3. 🟢 Where to keep the client in an axum service?

<details>
<summary>Answer</summary>


In the application state, one for all. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why are parameters passed through `query` and not in a string?

<details>
<summary>Answer</summary>


They are encoded, and special characters do not change the request. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why hide `reqwest` behind the type `Supplier`?

<details>
<summary>Answer</summary>


Addresses, limits and the format of the foreign API are in one place; it is easy to replace in a test. → [Basics](basics.en.md)


</details>

## 6. 🟡 Is a 400 response worth retrying?

<details>
<summary>Answer</summary>


No, the request is wrong and stays wrong. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A payment ended with a timeout. May it be sent again?

<details>
<summary>Answer</summary>


Only with the same idempotency key, which the server understands. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does an open circuit breaker return?

<details>
<summary>Answer</summary>


A refusal at once, without contacting the server. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is dangerous about `json()` for a foreign server?

<details>
<summary>Answer</summary>


It reads a body of any size into memory. → [Expert](expert.en.md)


</details>

## 10. 🔴 The server closes idle connections after 60 s. What to configure?

<details>
<summary>Answer</summary>


A `pool_idle_timeout` of less than 60 s. → [Expert](expert.en.md)


</details>
