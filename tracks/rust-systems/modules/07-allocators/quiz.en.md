---
title: "Quiz: 07 · Allocators"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 07-allocators
part: 2
tags: [rust, allocator, memory-management, arena, performance]
versions: "Rust 1.101, bumpalo 3.20"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · Allocators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many allocations does `Vec::new()` make without a `push`?

- A) 0
- B) 1
- C) 4
- D) depends on the type

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why did 1000 `push` give only 9 allocations?

- A) the system decided so
- B) the capacity doubles
- C) the numbers are small
- D) because of `release`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `clear()` of a `String` do?

- A) returns memory
- B) sets the length to zero, memory stays
- C) creates a new string
- D) shrinks by half

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What to replace `format!` in a loop with?

<details>
<summary>Answer</summary>


`write!` into one buffer with `clear()` at the beginning. → [Basics](basics.en.md)


</details>

## 5. 🟢 One request grew a buffer to 50 MB. What to do?

- A) nothing
- B) `clear`
- C) `shrink_to`
- D) `drop` on every request

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 6. 🟡 Why does `add` of an arena require `T: Copy`?

<details>
<summary>Answer</summary>


Such values have no destructor, and an arena does not run it. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What happens to a `String` put through `arena.alloc`?

- A) it is freed at `reset`
- B) its memory in the heap leaks
- C) does not build
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Orders come and go one by one. What to take?

- A) an arena
- B) a pool with keys
- C) `Box::leak`
- D) `static`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why is there a version in a key?

- A) for sorting
- B) an old key must not show new contents
- C) for threads
- D) for alignment

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 After a `drop` of a big `HashMap` the memory taken did not fall. A leak?

<details>
<summary>Answer</summary>


Not necessarily: the allocator keeps pages in reserve. → [Expert](expert.en.md)


</details>

## 11. 🔴 May one rely on every `Box::new` calling `alloc`?

- A) yes
- B) no, the compiler may remove an allocation
- C) only in debug
- D) only with `System`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 The length of a body came from the network: 64 TB. What is right?

- A) `with_capacity`
- B) a limit of your own first, then `try_reserve`
- C) `vec![0; n]`
- D) rely on the system

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
