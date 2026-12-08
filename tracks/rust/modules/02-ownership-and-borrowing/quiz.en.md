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
updated: 2026-12-08
---

# Quiz: 02 · Ownership and borrowing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `let a = vec![1]; let b = a; a.len();`:

- A) A panic
- B) A compile error
- C) 1
- D) 0

<details><summary>Answer</summary>

**B.** `a` was moved.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `let x = 5; let y = x; x + y`:

- A) 5
- B) A panic
- C) 10
- D) A compile error

<details><summary>Answer</summary>

**C.** `i32` is `Copy`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 The best parameter for reading a string:

- A) `String`
- B) `&String`
- C) `&mut String`
- D) `&str`

<details><summary>Answer</summary>

**D.** Accepts literals and `String`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Drop order of `let a; let b;`:

- A) `b` then `a`
- B) `a` then `b`
- C) Simultaneously
- D) Unspecified

<details><summary>Answer</summary>

**A.** Reverse declaration order.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 Two `&mut` to `v[0]` and `v[1]`:

- A) Only in release
- B) Does not compile
- C) Allowed
- D) A panic

<details><summary>Answer</summary>

**B.** The compiler does not distinguish indices.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `let r = &v[0]; println!("{r}"); v.push(1);`:

- A) A panic
- B) A dangling reference
- C) Compiles
- D) A borrow error

<details><summary>Answer</summary>

**C.** The borrow ended at the last use.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `mem::take(&mut v)` leaves in `v`:

- A) Garbage
- B) The old data
- C) Nothing, `v` is unusable
- D) The default value

<details><summary>Answer</summary>

**D.** It requires `Default`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `for x in v` over a `Vec<String>`:

- A) Consumes the vector
- B) Yields `&String`
- C) Copies the strings
- D) Yields `&mut String`

<details><summary>Answer</summary>

**A.** Use `&v` to keep it.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 What does the borrow checker **not** prevent?

- A) Data races
- B) Deadlocks
- C) Use after free
- D) Double free

<details><summary>Answer</summary>

**B.** It is not a memory error.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Creating an `Rc` cycle and forgetting it:

- A) A panic
- B) Undefined behaviour
- C) A leak, but not UB
- D) A compile error

<details><summary>Answer</summary>

**C.** Leaks are safe.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 `drop(x)` is:

- A) A keyword
- B) A destructor call through a reference
- C) A hint to the GC
- D) A function that takes ownership of `x`

<details><summary>Answer</summary>

**D.** `Drop::drop` cannot be called directly.
→ [Expert theory](expert.en.md)

</details>
