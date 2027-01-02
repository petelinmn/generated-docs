---
title: "Quiz: 10 · DMA and power"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · DMA and power

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the processor do during a DMA transfer?

- A) copies bytes
- B) anything: computes or sleeps
- C) waits in a loop
- D) stops

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does a buffer on the stack not fit?

<details>
<summary>Answer</summary>


The function may end before the transfer, and the device damages somebody else's data. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to get the buffer back?

- A) read by a pointer
- B) from `wait`, which returns the channel and the buffer
- C) in no way
- D) through a `static mut`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 A controller works for 20 ms a minute. What decides the life of the battery?

- A) the speed of the processor
- B) the current of sleep
- C) the size of Flash
- D) the number of tasks

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Three bytes of a command must be sent. What is simpler?

- A) DMA in a circle
- B) an ordinary write with waiting
- C) two half-buffers
- D) a second processor

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 A circular buffer of two halves, 4 ms each. The program thought for 5 ms. What happens?

- A) nothing
- B) a mixture of old and new data is possible
- C) DMA waits
- D) a build error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why may `while !READY { wfi() }` sleep through an event?

<details>
<summary>Answer</summary>


An event between the check and `wfi` has already been handled: nothing is left to wake up. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to fix it?

- A) repeat `wfi`
- B) check and fall asleep with closed interrupts
- C) remove the check
- D) raise the priority

<details>
<summary>Answer</summary>


**B.** A waiting interrupt wakes `wfi` up then too. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why a counter of what is written if there is a place in the buffer?

- A) for beauty
- B) to notice that the writer went round the circle
- C) it saves memory
- D) it makes DMA faster

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A transfer holds a borrow and stops in `Drop`. Why is it unreliable?

- A) slow
- B) `mem::forget` is safe and skips `Drop`
- C) it does not compile
- D) nightly is needed

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Why a `compiler_fence` before the start if the write into the buffer stands earlier in the code?

<details>
<summary>Answer</summary>


The compiler does not see a connection between the buffer and the start register and has the right to move an ordinary write. → [Expert](expert.en.md)


</details>

## 12. 🔴 On nRF52 `write_from_ram("hello".as_bytes())` returned an error. Why?

- A) the string is too short
- B) the literal lies in Flash, and EasyDMA reads only RAM
- C) there is no zero at the end
- D) the UART is busy

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
