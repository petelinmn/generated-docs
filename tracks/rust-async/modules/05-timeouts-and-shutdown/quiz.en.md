---
title: "Quiz: 05 · Timeouts and shutdown"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Quiz: 05 · Timeouts and shutdown

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `timeout(d, f).await` returned `Ok(Err(e))`. What does it mean?

- A) the time is up
- B) the operation ended in time but with an error
- C) the operation was cancelled by a token
- D) this cannot happen

<details>
<summary>Answer</summary>


**B.** The outer `Result` is about time, the inner one about the operation. → [Basics](basics.en.md)


</details>

## 2. 🟢 Does `cancel()` interrupt a task?

<details>
<summary>Answer</summary>


No, it has to wait for `cancelled()` itself. → [Basics](basics.en.md)


</details>

## 3. 🟢 A payment was cut by a timeout. Was the money taken?

<details>
<summary>Answer</summary>


Unknown. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is needed before `tracker.wait()`?

<details>
<summary>Answer</summary>


`tracker.close()`. → [Basics](basics.en.md)


</details>

## 5. 🟢 What if `main` ends before the tasks?

<details>
<summary>Answer</summary>


The runtime is dropped together with them. → [Basics](basics.en.md)


</details>

## 6. 🟡 How is `timeout_at` handier for three steps?

<details>
<summary>Answer</summary>


One deadline for all. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A child token is cancelled. What about the parent?

<details>
<summary>Answer</summary>


Nothing. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A task does not react to the token. What to do on shutdown?

<details>
<summary>Answer</summary>


Wait for a limited time and abort. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Which signal besides `Ctrl+C` must be listened for in a container?

<details>
<summary>Answer</summary>


`SIGTERM`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is a connection closed after a timeout on `write_all`?

<details>
<summary>Answer</summary>


It is unknown how many bytes were sent. → [Expert](expert.en.md)


</details>
