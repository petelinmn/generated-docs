---
title: "Quiz: 04 · Errors for the user"
lang: en
track: rust-cli
kind: module
doc: quiz
slug: 04-errors
part: 1
tags: [rust, cli, error-handling, anyhow, thiserror]
versions: "Rust 1.101, anyhow 1, thiserror 2"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Errors for the user

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is missing in `No such file or directory (os error 2)`?

- A) the error code
- B) the name of the file and the action
- C) the name of the author
- D) the call stack

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `{error:#}` of an `anyhow::Error` print?

- A) only the top layer
- B) the whole chain in one line
- C) the stack
- D) the exit code

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `bail!("…")` is:

- A) a panic
- B) an early return of an error
- C) a warning
- D) an exit from the process

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Where is a panic appropriate?

- A) a file is not found
- B) a wrong argument
- C) a condition impossible in a correct program is broken
- D) there is no network

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why are messages written with a small letter and without a period?

<details>
<summary>Answer</summary>


They are glued into a chain through a colon. → [Basics](basics.en.md)


</details>

## 6. 🟡 A caller of a library needs different actions for different errors. The choice:

- A) `anyhow::Error`
- B) an enum with `thiserror`
- C) `String`
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to find out after `.context(…)` that the cause is "file not found"?

- A) impossible
- B) look for the text "found"
- C) `chain()` and `downcast_ref::<io::Error>()`
- D) `RUST_BACKTRACE`

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is bad about `#[from] io::Error` in a variant?

- A) it does not compile
- B) it is lost which file it happened with
- C) it is slow
- D) it hides the cause

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why write `orders.csv:3: wrong price`?

<details>
<summary>Answer</summary>


It is a familiar form: editors and terminals turn it into a link to the line. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The sum for a file is too low, there are no errors. The code has `filter_map(|l| l.parse().ok())`. What is the matter?

- A) an overflow
- B) broken lines are silently skipped
- C) the encoding
- D) the buffer is not flushed

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 The cause was printed twice. Why?

<details>
<summary>Answer</summary>


`Display` of the layer already includes the cause, and it is also returned from `source`. Keep one. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why can an `anyhow::Error` not be passed where `impl std::error::Error` is needed?

<details>
<summary>Answer</summary>


It does not implement this trait because of the overlap of `From` implementations. → [Expert](expert.en.md)


</details>
