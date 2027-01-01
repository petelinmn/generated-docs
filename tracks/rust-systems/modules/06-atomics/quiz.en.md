---
title: "Quiz: 06 · Atomics"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 06-atomics
part: 2
tags: [rust, atomics, memory-ordering, concurrency, loom]
versions: "Rust 1.101, loom 0.7"
status: draft
updated: 2027-01-01
---

# Quiz: 06 · Atomics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why does `n.store(n.load() + 1)` lose additions?

- A) `store` is slow
- B) another thread gets in between the read and the write
- C) not enough memory
- D) `SeqCst` is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Which operation adds indivisibly?

- A) `swap`
- B) `fetch_add`
- C) `load`
- D) `store`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 A thread put data and raised a flag. Which orderings are needed?

- A) `Relaxed` for both
- B) `Release` on the write, `Acquire` on the read
- C) `Acquire` on the write, `Release` on the read
- D) any

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Is `Relaxed` enough for a counter of visits printed at the end?

<details>
<summary>Answer</summary>


Yes: it says nothing about other data. → [Basics](basics.en.md)


</details>

## 5. 🟢 The amount left and the sum have to change together. What to take?

- A) two atomics
- B) `Mutex`
- C) `Cell`
- D) `SeqCst`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `compare_exchange(5, 4, …)` return if there is 3?

- A) `Ok(3)`
- B) `Err(3)` without writing anything
- C) writes 4
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why does a lock wait with `load` and not by repeating `swap`?

<details>
<summary>Answer</summary>


`swap` is a write: it chases the cache line between cores and hinders the owner. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is `park` in a loop?

- A) for speed
- B) a thread may wake up for no reason
- C) the compiler requires it
- D) for `Drop`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Which ordering does releasing a lock have?

- A) `Relaxed`
- B) `Acquire`
- C) `Release`
- D) it does not matter

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Each raises its own flag and looks at the other's. Why is `Release`/`Acquire` not enough?

<details>
<summary>Answer</summary>


Both may read before their write is seen by the other. One order is needed, `SeqCst`. → [Expert](expert.en.md)


</details>

## 11. 🔴 A mistake in an ordering is not seen on Intel. Why is it dangerous?

- A) it is not
- B) the compiler reorders too, and ARM does it in the processor as well
- C) Intel is slower
- D) because of Miri

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 How is `loom` stronger than an ordinary test with threads?

<details>
<summary>Answer</summary>


It goes through all allowed orders and not the one that happened. → [Expert](expert.en.md)


</details>
