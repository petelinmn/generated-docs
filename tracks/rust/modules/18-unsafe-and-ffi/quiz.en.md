---
title: "Quiz: 18 · Unsafe and FFI"
lang: en
track: rust
kind: module
doc: quiz
slug: 18-unsafe-and-ffi
part: 3
tags: [rust, unsafe, ffi, raw-pointers, memory-safety]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-07
---

# Quiz: 18 · Unsafe and FFI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Inside an `unsafe` block borrow checking:

- A) Moves to run time
- B) Still applies
- C) Is off
- D) Becomes a warning

<details><summary>Answer</summary>

**B.** Only a few operations are added.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `CString::new("a\0b")`:

- A) Panics
- B) Escapes the zero
- C) Returns `Err`
- D) Truncates the string

<details><summary>Answer</summary>

**C.** An interior nul is not allowed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 An `unsafe extern` declaration with a wrong argument type:

- A) A compile error
- B) Always a link error
- C) A Rust panic
- D) The compiler will not notice

<details><summary>Answer</summary>

**D.** It is your promise.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `Box::into_raw` means:

- A) The memory stays until `from_raw` or similar
- B) The memory is freed
- C) The value is copied
- D) The C allocator owns it

<details><summary>Answer</summary>

**A.** Ownership is now manual.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `safe fn abs(...)` inside `unsafe extern`:

- A) Panics on error
- B) Is callable without `unsafe`
- C) Is verified by the compiler
- D) Cannot be foreign

<details><summary>Answer</summary>

**B.** The declaration author vouches for it.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 An uncaught panic inside an `extern "C" fn`:

- A) Unwinds into C
- B) Is ignored
- C) Aborts the process
- D) Returns 0

<details><summary>Answer</summary>

**C.** Unwinding needs `C-unwind`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 Which is UB?

- A) A `u8` overflow via `wrapping_add`
- B) A memory leak
- C) A panic
- D) A `bool` with value 3

<details><summary>Answer</summary>

**D.** An invalid value.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 The field order of an ordinary struct:

- A) Is unspecified
- B) Follows the declaration
- C) Is alphabetical
- D) Is as in C

<details><summary>Answer</summary>

**A.** C needs `repr(C)`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What does a `MaybeUninit<String>` do when it goes out of scope?

- A) Zeroes the memory
- B) Nothing, the string is not dropped
- C) Drops the string
- D) Panics

<details><summary>Answer</summary>

**B.** The compiler does not know whether it is initialized.
→ [Expert theory](expert.en.md)

</details>
