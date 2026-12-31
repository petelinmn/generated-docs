---
title: "Quiz: 04 · select! and cancellation"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Quiz: 04 · select! and cancellation

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What becomes of a future `select!` did not choose?

- A) it finishes in the background
- B) it is dropped
- C) it queues up
- D) it returns an error

<details>
<summary>Answer</summary>


**B.** Only a task started with `spawn` stays in the background. → [Basics](basics.en.md)


</details>

## 2. 🟢 Are the resources of a cancelled future freed?

<details>
<summary>Answer</summary>


Yes, `Drop` is called for the local variables. → [Basics](basics.en.md)


</details>

## 3. 🟢 Where can cancellation happen?

<details>
<summary>Answer</summary>


Only at an `await`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is needed if all results matter?

<details>
<summary>Answer</summary>


`join!`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why write `&mut stop` in a loop?

<details>
<summary>Answer</summary>


So that the future is not moved into the very first `select!`. → [Basics](basics.en.md)


</details>

## 6. 🟡 A function calls `recv` twice and sits in a `select!` branch. What can happen?

<details>
<summary>Answer</summary>


The first message is lost if cancelled between the calls. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 From which branch does polling start?

<details>
<summary>Answer</summary>


From a random one, and with `biased` from the first. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When does `else` run?

<details>
<summary>Answer</summary>


When all branches are disabled. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What replaces `send` in a `select!` branch?

<details>
<summary>Answer</summary>


`reserve`, then sending through the permit. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why can a connection not be closed asynchronously in `Drop`?

<details>
<summary>Answer</summary>


`Drop` is synchronous and has no `await`. → [Expert](expert.en.md)


</details>
