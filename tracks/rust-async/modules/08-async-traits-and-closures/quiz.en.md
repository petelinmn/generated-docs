---
title: "Quiz: 08 · Async in traits and closures"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Async in traits and closures

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Is a crate needed to declare an `async fn` in a trait?

- A) always `async-trait`
- B) no, if `dyn` is not needed
- C) nightly is needed
- D) `futures` is needed

<details>
<summary>Answer</summary>


**B.** The language supports it directly. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why did `Vec<Box<dyn Supplier>>` not build?

<details>
<summary>Answer</summary>


The size of the future differs between implementations. → [Basics](basics.en.md)


</details>

## 3. 🟢 Where to put `#[async_trait]`?

<details>
<summary>Answer</summary>


On the trait and on every implementation. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is the price of `async-trait`?

<details>
<summary>Answer</summary>


A memory allocation per call. → [Basics](basics.en.md)


</details>

## 5. 🟢 When is an enum better than a trait?

<details>
<summary>Answer</summary>


When there are few variants and all are yours. → [Basics](basics.en.md)


</details>

## 6. 🟡 How to promise `Send` without `async-trait`?

<details>
<summary>Answer</summary>


`-> impl Future<Output = T> + Send`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Can such a method be implemented as an `async fn`?

<details>
<summary>Answer</summary>


Yes, the compiler checks `Send`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What can `async |x|` do that `|x| async move` cannot?

<details>
<summary>Answer</summary>


Borrow captured variables. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why did a 4 KiB array enlarge the future?

<details>
<summary>Answer</summary>


It lives across an `await` and is stored in it. → [Expert](expert.en.md)


</details>

## 10. 🔴 How to make a recursive `async fn`?

<details>
<summary>Answer</summary>


Wrap the recursive call in `Box::pin`. → [Expert](expert.en.md)


</details>
