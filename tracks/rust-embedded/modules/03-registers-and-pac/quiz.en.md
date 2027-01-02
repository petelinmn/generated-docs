---
title: "Quiz: 03 · Registers and PAC"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Registers and PAC

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is a register of a device for a program?

- A) a variable on the stack
- B) a cell with a special address
- C) a file
- D) a thread

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `write_volatile` forbid?

- A) interrupts during the write
- B) throwing the write out or merging it while optimizing
- C) writing from two places
- D) reading the same address

<details>
<summary>Answer</summary>


**B.** It gives neither atomicity nor protection from interrupts. → [Basics](basics.en.md)


</details>

## 3. 🟢 How does a PAC know the addresses?

<details>
<summary>Answer</summary>


From the maker's SVD file: `svd2rust` generates the crate from it. → [Basics](basics.en.md)


</details>

## 4. 🟢 A second call of `Peripherals::take()` returns…

- A) a copy
- B) `None`
- C) a panic
- D) a build error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 One field of a register must change. What to take?

- A) `write`
- B) `modify`
- C) `reset`
- D) `read`

<details>
<summary>Answer</summary>


**B.** `write` returns the other fields to their starting values. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does `Uart::new` take `UART0` by value?

<details>
<summary>Answer</summary>


So that the registers have one owner: a second driver on the same port does not build. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The `TXDRDY` event was not cleared before sending. What happens?

- A) a panic
- B) the wait ends at once, by the old event
- C) the byte is sent twice
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `modify` of one register is both in the program and in an interrupt. What is the threat?

- A) a build error
- B) the loss of one of the changes
- C) none
- D) hanging

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What does implementing `core::fmt::Write` give?

- A) speed
- B) `write!` and `writeln!` for a device of your own
- C) reading
- D) DMA

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What did `gpio.outset.write(|w| w.pin13().set())` turn into?

- A) a library call
- B) one write of a number to an address
- C) a loop
- D) an interrupt

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 What is `const _: () = assert!(offset_of!(…) == 0x100)` for?

<details>
<summary>Answer</summary>


A mistake in the size of a gap is found when building, not on a board. → [Expert](expert.en.md)


</details>

## 12. 🔴 A program with `Peripherals::take()` does not link: `_critical_section_1_0_acquire` is missing. What to do?

- A) turn on `critical-section-single-core` of `cortex-m`
- B) take nightly
- C) delete `memory.x`
- D) call `steal()` everywhere

<details>
<summary>Answer</summary>


**A.** `steal()` removes the error together with the check for a single owner. → [Expert](expert.en.md)


</details>
