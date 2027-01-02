---
title: "Quiz: 02 · Toolchain and memory"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Toolchain and memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does an unchanging table `static TABLE: [u16; 512]` lie?

- A) on the stack
- B) in `.rodata`, in Flash
- C) in `.bss`
- D) on the heap

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 A log of 256 zeros. How much Flash does it take?

- A) 1 KB
- B) none: it is `.bss`
- C) 2 KB
- D) depends on the name

<details>
<summary>Answer</summary>


**B.** Room is needed only in RAM. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which section takes both Flash and RAM?

<details>
<summary>Answer</summary>


`.data`: starting values in Flash, variables in RAM. → [Basics](basics.en.md)


</details>

## 4. 🟢 Which command shows the size of sections?

- A) `cargo size -- -A`
- B) `ls -l`
- C) `cargo tree`
- D) `cargo check`

<details>
<summary>Answer</summary>


**A.** `ls` shows the file with debug information. → [Basics](basics.en.md)


</details>

## 5. 🟢 Who places sections at addresses?

- A) Cargo
- B) the linker by `memory.x`
- C) the processor
- D) QEMU

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What made the program in the example smaller most of all?

- A) removing comments
- B) going from `debug` to `release`
- C) `debug = true`
- D) `opt-level = "z"` instead of `"s"`

<details>
<summary>Answer</summary>


**B.** The difference between `s` and `z` is tens of bytes, `debug = true` has no influence. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The stack overflowed without `flip-link`. What will the program see?

- A) a panic
- B) nothing, but data are damaged
- C) a build error
- D) a restart

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How does `flip-link` catch an overflow?

<details>
<summary>Answer</summary>


It swaps the stack and the data: the stack goes beyond the beginning of RAM, and access to memory that does not exist causes a failure. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is painting the stack for?

- A) for speed
- B) to learn the greatest depth taken
- C) for protection from writing
- D) Rust requires it

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What happens to a counter in `.uninit` after `sys_reset`?

- A) zero
- B) the previous value
- C) 250
- D) undefined

<details>
<summary>Answer</summary>


**B.** RAM does not lose power at a reset, and the startup code does not touch `.uninit`. → [Expert](expert.en.md)


</details>

## 11. 🔴 The page of settings in Flash was replaced, but the program prints the old number. Why?

<details>
<summary>Answer</summary>


Without `read_volatile` the compiler put the number into the code when building. → [Expert](expert.en.md)


</details>

## 12. 🔴 What is `KEEP` for in a linker script?

- A) to get the section into RAM
- B) to keep it from being thrown out as unused
- C) for alignment
- D) for encryption

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
