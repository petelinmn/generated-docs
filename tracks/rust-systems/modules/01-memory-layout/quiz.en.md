---
title: "Quiz: 01 · Memory and layout"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 01-memory-layout
part: 1
tags: [rust, memory-layout, alignment, repr, stack-and-heap]
versions: "Rust 1.101"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · Memory and layout

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does the text of `String::from("sencha")` lie?

- A) on the stack
- B) in the heap
- C) in a register
- D) in the program file

<details>
<summary>Answer</summary>


**B.** On the stack there are only the address, length and capacity. → [Basics](basics.en.md)


</details>

## 2. 🟢 How many bytes are copied when a `String` of 1 MB is passed to a function by value?

- A) 1 MB
- B) 24
- C) 8
- D) 0

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why are there empty bytes between fields?

<details>
<summary>Answer</summary>


For every field to lie at an address that is a multiple of its alignment. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `#[repr(C)]` do?

- A) speeds up
- B) keeps the order of fields
- C) removes padding
- D) puts into the heap

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 `struct R { a: u8, b: u32 }`. The size?

- A) 5
- B) 8
- C) 6
- D) 16

<details>
<summary>Answer</summary>


**B.** 4 + 1 and three empty. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does `Option<&u8>` take as much as `&u8`?

<details>
<summary>Answer</summary>


A reference is never zero, and zero means `None`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `&[u64]` consist of?

- A) an address
- B) an address and a length
- C) an address, a length, a capacity
- D) all elements

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to write a `u32` to a file reliably?

- A) `transmute`
- B) `to_le_bytes`
- C) `format!`
- D) through a pointer

<details>
<summary>Answer</summary>


**B.** The byte order does not depend on the processor. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 An enum: variants of 8 bytes and one of 1000. What to do?

<details>
<summary>Answer</summary>


Move the big one into a `Box`: the biggest variant defines the size of an enum. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why is a reference to a field of a `packed` structure forbidden?

<details>
<summary>Answer</summary>


A reference has to be aligned, and the field may lie at any address. → [Expert](expert.en.md)


</details>

## 11. 🔴 Two threads change neighbouring counters, and the program is twice as slow. Why?

- A) a lock
- B) one cache line for both
- C) lack of memory
- D) an overflow

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 May the memory of a structure with padding be sent over the network?

<details>
<summary>Answer</summary>


No: reading padding is undefined behaviour and a leak of someone's bytes. → [Expert](expert.en.md)


</details>
