---
title: "Quiz: 04 · Web APIs"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 04-web-apis
part: 1
tags: [rust, webassembly, web-sys, dom, promises]
versions: "Rust 1.101, web-sys 0.3.109"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Web APIs

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The compiler does not find `web_sys::Storage`. Why?

- A) a browser does not have it
- B) it is not turned on in `features`
- C) nightly is needed
- D) `unsafe` is needed

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `dyn_into::<HtmlInputElement>()` do?

- A) creates a field
- B) checks that the element is an input field
- C) changes the type in the HTML
- D) copies the element

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What happens without `forget()` in the example?

<details>
<summary>Answer</summary>


The `Closure` is dropped at the end of the function, and an event gives an exception. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to show a name entered by a user?

- A) `set_inner_html`
- B) `set_text_content`
- C) `eval`
- D) `document.write`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Does Rust speed up accesses to the DOM?

- A) yes, tens of times
- B) no, they go through JavaScript
- C) only with SIMD
- D) only in a Worker

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 `fetch` returned 404. What does `JsFuture` get?

- A) an error
- B) an ordinary `Response`, `ok()` = `false`
- C) `None`
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why one handler for the whole list?

<details>
<summary>Answer</summary>


Buttons appear and disappear, and the parent is constant: no need to create and free closures. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A `borrow_mut()` is held during an `.await`. What is the danger?

- A) none
- B) another event tries to take the cell, a panic
- C) a leak
- D) does not build

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What to start asynchronous work with from an ordinary handler?

- A) `block_on`
- B) `spawn_local`
- C) `thread::spawn`
- D) `tokio::spawn`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 How to stop an animation and leave no garbage?

<details>
<summary>Answer</summary>


Do not ask for the next frame and break the ring: take the `Closure` out of the cell. → [Expert](expert.en.md)


</details>

## 11. 🔴 `button.click()` was called inside a `click` handler. What happens?

- A) the second call gets into a queue
- B) "closure invoked recursively"
- C) nothing
- D) an endless loop

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 12. 🔴 `web_sys::window()` returned `None`. Where does the code run?

<details>
<summary>Answer</summary>


Outside a page: in a Web Worker or Node.js. → [Expert](expert.en.md)


</details>
