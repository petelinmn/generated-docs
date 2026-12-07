---
title: "Quiz: 02 · Ownership and borrowing"
lang: en
track: rust
kind: module
doc: quiz
slug: 02-ownership-and-borrowing
part: 1
tags: [rust, ownership, borrowing, references, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 02 · Ownership and borrowing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `let x = 5; let y = x; x + y`:

- A) A panic
- B) 10
- C) A compile error
- D) 5

<details><summary>Answer</summary>

**B.** `i32` is `Copy`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The best parameter for reading a string:

- A) `&String`
- B) `&mut String`
- C) `&str`
- D) `String`

<details><summary>Answer</summary>

**C.** Accepts literals and `String`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Drop order of `let a; let b;`:

- A) `a` then `b`
- B) Simultaneously
- C) Unspecified
- D) `b` then `a`

<details><summary>Answer</summary>

**D.** Reverse declaration order.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Two `&mut` to `v[0]` and `v[1]`:

- A) Does not compile
- B) Allowed
- C) A panic
- D) Only in release

<details><summary>Answer</summary>

**A.** The compiler does not distinguish indices.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `let r = &v[0]; println!("{r}"); v.push(1);`:

- A) A dangling reference
- B) Compiles
- C) A borrow error
- D) A panic

<details><summary>Answer</summary>

**B.** The borrow ended at the last use.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `mem::take(&mut v)` leaves in `v`:

- A) The old data
- B) Nothing, `v` is unusable
- C) The default value
- D) Garbage

<details><summary>Answer</summary>

**C.** It requires `Default`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `for x in v` over a `Vec<String>`:

- A) Yields `&String`
- B) Copies the strings
- C) Yields `&mut String`
- D) Consumes the vector

<details><summary>Answer</summary>

**D.** Use `&v` to keep it.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 What does the borrow checker **not** prevent?

- A) Deadlocks
- B) Use after free
- C) Double free
- D) Data races

<details><summary>Answer</summary>

**A.** It is not a memory error.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Creating an `Rc` cycle and forgetting it:

- A) Undefined behaviour
- B) A leak, but not UB
- C) A compile error
- D) A panic

<details><summary>Answer</summary>

**B.** Leaks are safe.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 `drop(x)` is:

- A) A destructor call through a reference
- B) A hint to the GC
- C) A function that takes ownership of `x`
- D) A keyword

<details><summary>Answer</summary>

**C.** `Drop::drop` cannot be called directly.
→ [Expert theory](expert.en.md)

</details>
