---
title: "Quiz: 11 · Diagnostics and performance"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Diagnostics and performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 All requests slowed down at once, the processor is almost idle. What is more likely?

- A) a memory leak
- B) a blocking call in asynchronous code
- C) too little RAM
- D) a forgotten `await`

<details>
<summary>Answer</summary>


**B.** The thread stands in a system call, and the other tasks are not polled. → [Basics](basics.en.md)


</details>

## 2. 🟢 What links the records of one order?

<details>
<summary>Answer</summary>


A span with an `id` field. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why `skip(card)`?

<details>
<summary>Answer</summary>


So that the card number does not get into the log. → [Basics](basics.en.md)


</details>

## 4. 🟢 How does the watchdog task notice a block?

<details>
<summary>Answer</summary>


Its timer fires late. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is a block rarely visible on eight threads?

<details>
<summary>Answer</summary>


The other threads go on working until all are occupied. → [Basics](basics.en.md)


</details>

## 6. 🟡 Two tasks take locks A and B in different orders. What is the threat?

<details>
<summary>Answer</summary>


A deadlock. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which indicator gives away a leak of tasks?

<details>
<summary>Answer</summary>


`num_alive_tasks`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `tokio-console` need besides the crate?

<details>
<summary>Answer</summary>


A build with `--cfg tokio_unstable`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Does the Tokio budget help with a long computation?

<details>
<summary>Answer</summary>


No: it counts Tokio operations, not computations. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does a processor profiler show waiting for the network?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
