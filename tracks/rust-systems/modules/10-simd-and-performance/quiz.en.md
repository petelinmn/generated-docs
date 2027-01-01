---
title: "Quiz: 10 · SIMD and performance"
lang: en
track: rust-systems
kind: module
doc: quiz
slug: 10-simd-and-performance
part: 3
tags: [rust, simd, performance, cache, vectorization]
versions: "Rust 1.101, x86-64"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · SIMD and performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why `black_box` in a measurement?

- A) it speeds up
- B) it keeps the compiler from throwing the work away
- C) it warms the cache
- D) it counts cycles

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The size of a cache line on x86-64?

- A) 8 bytes
- B) 64 bytes
- C) 4 KB
- D) 32 KB

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is walking a table by columns slower?

<details>
<summary>Answer</summary>


Cells next to each other in a column lie in different cache lines. → [Basics](basics.en.md)


</details>

## 4. 🟢 The sum of one field of a million big structures is needed. What is faster?

- A) AoS
- B) SoA
- C) `LinkedList`
- D) `HashMap`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why take the best of the runs and not the average?

<details>
<summary>Answer</summary>


Interference only adds time: the best is closer to the real one. → [Basics](basics.en.md)


</details>

## 6. 🟡 What hinders vectorising a sum of `f32`?

- A) there are no such instructions
- B) the order of additions changes rounding
- C) the size
- D) alignment

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Advice: "replace indexes with `get_unchecked`". What to answer?

<details>
<summary>Answer</summary>


Measure first: the compiler often removes checks itself. Then iterators and slices, `unsafe` last. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is a loop with an `if` faster on sorted data?

- A) fewer comparisons
- B) the branch is predictable
- C) less data
- D) SIMD works

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is dangerous about `target-cpu=native` in a program for distribution?

- A) nothing
- B) "illegal instruction" on another processor
- C) a bigger file
- D) a slow build

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Where to check `is_x86_feature_detected!`?

- A) at every element
- B) once before the loop
- C) at build time
- D) nowhere

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A place takes 10% of the time. It was made infinitely fast. How much faster is the program?

<details>
<summary>Answer</summary>


1 / 0.9 ≈ 1.11 times, by 11%. → [Expert](expert.en.md)


</details>

## 12. 🔴 `perf stat` showed 0.4 instructions per cycle and many misses. What will help?

- A) SIMD
- B) another layout of data
- C) `inline(always)`
- D) `panic = "abort"`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
