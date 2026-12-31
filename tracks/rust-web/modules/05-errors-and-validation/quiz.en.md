---
title: "Quiz: 05 · Errors and input validation"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# Quiz: 05 · Errors and input validation

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which trait must a handler's error type implement?

- A) `Error`
- B) `Display`
- C) `IntoResponse`
- D) `Serialize`

<details>
<summary>Answer</summary>


**C.** `Error` and `Display` are useful, but axum needs an answer. → [Basics](basics.en.md)


</details>

## 2. 🟢 The database is down. What to send to the client?

<details>
<summary>Answer</summary>


Code 500 (or 503) and a general text; the details go to the log. → [Basics](basics.en.md)


</details>

## 3. 🟢 What makes `load(id)?` possible with different error types?

<details>
<summary>Answer</summary>


The `From` implementation created by `#[from]`. → [Basics](basics.en.md)


</details>

## 4. 🟢 Which code does axum answer to JSON without a required field?

<details>
<summary>Answer</summary>


422. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why was an order with quantity 0 accepted?

<details>
<summary>Answer</summary>


The type `u32` allows zero, and there were no rules. → [Basics](basics.en.md)


</details>

## 6. 🟡 How is a `Valid<T>` extractor better than calling `validate()` in the handler?

<details>
<summary>Answer</summary>


The check cannot be forgotten, the error format is one. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is `#[garde(skip)]` for?

<details>
<summary>Answer</summary>


To say explicitly that the field has no rules. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Where to check that a name is not taken?

<details>
<summary>Answer</summary>


In the database, with a unique constraint. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Which Problem Details field should a client branch on?

<details>
<summary>Answer</summary>


`type`. → [Expert](expert.en.md)


</details>

## 10. 🔴 What does `CatchPanicLayer` do with `panic = "abort"`?

<details>
<summary>Answer</summary>


Nothing: the process ends. → [Expert](expert.en.md)


</details>
