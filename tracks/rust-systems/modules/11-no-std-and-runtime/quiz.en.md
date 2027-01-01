---
title: "Quiz: 11 · Without the standard library"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 11-no-std-and-runtime
part: 3
tags: [rust, no-std, alloc, panic-handler, runtime]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Without the standard library

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does `Vec` live?

- A) `core`
- B) `alloc`
- C) only `std`
- D) a separate crate

<details>
<summary>Answer</summary>


**B.** `std` only shows it. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is missing without an operating system?

- A) `Option`
- B) iterators
- C) `std::fs`
- D) atomics

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What to call a feature that turns files on?

- A) `no_std`
- B) `std`
- C) `embedded`
- D) `core`

<details>
<summary>Answer</summary>


**B.** Features only add. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why does a build on your own machine not prove `no_std`?

<details>
<summary>Answer</summary>


`std` is there, and a dependency takes it unnoticed. A `none` target is needed. → [Basics](basics.en.md)


</details>

## 5. 🟢 What to replace `HashMap` with in `no_std`?

<details>
<summary>Answer</summary>


`BTreeMap` from `alloc` or the crate `hashbrown`. → [Basics](basics.en.md)


</details>

## 6. 🟡 What must a program without `std` have?

- A) an allocator
- B) an entry point and a panic handler
- C) libc
- D) `main`

<details>
<summary>Answer</summary>


**B.** An allocator is needed only for `alloc`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is `_start` marked `naked`?

- A) for size
- B) a prologue would shift the stack given by the kernel
- C) otherwise the name is not seen
- D) for debugging

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is needed for `write!` to work?

<details>
<summary>Answer</summary>


Implement `core::fmt::Write`: one function `write_str`. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Where to write tests for a `no_std` program?

- A) next to `_start`
- B) in a library with the logic, on an ordinary machine
- C) nowhere
- D) in the panic handler

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why is `options(nomem)` not allowed for `write`?

- A) does not build
- B) the kernel reads memory, and the compiler might put off writing to it
- C) slower
- D) it is allowed

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Who turns `SIGPIPE` off?

- A) the kernel
- B) `lang_start` from `std`
- C) the compiler
- D) `println!`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 A library is built with `default-features = false`, but `std` is on. Why?

<details>
<summary>Answer</summary>


Another crate in the tree turned it on: features merge. → [Expert](expert.en.md)


</details>
