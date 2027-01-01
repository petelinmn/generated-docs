---
title: "Quiz: 03 · wasm-bindgen"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 03-wasm-bindgen
part: 1
tags: [rust, webassembly, wasm-bindgen, interop, typescript]
versions: "Rust 1.101, wasm-bindgen 0.2.132"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · wasm-bindgen

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does `struct Cart` lie after `new Cart()` in JavaScript?

- A) in the heap of JavaScript
- B) in the memory of Rust, JavaScript has a number
- C) in both
- D) in JSON

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does an `Option<u32>` with `None` become?

- A) `null`
- B) `undefined`
- C) 0
- D) an exception

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to tell JavaScript about an input error?

<details>
<summary>Answer</summary>


Return a `Result<_, JsError>`: there is an exception `Error` on the other side. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is needed on a page before the first call?

- A) `free()`
- B) `await init()`
- C) `npm install`
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A message about different versions. What to do?

- A) edit the `.js`
- B) install `wasm-bindgen-cli` of the same version as the crate
- C) build without `release`
- D) delete the `.d.ts`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 A JavaScript function may throw. What to add to the import?

- A) `unsafe`
- B) `catch` and a `Result`
- C) `start`
- D) `skip`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Pass an object with a nested list. With what?

<details>
<summary>Answer</summary>


`serde-wasm-bindgen::from_value` into a structure with `Deserialize`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `free()` of a big cart was forgotten. What happens?

- A) an immediate leak forever
- B) the garbage collector frees it, but it is unknown when
- C) a panic
- D) nothing, the memory is in JavaScript

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Which target fits a page without a bundler?

- A) `bundler`
- B) `web`
- C) `nodejs`
- D) any

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Inside `update(&mut self, f)` the function `f` reads `cart.total`. What happens?

- A) it reads the old one
- B) an error "recursive use"
- C) a deadlock
- D) UB

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 What is a `JsValue` inside?

<details>
<summary>Answer</summary>


A number in a table of references to JavaScript objects. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why can `struct Page<T>` not be marked?

- A) it can
- B) WASM has no generics: a concrete type is needed
- C) nightly is needed
- D) because of `serde`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
