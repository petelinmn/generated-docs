---
title: "Quiz: 12 · Concurrency"
lang: en
track: rust
kind: module
doc: quiz
slug: 12-concurrency
part: 2
tags: [rust, concurrency, threads, synchronization]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 12 · Concurrency

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What happens to `v` after `tx.send(v)`?

- A) It is borrowed
- B) It is moved into the channel
- C) It is copied
- D) It stays usable

<details><summary>Answer</summary>

**B.** Ownership is transferred.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 A shared counter across `spawn` threads needs:

- A) `Box<T>`
- B) `&mut T`
- C) `Arc<Mutex<T>>`
- D) `Rc<RefCell<T>>`

<details><summary>Answer</summary>

**C.** Ownership plus locking.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `rx.iter()` never ends. A likely cause:

- A) The channel is bounded
- B) There is no `Mutex`
- C) `join` was not called
- D) A `tx` is still alive

<details><summary>Answer</summary>

**D.** The receiver waits for more.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 What does `lock()` do after a holder panicked?

- A) Returns `Err` carrying the guard
- B) Waits forever
- C) Panics itself
- D) Resets the data

<details><summary>Answer</summary>

**A.** Poisoning can be bypassed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 In edition 2024 a guard in an `if let` scrutinee is released:

- A) Only by hand
- B) Before the `else` block
- C) Right after matching
- D) At the end of the function

<details><summary>Answer</summary>

**B.** It is still alive in the `then` block.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A `Cell` shared by reference with scoped threads:

- A) A panic
- B) Works
- C) Does not compile
- D) A race

<details><summary>Answer</summary>

**C.** `Cell` is not `Sync`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Publishing data through a flag needs:

- A) Two `Relaxed`
- B) `Acquire` only
- C) Nothing
- D) `Release` and `Acquire`

<details><summary>Answer</summary>

**D.** They create happens-before.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Can a `MutexGuard` be moved to another thread?

- A) No
- B) Yes
- C) Only via `Arc`
- D) Only in a `scope`

<details><summary>Answer</summary>

**A.** It is not `Send`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 On a mismatch `compare_exchange` returns:

- A) It panics
- B) `Err` with the current value
- C) `Ok` with the old one
- D) `None`

<details><summary>Answer</summary>

**B.** The value is unchanged.
→ [Expert theory](expert.en.md)

</details>
