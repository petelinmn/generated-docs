---
title: "Quiz: 01 · Futures and the executor"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 01-futures-and-executor
part: 1
tags: [rust, async-await, future, waker, executor]
versions: "Rust 1.101"
status: draft
updated: 2026-12-31
---

# Quiz: 01 · Futures and the executor

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does the body of an `async fn` run?

- A) at the call
- B) when the future is polled
- C) in a background thread
- D) at compile time

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `poll` return?

<details>
<summary>Answer</summary>


`Poll::Ready(value)` or `Poll::Pending`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Who calls `wake`?

<details>
<summary>Answer</summary>


The event source that got the `Waker`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does the executor do when there is nothing to poll?

<details>
<summary>Answer</summary>


Sleeps until woken. → [Basics](basics.en.md)


</details>

## 5. 🟢 Where does a task continue after `Pending`?

<details>
<summary>Answer</summary>


At the `await` where it stopped. → [Basics](basics.en.md)


</details>

## 6. 🟡 What makes a future large?

<details>
<summary>Answer</summary>


Data living across `await`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where can switching between futures happen?

<details>
<summary>Answer</summary>


Where `Pending` is returned. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Are spurious wake-ups allowed?

<details>
<summary>Answer</summary>


Yes, `poll` re-checks readiness. → [Expert](expert.en.md)


</details>

## 9. 🔴 What does a recursive `async fn` need?

<details>
<summary>Answer</summary>


`Box::pin`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does polling after `Ready` violate memory safety?

<details>
<summary>Answer</summary>


No, but the contract does not specify the result. → [Expert](expert.en.md)


</details>
