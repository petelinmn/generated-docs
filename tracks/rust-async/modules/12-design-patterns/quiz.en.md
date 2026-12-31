---
title: "Quiz: 12 · Designing asynchronous programs"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Designing asynchronous programs

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does code using an actor see?

- A) a channel and messages
- B) a mutex
- C) a handle with asynchronous methods
- D) a `JoinHandle`

<details>
<summary>Answer</summary>


**C.** The channel is hidden inside. → [Basics](basics.en.md)


</details>

## 2. 🟢 When does an actor stop?

<details>
<summary>Answer</summary>


When the last handle is dropped and the channel closes. → [Basics](basics.en.md)


</details>

## 3. 🟢 How does `try_acquire` differ from `acquire`?

<details>
<summary>Answer</summary>


It does not wait but refuses at once. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is `total` not `async`?

<details>
<summary>Answer</summary>


It waits for nothing. → [Basics](basics.en.md)


</details>

## 5. 🟢 How to call an asynchronous function from a synchronous program?

<details>
<summary>Answer</summary>


Create a runtime and call `block_on`. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does a supervisor need a growing pause?

<details>
<summary>Answer</summary>


So that a permanent failure does not cause continuous restarts. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How many times do a hundred simultaneous customers ask the supplier with `OnceCell`?

<details>
<summary>Answer</summary>


Once. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Who sets the pace of a pipeline?

<details>
<summary>Answer</summary>


The slowest stage, through full channels. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is the threat of two actors waiting for each other's answers?

<details>
<summary>Answer</summary>


A deadlock. → [Expert](expert.en.md)


</details>

## 10. 🔴 Three levels make three attempts each. How many requests reach the lowest?

<details>
<summary>Answer</summary>


Up to 27. → [Expert](expert.en.md)


</details>
