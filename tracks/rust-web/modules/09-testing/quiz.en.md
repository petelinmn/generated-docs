---
title: "Quiz: 09 · Testing a service"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Testing a service

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `oneshot` do?

- A) opens a port for one request
- B) passes a request to the service without a network
- C) calls a handler bypassing the routes
- D) creates a channel

<details>
<summary>Answer</summary>


**B.** The request passes all layers and the router. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is the application built by a separate function?

<details>
<summary>Answer</summary>


So that both `main` and tests call it. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does `app.clone()` see the same orders?

<details>
<summary>Answer</summary>


The `Arc` is copied, the data is shared. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to check the behaviour when the bank fails?

<details>
<summary>Answer</summary>


Pass a fake returning an error. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does a direct call of a handler not see?

<details>
<summary>Answer</summary>


Errors in the path, method, extractors and layers. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why port 0?

<details>
<summary>Answer</summary>


The system chooses a free one. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is JSON not compared with a serialized struct?

<details>
<summary>Answer</summary>


Renaming a field changes both sides. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Is a `sleep` needed before the first request to the server?

<details>
<summary>Answer</summary>


No: the listener is open before the task starts, the connection waits in the queue. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 When does axum report overlapping routes?

<details>
<summary>Answer</summary>


On construction, with a panic. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why does `collect()` on SSE hang a test?

<details>
<summary>Answer</summary>


The stream does not end. → [Expert](expert.en.md)


</details>
