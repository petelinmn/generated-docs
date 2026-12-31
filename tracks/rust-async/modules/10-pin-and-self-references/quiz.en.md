---
title: "Quiz: 10 · Pin and self-references"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 10-pin-and-self-references
part: 3
tags: [rust, pin, unpin, futures, self-referential]
versions: "Rust 1.101, Tokio 1.55, pin-project-lite 0.2"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Pin and self-references

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is dangerous about moving a polled future?

- A) the `Waker` is lost
- B) an internal reference points at the old address
- C) execution starts over
- D) nothing

<details>
<summary>Answer</summary>


**B.** Fields of the machine may refer to each other. → [Basics](basics.en.md)


</details>

## 2. 🟢 May an unpolled future be returned from a function?

<details>
<summary>Answer</summary>


Yes, it has no self-references yet. → [Basics](basics.en.md)


</details>

## 3. 🟢 Is `Pin` needed for an ordinary `f().await`?

<details>
<summary>Answer</summary>


No, the compiler pins by itself. → [Basics](basics.en.md)


</details>

## 4. 🟢 Is `Vec<i32>` `Unpin`?

<details>
<summary>Answer</summary>


Yes, like almost all types. → [Basics](basics.en.md)


</details>

## 5. 🟢 How to store futures of different types in one vector?

<details>
<summary>Answer</summary>


`Vec<Pin<Box<dyn Future<Output = T>>>>`. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `#[pin]` give in `pin_project!`?

<details>
<summary>Answer</summary>


The projection of the field is a `Pin<&mut F>`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is the poll counter of a timer two?

<details>
<summary>Answer</summary>


The first poll sets the timer, the second happens after the wake-up. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When is `Pin<Box<…>>` enough instead of a projection?

<details>
<summary>Answer</summary>


When one memory allocation does not matter. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What does `pin_project!` forbid writing the ordinary way?

<details>
<summary>Answer</summary>


`impl Drop`. → [Expert](expert.en.md)


</details>

## 10. 🔴 What happens on polling a finished `async` block?

<details>
<summary>Answer</summary>


A panic. → [Expert](expert.en.md)


</details>
