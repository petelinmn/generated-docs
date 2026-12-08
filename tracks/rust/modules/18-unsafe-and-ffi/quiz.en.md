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
updated: 2026-12-08
---

# Quiz: 18 · Unsafe and FFI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these needs `unsafe`?

- A) Checking `is_null`
- B) Dereferencing a `*const T`
- C) Creating a `*const T`
- D) Calling `Box::new`

<details><summary>Answer</summary>

**B.** Only the dereference.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Inside an `unsafe` block borrow checking:

- A) Becomes a warning
- B) Moves to run time
- C) Still applies
- D) Is off

<details><summary>Answer</summary>

**C.** Only a few operations are added.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `CString::new("a\0b")`:

- A) Truncates the string
- B) Panics
- C) Escapes the zero
- D) Returns `Err`

<details><summary>Answer</summary>

**D.** An interior nul is not allowed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 An `unsafe extern` declaration with a wrong argument type:

- A) The compiler will not notice
- B) A compile error
- C) Always a link error
- D) A Rust panic

<details><summary>Answer</summary>

**A.** It is your promise.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `Box::into_raw` means:

- A) The C allocator owns it
- B) The memory stays until `from_raw` or similar
- C) The memory is freed
- D) The value is copied

<details><summary>Answer</summary>

**B.** Ownership is now manual.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `safe fn abs(...)` inside `unsafe extern`:

- A) Cannot be foreign
- B) Panics on error
- C) Is callable without `unsafe`
- D) Is verified by the compiler

<details><summary>Answer</summary>

**C.** The declaration author vouches for it.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 An uncaught panic inside an `extern "C" fn`:

- A) Returns 0
- B) Unwinds into C
- C) Is ignored
- D) Aborts the process

<details><summary>Answer</summary>

**D.** Unwinding needs `C-unwind`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 Which is UB?

- A) A `bool` with value 3
- B) A `u8` overflow via `wrapping_add`
- C) A memory leak
- D) A panic

<details><summary>Answer</summary>

**A.** An invalid value.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The field order of an ordinary struct:

- A) Is as in C
- B) Is unspecified
- C) Follows the declaration
- D) Is alphabetical

<details><summary>Answer</summary>

**B.** C needs `repr(C)`.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What does a `MaybeUninit<String>` do when it goes out of scope?

- A) Panics
- B) Zeroes the memory
- C) Nothing, the string is not dropped
- D) Drops the string

<details><summary>Answer</summary>

**C.** The compiler does not know whether it is initialized.
→ [Expert theory](expert.en.md)

</details>
