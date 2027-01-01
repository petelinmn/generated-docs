---
title: "Quiz: 02 · Raw pointers"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Raw pointers

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these requires `unsafe`?

- A) creating a `*const T`
- B) copying a pointer
- C) reading through it
- D) comparing with zero

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `p: *const u32`, the address is 1000. What is the address of `p.add(2)`?

- A) 1002
- B) 1008
- C) 1004
- D) 1032

<details>
<summary>Answer</summary>


**B.** Two elements of 4 bytes. → [Basics](basics.en.md)


</details>

## 3. 🟢 A program with UB prints the right answer. Is it right?

<details>
<summary>Answer</summary>


No: the compiler promises nothing, and the answer may change with a version, settings or neighbouring code. → [Basics](basics.en.md)


</details>

## 4. 🟢 What to check `unsafe` code for UB with?

- A) `cargo check`
- B) Miri
- C) `cargo fmt`
- D) `cargo doc`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A pointer to `v[0]` was kept, and `v.push(1)` was called. What does it threaten?

<details>
<summary>Answer</summary>


The `Vec` may have grown and moved: the pointer is dangling. → [Basics](basics.en.md)


</details>

## 6. 🟡 After `ptr::read(&s)` with a `String` both values were destroyed. What is it?

- A) a leak
- B) a double free
- C) a race
- D) normal

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Memory is allocated but empty. How to put a `String` there?

- A) `*p = s`
- B) `p.write(s)`
- C) `p.read()`
- D) `p.drop_in_place()`

<details>
<summary>Answer</summary>


**B.** An assignment would destroy the "old" value that does not exist. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `assume_init` check?

- A) that all bytes are written
- B) the alignment
- C) nothing
- D) the type

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 `Box::from_raw` was forgotten after `into_raw`. Is it UB?

<details>
<summary>Answer</summary>


No, a leak. It is bad, but the program is defined. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why `map_addr` instead of `as usize` and back?

<details>
<summary>Answer</summary>


It keeps provenance: the right of a pointer to its piece of memory. → [Expert](expert.en.md)


</details>

## 11. 🔴 What is **not** UB?

- A) a `bool` with the value 3
- B) a data race
- C) a memory leak
- D) a zero reference

<details>
<summary>Answer</summary>


**C.** → [Expert](expert.en.md)


</details>

## 12. 🔴 The check `is_null` stands after reading. Why may it be absent from the program?

<details>
<summary>Answer</summary>


The reading promised that the pointer is not zero, and the compiler removed the check. → [Expert](expert.en.md)


</details>
