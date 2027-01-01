---
title: "Quiz: 09 · Lock-free structures"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 09-lock-free
part: 3
tags: [rust, lock-free, atomics, aba-problem, epoch-reclamation]
versions: "Rust 1.101, crossbeam-epoch 0.9"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Lock-free structures

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many threads write to an SPSC queue?

- A) any number
- B) one
- C) two
- D) none

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How does SPSC know that the queue is full?

<details>
<summary>Answer</summary>


`written − read` equals the number of cells. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is wrong in the naive stack?

- A) it is slow
- B) a node is freed while another thread reads it
- C) there is no `SeqCst`
- D) too few cells

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 The fastest counter for eight threads?

- A) `Mutex<u64>`
- B) one `AtomicU64`
- C) one per thread, add up at the end
- D) `RwLock`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why `CachePadded`?

- A) to align a `u128`
- B) so that counters do not share a cache line
- C) it saves memory
- D) for `Send`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `defer_destroy` do?

- A) frees at once
- B) frees when everyone who could see it has left
- C) never frees
- D) gives to another thread

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is bad about a long-living `Guard`?

<details>
<summary>Answer</summary>


While it is alive, the garbage of all threads is not freed. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Settings are read constantly and changed once an hour. What is simpler and right?

- A) a stack of your own on epochs
- B) `arc-swap`
- C) `static mut`
- D) a channel

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Is `dashmap` lock-free?

<details>
<summary>Answer</summary>


No: the table is divided into parts, each has its own lock. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What is ABA?

- A) two locks in different orders
- B) a value changed and came back, the comparison does not see it
- C) a kind of tree
- D) a data race

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 Lock-free promises that…

- A) it will be faster
- B) someone always moves on
- C) everyone finishes in N steps
- D) there will be no `unsafe`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 A load test ran for an hour without errors. Is the structure right?

<details>
<summary>Answer</summary>


Not proved: a rare order might not have happened. loom and Miri are needed. → [Expert](expert.en.md)


</details>
