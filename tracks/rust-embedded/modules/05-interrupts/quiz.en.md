---
title: "Quiz: 05 · Interrupts"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · Interrupts

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What calls an interrupt handler?

- A) `main`
- B) the processor, by the vector table
- C) Cargo
- D) a debugger

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why does `wfi` stand in a `while` loop?

<details>
<summary>Answer</summary>


Any interrupt wakes the processor up; the condition must be checked again. → [Basics](basics.en.md)


</details>

## 3. 🟢 An interrupt is allowed in the timer but not in the NVIC. What happens?

- A) the handler is called once
- B) the handler is not called
- C) a panic
- D) a build error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `critical_section::with` do?

- A) makes code faster
- B) delays interrupts while the closure runs
- C) loses interrupts
- D) creates a thread

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why did the common counter show less than it should?

- A) an overflow
- B) the handler squeezed in between the reading and the writing
- C) a mistake of the timer
- D) `Relaxed` loses writes

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `critical_section::Mutex` protect?

- A) data from other threads of an OS
- B) data: access only with a pass from a critical section
- C) Flash from writing
- D) the stack

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why does an SPSC queue work without critical sections?

<details>
<summary>Answer</summary>


The writer changes only its own pointer, the reader only its own; writing one word is atomic. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The queue is full. What should the handler do?

- A) wait for room
- B) give the value up and return
- C) call `main`
- D) enlarge the queue

<details>
<summary>Answer</summary>


**B.** It may not wait: the reader does not work until the handler finishes. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 When to call `NVIC::unmask`?

- A) as the first line
- B) when everything the handler uses is ready
- C) in the handler
- D) never

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 SWI0 has priority 128, SWI1 has 0. Who interrupts whom?

- A) SWI0 interrupts SWI1
- B) SWI1 interrupts SWI0
- C) nobody
- D) both

<details>
<summary>Answer</summary>


**B.** A smaller number is more important. → [Expert](expert.en.md)


</details>

## 11. 🔴 `main` does not make a step, the device "hangs", there is no panic. What to check first?

<details>
<summary>Answer</summary>


Whether the handler clears its event: otherwise it is called endlessly. → [Expert](expert.en.md)


</details>

## 12. 🔴 How to get `fetch_add` on Cortex-M0?

- A) `opt-level = 3`
- B) `portable-atomic` with a critical section inside
- C) `static mut`
- D) it is impossible

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
