---
title: "Quiz: 09 · Size and speed"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 09-size-and-performance
part: 3
tags: [rust, webassembly, performance, binary-size, simd]
versions: "Rust 1.101, Binaryen 134"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Size and speed

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to do first if a `.wasm` is big?

- A) rewrite in C
- B) look at what takes space
- C) remove the tests
- D) turn SIMD on

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Which size matters to a buyer?

- A) of the folder `target`
- B) of the compressed file
- C) of the sources
- D) of a debug build

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why `lto = true`?

<details>
<summary>Answer</summary>


All crates are optimised together, and extras between them are removed. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why did a function of one line give 50 KB?

- A) a bad compiler
- B) `format!` and printing of fractions, the allocator
- C) because of `wasm-bindgen.js`
- D) because of the name

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Why did `panic = "abort"` give nothing?

- A) a mistake in the notation
- B) it is already on for this target
- C) nightly is needed
- D) it is only for Windows

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What is faster: a million calls of `add` or one `sum`?

- A) a million
- B) one
- C) the same
- D) depends on the colour

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where does Rust win most noticeably?

- A) changing text on a page
- B) a 64-bit hash
- C) adding a thousand numbers
- D) `JSON.parse`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The same array is computed a hundred times. How to remove the copies?

<details>
<summary>Answer</summary>


Keep it in a structure on the side of Rust. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A file with SIMD was opened in an old browser. What happens?

- A) slow work
- B) the file does not load
- C) a wrong answer
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why did the first measurement show bad speed?

<details>
<summary>Answer</summary>


Quick draft compilation was working, optimised code appears later. → [Expert](expert.en.md)


</details>

## 11. 🔴 Memory grew to 500 MB and is not needed any more. How to get it back?

- A) `drop`
- B) terminate the Worker or create the instance anew
- C) `memory.shrink`
- D) `gc()`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 In what order are the tools run?

- A) `wasm-opt`, then `wasm-bindgen`
- B) `wasm-bindgen`, then `wasm-opt`
- C) no matter
- D) only one

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
