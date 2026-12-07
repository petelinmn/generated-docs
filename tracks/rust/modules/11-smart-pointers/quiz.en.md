---
title: "Quiz: 11 · Smart pointers"
lang: en
track: rust
kind: module
doc: quiz
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 11 · Smart pointers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 After two `Rc::clone` calls the strong count is:

- A) 0
- B) 3
- C) 2
- D) 1

<details><summary>Answer</summary>

**B.** The original plus two.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `borrow()` while a `borrow_mut()` is alive:

- A) Does not compile
- B) Returns a copy
- C) Panics
- D) Waits

<details><summary>Answer</summary>

**C.** It is checked at run time.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Two `Rc` values point to each other:

- A) It is freed at the end of `main`
- B) A panic
- C) A compile error
- D) The memory is never freed

<details><summary>Answer</summary>

**D.** The counts never reach zero.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 An `Rc` in `thread::spawn`:

- A) Does not compile
- B) A data race
- C) A panic
- D) Works

<details><summary>Answer</summary>

**A.** `Rc` is not `Send`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `let _ = Guard;` drops the value:

- A) Never
- B) Immediately
- C) At the end of the block
- D) At program end

<details><summary>Answer</summary>

**B.** `_` does not bind.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `Rc::make_mut` with two owners:

- A) Changes it for both
- B) Returns `None`
- C) Clones the value
- D) Panics

<details><summary>Answer</summary>

**C.** Clone-on-write.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Size of `Box<dyn Debug>` on a 64-bit target:

- A) 8
- B) 24
- C) 0
- D) 16

<details><summary>Answer</summary>

**D.** Address plus method table.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 What does `Arc<RefCell<T>>` give across threads?

- A) It does not compile when sent
- B) Safe mutation
- C) Locking
- D) Atomicity

<details><summary>Answer</summary>

**A.** `RefCell` is not `Sync`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 When is a `LazyLock` initialized?

- A) On every access
- B) On first access
- C) Before `main`
- D) At compile time

<details><summary>Answer</summary>

**B.** Once and lazily.
→ [Expert theory](expert.en.md)

</details>
