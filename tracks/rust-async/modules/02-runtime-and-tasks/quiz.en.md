---
title: "Quiz: 02 · Runtime and tasks"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Quiz: 02 · Runtime and tasks

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How long do two `await`s of 100 ms in a row take?

<details>
<summary>Answer</summary>


About 200 ms. → [Basics](basics.en.md)


</details>

## 2. 🟢 Where does `join!` run the futures?

<details>
<summary>Answer</summary>


In the current task. → [Basics](basics.en.md)


</details>

## 3. 🟢 In what order does `join_next` return results?

- A) of starting
- B) of readiness
- C) reversed
- D) always random

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does awaiting a panicked task return?

<details>
<summary>Answer</summary>


`Err(JoinError)`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Where to send a blocking call?

<details>
<summary>Answer</summary>


To `spawn_blocking`. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does `Rc` get in the way of `spawn`?

<details>
<summary>Answer</summary>


The future is no longer `Send`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Does `drop(JoinHandle)` cancel the task?

<details>
<summary>Answer</summary>


No. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Where does `abort` take effect?

<details>
<summary>Answer</summary>


At an `await` point. → [Expert](expert.en.md)


</details>

## 9. 🔴 Can a running `spawn_blocking` be aborted?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is the cooperation budget?

<details>
<summary>Answer</summary>


A mechanism making a task yield periodically. → [Expert](expert.en.md)


</details>
