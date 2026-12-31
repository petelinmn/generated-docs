---
title: "Quiz: 04 · State and configuration"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# Quiz: 04 · State and configuration

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens if `with_state` is forgotten?

- A) a 500 on a request
- B) a panic at startup
- C) a compile error
- D) a default state

<details>
<summary>Answer</summary>


**C.** A `Router<AppState>` cannot be served. A 500 is typical of a forgotten `Extension`. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is the counter in an `Arc`?

<details>
<summary>Answer</summary>


Otherwise every request would change its own copy. → [Basics](basics.en.md)


</details>

## 3. 🟢 When to parse settings?

<details>
<summary>Answer</summary>


Once, at startup. → [Basics](basics.en.md)


</details>

## 4. 🟢 Is an `Arc` around `reqwest::Client` needed?

<details>
<summary>Answer</summary>


No, it is already cheap to clone. → [Basics](basics.en.md)


</details>

## 5. 🟢 What should a message about a wrong setting contain?

<details>
<summary>Answer</summary>


The variable name, the value and the reason; for secrets, without the value. → [Basics](basics.en.md)


</details>

## 6. 🟡 What is `FromRef` for?

<details>
<summary>Answer</summary>


So that a handler gets only the part of the state it needs. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to check routes without a database?

<details>
<summary>Answer</summary>


Put a trait object with a fake implementation into the state. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When to call `with_state` on a nested router with its own state?

<details>
<summary>Answer</summary>


Before `nest`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 How does `#[axum::debug_handler]` help?

<details>
<summary>Answer</summary>


It gives a clear error about why a function does not fit as a handler. → [Expert](expert.en.md)


</details>

## 10. 🔴 How not to print a key along with the settings?

<details>
<summary>Answer</summary>


A wrapper with its own `Debug` or the `secrecy` crate. → [Expert](expert.en.md)


</details>
