---
title: "Quiz: 01 · The WebAssembly model"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 01-wasm-model
part: 1
tags: [rust, webassembly, linear-memory, wasm-imports, sandbox]
versions: "Rust 1.101, Node.js 24, wasm-tools 1.264"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · The WebAssembly model

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What can a module without imports do?

- A) read files
- B) only compute and change its memory
- C) send requests
- D) change the page

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How to pass an array to a WASM function?

- A) directly as an argument
- B) write it into memory, pass an address and a length
- C) through JSON
- D) impossible

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How does an instance differ from a module?

<details>
<summary>Answer</summary>


An instance has its own memory and state, a module is only code. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why `crate-type = ["cdylib"]`?

- A) for tests
- B) to get a `.wasm` file with exports
- C) for speed
- D) for strings

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `println!` print in the target `wasm32-unknown-unknown`?

- A) a line in the console
- B) nothing
- C) there is a panic
- D) does not build

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 A function returned the `u32` 3,000,000,000, and JavaScript sees −1294967296. How to fix it?

- A) `Math.abs`
- B) `>>> 0`
- C) `BigInt`
- D) return an `i32`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why did an old `Uint8Array` become empty?

<details>
<summary>Answer</summary>


The memory grew, and the former buffer is detached. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What about the instance after a panic?

- A) deleted
- B) alive, but the state might have been left spoiled
- C) restarted
- D) the memory is cleared

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 When does it turn out that a needed import was not given?

- A) at the first call
- B) when the instance is created
- C) never
- D) at build time

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does validation not catch?

- A) a wrong type on the stack
- B) a buffer overflow inside linear memory
- C) a call of a function that does not exist
- D) a wrong type of the result

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 What happens when address 0 is read?

<details>
<summary>Answer</summary>


Ordinary bytes: it is a part of linear memory, there is no trap. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why can an engine compile a file while it is being downloaded?

<details>
<summary>Answer</summary>


Sections go in order: types and declarations are known before the bodies of functions. → [Expert](expert.en.md)


</details>
