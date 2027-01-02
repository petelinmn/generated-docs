---
title: "Quiz: 07 · Debugging: defmt, GDB, HardFault"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 07-debugging
part: 2
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Debugging: defmt, GDB, HardFault

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a controller send at `info!("limit {}", 250)`?

- A) the ready text
- B) the number of the line and the value
- C) the name of the file
- D) nothing

<details>
<summary>Answer</summary>


**B.** A program on the computer puts the text in. → [Basics](basics.en.md)


</details>

## 2. 🟢 The `info!` log is empty. What to check first?

- A) the level `DEFMT_LOG` when building
- B) the size of the stack
- C) the version of Rust
- D) priorities

<details>
<summary>Answer</summary>


**A.** Without the variable only errors stay. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is `debug = true` in the `release` profile for?

<details>
<summary>Answer</summary>


So that a debugger knows lines and variables; this information does not get into Flash. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `backtrace` show?

- A) memory
- B) the chain of calls to the current place
- C) the log
- D) a list of interrupts

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 When is a breakpoint harmful?

- A) in `main`
- B) when the program drives a motor or keeps a connection
- C) in `release`
- D) in an emulator

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What is `pc` in a record of a crash?

- A) the top of the stack
- B) the address of the instruction at which it happened
- C) the return address
- D) an error code

<details>
<summary>Answer</summary>


**B.** The return address is `lr`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to turn an address into a line of code?

<details>
<summary>Answer</summary>


`addr2line -e` with the ELF file of the same build and the address. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why does a black box need the `MAGIC` mark?

- A) encryption
- B) to tell a record from garbage after switching the power on
- C) alignment
- D) checking the size

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A panic restarts the board but records nothing. What is bad about it?

- A) nothing
- B) the board may restart endlessly, and the cause is unknown
- C) Flash gets damaged
- D) it does not compile

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why can a log not be read with an ELF file of another build?

<details>
<summary>Answer</summary>


The number of a message is the address of a string in the `.defmt` section; in another build another string lies there. → [Expert](expert.en.md)


</details>

## 11. 🔴 A program works under a debugger and hangs without it. What is the probable cause?

- A) too little Flash
- B) semihosting was left in
- C) an old GDB
- D) a processor that is too fast

<details>
<summary>Answer</summary>


**B.** Without a debugger the `bkpt` instruction leads to a HardFault. → [Expert](expert.en.md)


</details>

## 12. 🔴 A watchdog is fed by a timer interrupt. What is wrong?

- A) everything is right
- B) the main loop may hang, and the interrupt goes on feeding
- C) too often
- D) DMA is needed

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
