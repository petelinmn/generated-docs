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
updated: 2026-12-08
---

# Quiz: 12 · Concurrency

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why does `thread::spawn(|| println!("{v:?}"))` fail for a local `v`?

- A) `async` is needed
- B) The thread may outlive `v`
- C) `Vec` is not `Send`
- D) `println!` is forbidden in threads

<details><summary>Answer</summary>

**B.** Use `move` or `scope`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What happens to `v` after `tx.send(v)`?

- A) It stays usable
- B) It is borrowed
- C) It is moved into the channel
- D) It is copied

<details><summary>Answer</summary>

**C.** Ownership is transferred.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A shared counter across `spawn` threads needs:

- A) `Rc<RefCell<T>>`
- B) `Box<T>`
- C) `&mut T`
- D) `Arc<Mutex<T>>`

<details><summary>Answer</summary>

**D.** Ownership plus locking.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `rx.iter()` never ends. A likely cause:

- A) A `tx` is still alive
- B) The channel is bounded
- C) There is no `Mutex`
- D) `join` was not called

<details><summary>Answer</summary>

**A.** The receiver waits for more.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does `lock()` do after a holder panicked?

- A) Resets the data
- B) Returns `Err` carrying the guard
- C) Waits forever
- D) Panics itself

<details><summary>Answer</summary>

**B.** Poisoning can be bypassed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 In edition 2024 a guard in an `if let` scrutinee is released:

- A) At the end of the function
- B) Only by hand
- C) Before the `else` block
- D) Right after matching

<details><summary>Answer</summary>

**C.** It is still alive in the `then` block.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 A `Cell` shared by reference with scoped threads:

- A) A race
- B) A panic
- C) Works
- D) Does not compile

<details><summary>Answer</summary>

**D.** `Cell` is not `Sync`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Publishing data through a flag needs:

- A) `Release` and `Acquire`
- B) Two `Relaxed`
- C) `Acquire` only
- D) Nothing

<details><summary>Answer</summary>

**A.** They create happens-before.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Can a `MutexGuard` be moved to another thread?

- A) Only in a `scope`
- B) No
- C) Yes
- D) Only via `Arc`

<details><summary>Answer</summary>

**B.** It is not `Send`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 On a mismatch `compare_exchange` returns:

- A) `None`
- B) It panics
- C) `Err` with the current value
- D) `Ok` with the old one

<details><summary>Answer</summary>

**C.** The value is unchanged.
→ [Expert theory](expert.en.md)

</details>
