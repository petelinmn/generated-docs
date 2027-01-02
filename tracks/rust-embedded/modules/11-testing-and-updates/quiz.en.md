---
title: "Quiz: 11 · Testing and firmware updates"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 11-testing-and-updates
part: 3
tags: [rust, embedded, testing, bootloader, firmware-update, flash]
versions: "Rust 1.101, cortex-m 0.7, nrf51-pac 0.12, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Testing and firmware updates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to test the formula for a temperature?

- A) only on a board
- B) on a computer, with an ordinary `cargo test`
- C) at a customer's
- D) in the bootloader

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What is `harness = false` for?

<details>
<summary>Answer</summary>


The standard run of tests requires `std`; without it a test file is an ordinary program with its own `main`. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does a bootloader do?

- A) compiles the program
- B) starts first and chooses a version
- C) makes Flash faster
- D) prints the log

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Where is a new version written?

- A) over the running one
- B) into the free slot
- C) into RAM
- D) into the bootloader

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What is tested only on a chip or in an emulator?

- A) parsing of commands
- B) interrupts and the reserve of the stack
- C) rounding
- D) CRC

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 Why is `tried` written by the bootloader and not by the program?

<details>
<summary>Answer</summary>


A program that hangs writes nothing, and the bootloader would start it forever. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The power was lost before `MAGIC` was written. What happens when it is back?

- A) half of the new version starts
- B) the old one starts: there is no record about an update
- C) a brick
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A new version confirms itself with the first line. What is bad about it?

- A) nothing
- B) a version that does not work is fixed, there will be no rollback
- C) slow
- D) damages the CRC

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why are marks added without erasing?

- A) it compiles faster
- B) a write turns 1 into 0, and only a whole page is erased
- C) Rust requires it
- D) erasing is forbidden

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 An image for slot A was written into slot B. What happens?

- A) it works
- B) a failure: addresses in the code point at slot A
- C) the bootloader fixes the addresses
- D) a CRC error

<details>
<summary>Answer</summary>


**B.** The CRC matches: the bytes are whole. → [Expert](expert.en.md)


</details>

## 11. 🔴 How does a program in a slot get interrupts on Cortex-M0?

<details>
<summary>Answer</summary>


The table is always at address 0, so the bootloader takes the call and passes it to a handler from the table of the program. → [Expert](expert.en.md)


</details>

## 12. 🔴 What does a CRC not give?

- A) finding interference
- B) protection from a substituted image
- C) a check of the length
- D) speed

<details>
<summary>Answer</summary>


**B.** A signature is needed. → [Expert](expert.en.md)


</details>
