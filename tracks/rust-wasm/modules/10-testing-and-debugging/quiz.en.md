---
title: "Quiz: 10 · Testing and debugging"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 10-testing-and-debugging
part: 3
tags: [rust, webassembly, testing, debugging, wasm-bindgen-test]
versions: "Rust 1.101, wasm-bindgen-test 0.3.82"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · Testing and debugging

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to check a discount rule?

- A) in a browser
- B) with an ordinary `cargo test`
- C) only by hand
- D) in Playwright

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How to check that an error became an exception?

<details>
<summary>Answer</summary>


With a `#[wasm_bindgen_test]` test in Node.js. → [Basics](basics.en.md)


</details>

## 3. 🟢 A test creates an element, and `window()` returned `None`. What was forgotten?

- A) `async`
- B) `run_in_browser`
- C) `unwrap`
- D) `rlib`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Tests in `tests/` do not see the crate. Why?

- A) `pub(crate)` is needed
- B) there is no `rlib` in `crate-type`
- C) nightly is needed
- D) there is no `main`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 How many discount tests to make through the page?

- A) all
- B) one or two, the others in the core
- C) none ever
- D) half

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 The console has only "RuntimeError: unreachable". What to add?

- A) `try`
- B) `console_error_panic_hook::set_once()`
- C) `debugger`
- D) `opt-level = 0`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 After a panic a call returned a right answer. Can one go on?

<details>
<summary>Answer</summary>


No: destructors did not run, the state could have stayed in the middle of a change. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to read reports from a site where names are removed?

- A) impossible
- B) keep a file with debug data of the same build
- C) ask the buyer
- D) by the size

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A test sometimes fails because of `setTimeout`. What to do?

- A) make the pause longer
- B) wait for an event or a `Promise`
- C) delete the test
- D) run three times

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Ordinary tests pass, on the site the sum is wrong with big numbers. The first guess?

<details>
<summary>Answer</summary>


`usize` in WASM is 32-bit. → [Expert](expert.en.md)


</details>

## 11. 🔴 `addr2line` showed an empty line of code. Why?

- A) a mistake of the program
- B) the file is not the one on the site
- C) no rights
- D) Linux is needed

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 How to learn before a release that a file uses SIMD?

<details>
<summary>Answer</summary>


`wasm-tools validate --features=-simd`: the check does not pass. → [Expert](expert.en.md)


</details>
