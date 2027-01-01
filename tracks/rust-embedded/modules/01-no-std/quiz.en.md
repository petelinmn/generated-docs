---
title: "Quiz: 01 · A program without an operating system"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · A program without an operating system

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is available with `#![no_std]`?

- A) files and threads
- B) `core`: numbers, slices, iterators
- C) nothing
- D) only `unsafe`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does `main` have the type `-> !`?

<details>
<summary>Answer</summary>


There is no operating system, there is nowhere to return. → [Basics](basics.en.md)


</details>

## 3. 🟢 Who calls a function with `#[entry]`?

- A) QEMU
- B) the start-up code of `cortex-m-rt`
- C) Cargo
- D) the panic handler

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What is `memory.x` for?

- A) for tests
- B) it tells the linker the addresses of Flash and RAM
- C) it keeps variables
- D) it turns a heap on

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A program with `hprintln!` on a board without a debugger…

- A) works silently
- B) hangs or crashes
- C) prints to UART
- D) does not build

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 A fifth number is put into a `heapless::Vec<i32, 4>`. What happens?

- A) a panic
- B) an `Err` with this number
- C) the buffer grows
- D) the first one disappears

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is the formula without `f32` smaller?

<details>
<summary>Answer</summary>


A Cortex-M0 has no unit for fractions, and with `f32` library functions get into the program. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is the danger of a heap in a device that works for years?

- A) none
- B) fragmentation and a sudden lack of memory
- C) slow reading of Flash
- D) Rust has none

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Where to put a 4 KB buffer with 16 KB of RAM?

- A) in `main`
- B) in a `static`
- C) in Flash
- D) in a `String`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The first word of Flash is `0x20004000`. What is it?

- A) the address of `main`
- B) the initial stack pointer
- C) the size of the program
- D) a checksum

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 `static LIMIT: AtomicU32 = AtomicU32::new(250)`. Where does 250 lie before the start?

<details>
<summary>Answer</summary>


In Flash; `Reset` copies it to RAM. → [Expert](expert.en.md)


</details>

## 12. 🔴 `fetch_add` does not build for `thumbv6m`. Why?

- A) nightly is needed
- B) the processor has no atomic change
- C) there is no `std`
- D) little memory

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
