---
title: "Quiz: 03 · Channels and synchronization"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Quiz: 03 · Channels and synchronization

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many receivers does `mpsc` have?

<details>
<summary>Answer</summary>


One. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `send().await` do on a full queue?

- A) panics
- B) waits for room
- C) discards the old
- D) grows the queue

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 When does `recv` return `None`?

<details>
<summary>Answer</summary>


When no senders are left and the queue is empty. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `try_send` return on a full queue?

<details>
<summary>Answer</summary>


`Err(Full)` with the message itself. → [Basics](basics.en.md)


</details>

## 5. 🟢 How does an actor answer a request?

<details>
<summary>Answer</summary>


Through the `oneshot` in the command. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does a lagging `broadcast` subscriber learn?

<details>
<summary>Answer</summary>


How many values were missed. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does a `watch` receiver see after two sends?

<details>
<summary>Answer</summary>


Only the latest value. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `mpsc::channel(0)`?

<details>
<summary>Answer</summary>


A panic. → [Expert](expert.en.md)


</details>

## 9. 🔴 Is `tokio::sync::Mutex` poisoned?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is a cycle of bounded channels dangerous?

<details>
<summary>Answer</summary>


A deadlock. → [Expert](expert.en.md)


</details>
