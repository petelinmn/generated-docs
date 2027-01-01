---
title: "Quiz: 07 · The component model"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 07-component-model
part: 2
tags: [rust, webassembly, wasm-components, wit, interop]
versions: "Rust 1.101, wit-bindgen 0.64, Wasmtime 52"
status: draft
updated: 2027-01-01
---

# Quiz: 07 · The component model

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does WIT describe?

- A) the code of functions
- B) functions and types at the border
- C) the size of memory
- D) rights

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `variant refusal { empty, too-many(u32) }` become in Rust?

<details>
<summary>Answer</summary>


`enum Refusal { Empty, TooMany(u32) }`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which target gives a component at once?

- A) `wasm32-unknown-unknown`
- B) `wasm32-wasip1`
- C) `wasm32-wasip2`
- D) `wasm64`

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How to learn the interface of someone else's `.wasm`?

- A) ask the author
- B) `wasm-tools component wit file`
- C) run it
- D) impossible

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 What is an import of a component?

- A) what it gives
- B) what it needs from others
- C) a list of crates
- D) a `.js` file

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 The checkout is started without a discount plugin. When is this discovered?

- A) at the first purchase
- B) at the start
- C) when building Rust
- D) never

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `Err(...)` become after `jco`?

- A) `null`
- B) an exception with a `payload`
- C) a string
- D) the code 1

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A field was added to `record line`. Is it compatible?

- A) yes
- B) no, a new major version of the package is needed
- C) only for Rust
- D) only at the end

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A function is called a million times with a string. What to advise?

<details>
<summary>Answer</summary>


Pass one list in one call: every string is copied. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 After `merge(ann, bob)` `ann.total()` was called. Why an error?

<details>
<summary>Answer</summary>


Ownership went into the component, the number does not work any more. → [Expert](expert.en.md)


</details>

## 11. 🔴 Does component A see the memory of component B?

- A) yes
- B) no, the runtime copies data
- C) only reading
- D) through a `resource`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 How to pass a tree of categories?

- A) as a recursive `record`
- B) as a list of nodes with the number of a parent or as a resource
- C) impossible
- D) as a pointer

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
