---
title: "Quiz: 09 · Testing asynchronous code"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 09-testing-async
part: 2
tags: [rust, tokio, testing, test-clock, mocking]
versions: "Rust 1.101, Tokio 1.55, tokio-test 0.4"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Testing asynchronous code

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How much real time does a test with an hour of `sleep` take under `start_paused = true`?

- A) an hour
- B) about a second per hour
- C) almost none
- D) the test hangs

<details>
<summary>Answer</summary>


**C.** The clock jumps to the timer when all tasks can only wait. → [Basics](basics.en.md)


</details>

## 2. 🟢 A task inside a test panicked. Does the test fail by itself?

<details>
<summary>Answer</summary>


No, the `JoinHandle` has to be awaited. → [Basics](basics.en.md)


</details>

## 3. 🟢 What replaces a `sleep` before checking a task's result?

<details>
<summary>Answer</summary>


Waiting for a message in a channel or for the task to end. → [Basics](basics.en.md)


</details>

## 4. 🟢 Which `Instant` obeys the paused clock?

<details>
<summary>Answer</summary>


`tokio::time::Instant`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Does `features = full` include time control?

<details>
<summary>Answer</summary>


No, `test-util` is needed. → [Basics](basics.en.md)


</details>

## 6. 🟡 How not to touch the real bank?

<details>
<summary>Answer</summary>


Accept a trait and substitute a fake implementation. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `tokio_test::io::Builder` check?

<details>
<summary>Answer</summary>


The sequence of reads and writes. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is `serve` generic over `AsyncRead + AsyncWrite`?

<details>
<summary>Answer</summary>


To substitute an in-memory stream for a socket. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is dangerous about paused time with real sockets?

<details>
<summary>Answer</summary>


The timeout fires before the answer. → [Expert](expert.en.md)


</details>

## 10. 🔴 What does `is_woken()` show?

<details>
<summary>Answer</summary>


Whether the task was woken after `Pending`. → [Expert](expert.en.md)


</details>
