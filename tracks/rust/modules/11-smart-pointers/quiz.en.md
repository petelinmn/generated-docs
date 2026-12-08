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
updated: 2026-12-08
---

# Quiz: 11 · Smart pointers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who owns the value in a `Box`?

- A) Nobody
- B) The `Box` itself
- C) Everyone holding a reference
- D) The garbage collector

<details><summary>Answer</summary>

**B.** A single owner.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 After two `Rc::clone` calls the strong count is:

- A) 1
- B) 0
- C) 3
- D) 2

<details><summary>Answer</summary>

**C.** The original plus two.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `borrow()` while a `borrow_mut()` is alive:

- A) Waits
- B) Does not compile
- C) Returns a copy
- D) Panics

<details><summary>Answer</summary>

**D.** It is checked at run time.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Two `Rc` values point to each other:

- A) The memory is never freed
- B) It is freed at the end of `main`
- C) A panic
- D) A compile error

<details><summary>Answer</summary>

**A.** The counts never reach zero.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 An `Rc` in `thread::spawn`:

- A) Works
- B) Does not compile
- C) A data race
- D) A panic

<details><summary>Answer</summary>

**B.** `Rc` is not `Send`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `let _ = Guard;` drops the value:

- A) At program end
- B) Never
- C) Immediately
- D) At the end of the block

<details><summary>Answer</summary>

**C.** `_` does not bind.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `Rc::make_mut` with two owners:

- A) Panics
- B) Changes it for both
- C) Returns `None`
- D) Clones the value

<details><summary>Answer</summary>

**D.** Clone-on-write.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Size of `Box<dyn Debug>` on a 64-bit target:

- A) 16
- B) 8
- C) 24
- D) 0

<details><summary>Answer</summary>

**A.** Address plus method table.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does `Arc<RefCell<T>>` give across threads?

- A) Atomicity
- B) It does not compile when sent
- C) Safe mutation
- D) Locking

<details><summary>Answer</summary>

**B.** `RefCell` is not `Sync`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 When is a `LazyLock` initialized?

- A) At compile time
- B) On every access
- C) On first access
- D) Before `main`

<details><summary>Answer</summary>

**C.** Once and lazily.
→ [Expert theory](expert.en.md)

</details>
