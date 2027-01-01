---
title: "Quiz: 02 · The first module in a browser"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 02-first-module
part: 1
tags: [rust, webassembly, cdylib, browser, strings]
versions: "Rust 1.101, Node.js 24, Edge"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · The first module in a browser

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why can the page not be opened with a double click?

- A) the internet is needed
- B) `fetch` does not work with the `file://` scheme
- C) Rust is needed
- D) HTTPS is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Which type must the server give?

- A) `text/javascript`
- B) `application/octet-stream`
- C) `application/wasm`
- D) any

<details>
<summary>Answer</summary>


**C.** Otherwise `instantiateStreaming` refuses. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is the price computed in kopecks?

<details>
<summary>Answer</summary>


Integers are added exactly, fractions with an error of rounding. → [Basics](basics.en.md)


</details>

## 4. 🟢 The console says "expected magic word". What came?

- A) an old version
- B) not a WASM file, for example a 404 page
- C) an empty module
- D) a debug build

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 When may `total` be called?

- A) at once
- B) after `await instantiateStreaming`
- C) after a `click` event
- D) after `load`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What is dangerous about `name.length` when passing a string?

<details>
<summary>Answer</summary>


It counts UTF-16 units, and UTF-8 bytes are needed: Cyrillic gets cut. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Who frees the answer string in the example?

- A) the garbage collector
- B) JavaScript by calling `give`
- C) Rust at the next call
- D) nobody

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is the text of a panic not seen?

- A) there is none
- B) there is nowhere to print it: no imported function
- C) `release` removes it
- D) `unsafe` is needed

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A function with numbers takes hundreds of bytes, one with `format!` tens of kilobytes. Why?

<details>
<summary>Answer</summary>


Formatting, an allocator and a panic come with it. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 A strict CSP forbade WASM. What to add?

- A) `'unsafe-inline'`
- B) `'wasm-unsafe-eval'`
- C) `'unsafe-eval'` by all means
- D) `connect-src`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A tab holds 800 MB after one picture. Why?

<details>
<summary>Answer</summary>


Linear memory does not shrink while the instance is alive. → [Expert](expert.en.md)


</details>

## 12. 🔴 How to give one compiled module to five Workers?

- A) download five times
- B) send a `WebAssembly.Module` with `postMessage`
- C) impossible
- D) through `localStorage`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
