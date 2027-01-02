---
title: "Quiz: 09 · RTIC: priorities and resources"
lang: en
track: rust-embedded
kind: module
doc: quiz
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · RTIC: priorities and resources

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Tasks with priorities 1 and 3 in RTIC. Who interrupts whom?

- A) 1 interrupts 3
- B) 3 interrupts 1
- C) nobody
- D) whoever came first

<details>
<summary>Answer</summary>


**B.** In RTIC a bigger number is more important. → [Basics](basics.en.md)


</details>

## 2. 🟢 Data are needed by one task. Where to keep them?

- A) `shared`
- B) `local`
- C) `static mut`
- D) in Flash

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does the type `alarms_that_needs_to_be_locked` mean?

<details>
<summary>Answer</summary>


Common data were touched without `lock`, though another task may interrupt this one. → [Basics](basics.en.md)


</details>

## 4. 🟢 How does a hardware task differ from a software one?

- A) it is written in C
- B) an interrupt of a device calls it, and `spawn` calls a software one
- C) it has no priority
- D) it works faster

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `init` do?

- A) waits for events
- B) sets devices up and returns the starting resources
- C) works in the background
- D) handles a panic

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 `spawn` returned `Err(252)`. What is it?

- A) error code 252
- B) the task is busy, the value is returned
- C) a panic
- D) no memory

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is "measured 221" printed before "reported 215"?

<details>
<summary>Answer</summary>


When `report` took a value, room appeared in the channel, and the more important `measure` interrupted it before printing. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A computation of 3 ms goes under a `lock`. Who suffers?

- A) nobody
- B) more important tasks with a priority up to the ceiling of the resource
- C) only `idle`
- D) the compiler

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How to pass a flow of readings to a less important task?

- A) `static mut`
- B) through a channel from `rtic-sync`
- C) through `init`
- D) in no way

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A resource is used by tasks with priorities 1, 2 and 4. What is the ceiling?

- A) 1
- B) 7
- C) 4
- D) 2

<details>
<summary>Answer</summary>


**C.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Why is one stack enough in RTIC?

<details>
<summary>Answer</summary>


An interrupted task goes on only after the one that interrupted it ends: the calls are nested. → [Expert](expert.en.md)


</details>

## 12. 🔴 Tasks with priorities 2 and 3 share a resource. How many instructions does `lock` add in the second one?

- A) tens
- B) none: its priority equals the ceiling
- C) depends on the data
- D) a scheduler call

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
