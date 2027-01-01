---
title: "Quiz: 06 · WASI"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 06-wasi
part: 2
tags: [rust, webassembly, wasi, wasmtime, sandbox]
versions: "Rust 1.101, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · WASI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A run without flags. What can the program read?

- A) any file of the user
- B) files of the current folder
- C) only the standard input
- D) nothing, it does not start

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `--dir data::/in` do?

- A) copies a folder
- B) shows the folder `data` to the program under the name `/in`
- C) changes the current folder
- D) creates `/in` on the disk

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `env::var("HOME")` returned an error. Why?

<details>
<summary>Answer</summary>


Variables of the system are not passed, `--env` is needed. → [Basics](basics.en.md)


</details>

## 4. 🟢 Does a `.wasm` have to be rebuilt for ARM?

- A) yes
- B) no, the runtime creates machine code
- C) only for macOS
- D) only with SIMD

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What changes in the code of a program for WASI?

- A) `no_std` is needed
- B) usually nothing, the target changes
- C) all functions with `extern "C"`
- D) `wasm-bindgen` is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 `thread::spawn` in WASI?

- A) works
- B) a panic: there are no threads
- C) works one after another
- D) does not build

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A counter in a `static` of a `wasmtime serve` handler is always 1. Why?

<details>
<summary>Answer</summary>


Every request gets a new instance with clean memory. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `PermissionDenied` and `ConnectionRefused` when connecting. What is the difference?

- A) none
- B) the first is a ban of the runtime, the second means nobody listens
- C) the other way round
- D) depends on the system

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A partner's program may loop forever. What to add?

<details>
<summary>Answer</summary>


A limit of time or fuel: `-W timeout=5s`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 How to learn without running whether a component asks for the network?

- A) impossible
- B) look at the imports with `wasm-tools component wit`
- C) read the `.js`
- D) by the size

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Why does `data/../secret` not open although the path is right?

<details>
<summary>Answer</summary>


The runtime opens files only inside the given folder and takes `..` apart itself. → [Expert](expert.en.md)


</details>

## 12. 🔴 How does a `wasip2` file differ from a `wasip1` one?

- A) in size
- B) it is a component and not a module
- C) it is 64-bit
- D) in nothing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
