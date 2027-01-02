---
title: "Quiz: 08 · Async and Embassy"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Async and Embassy

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the executor do when all tasks are waiting?

- A) spins an empty loop
- B) puts the processor to sleep
- C) ends the program
- D) restarts the tasks

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 When does one task give way to another?

- A) every millisecond
- B) at an `.await` that is not ready yet
- C) at a function call
- D) never

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is `cortex_m::asm::delay` in a task a mistake?

<details>
<summary>Answer</summary>


The processor is busy for the whole delay, and the other tasks stand still. → [Basics](basics.en.md)


</details>

## 4. 🟢 Where are the variables of a task kept?

- A) on the heap
- B) in static memory
- C) in Flash
- D) on a separate stack

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A computation of 100 ms gets in the way of a pulse. What to do?

- A) enlarge the stack
- B) divide it into parts with `yield_now().await`
- C) remove `async`
- D) call `wfi`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 The state of a door must be passed, only the last one matters. What to take?

- A) `Channel`
- B) `Signal`
- C) `Mutex`
- D) `static mut`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How is a `Ticker` better than `Timer::after` in a loop?

<details>
<summary>Answer</summary>


It counts from a schedule, not from the end of the work, so the rhythm does not drift. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The channel is full. What does `send(x).await` do?

- A) loses `x`
- B) waits for room
- C) panics
- D) enlarges the channel

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What happens to a future at a timeout?

- A) it goes on in the background
- B) it is dropped
- C) it begins again
- D) it turns into a task

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why does a driver on a 16-bit timer wake up at least once in 50 ms?

<details>
<summary>Answer</summary>


The counter makes a circle in 65 ms; one may not look less often, otherwise the time is counted wrong. → [Expert](expert.en.md)


</details>

## 11. 🔴 `pool_size = 2`, a third copy is started. What happens?

- A) memory is taken from the heap
- B) an error instead of a task
- C) the first one stops
- D) a build error

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 How can a task interrupt another Embassy task without waiting for an `.await`?

- A) `select`
- B) run it on an `InterruptExecutor` with a higher priority
- C) `yield_now`
- D) `join`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
