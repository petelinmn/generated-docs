---
title: "Quiz: 05 · UI frameworks"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 05-frameworks
part: 2
tags: [rust, webassembly, leptos, ui, signals]
versions: "Rust 1.101, Leptos 0.8"
status: draft
updated: 2027-01-01
---

# Quiz: 05 · UI frameworks

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many times is the function `Counter` called after three clicks?

- A) once
- B) three
- C) four
- D) depends on the browser

<details>
<summary>Answer</summary>


**A.** Only closures update. → [Basics](basics.en.md)


</details>

## 2. 🟢 The text does not change: `<p>{count.get() * 450}</p>`. What to fix?

<details>
<summary>Answer</summary>


Give a closure: `{move || count.get() * 450}`. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is the best key for a cart row?

- A) the number in the list
- B) the code of the goods
- C) a random number
- D) the price

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Two places read the total. What to count it with?

- A) an `Effect`
- B) a `Memo`
- C) a global variable
- D) twice by hand

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Who frees the handler `on:click`?

- A) nobody
- B) Leptos together with the component
- C) `forget` is needed
- D) the garbage collector

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 What does a `LocalResource` do when a signal read inside changes?

- A) nothing
- B) starts loading again
- C) an error
- D) reloads the page

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where should `check` lie so that the server uses it too?

<details>
<summary>Answer</summary>


In a separate crate without dependences on the browser. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A form is checked in the browser. Is a check on the server needed?

- A) no
- B) yes, a request can be sent bypassing the page
- C) only for JavaScript
- D) only without HTTPS

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Why `into_any()`?

- A) for speed
- B) the branches of `match` have different types
- C) for the network
- D) to hide an error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Two signals were changed in one handler. How many times does an effect reading both run?

- A) 0
- B) 1
- C) 2
- D) 3

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A `Memo` computed the same number. What about the readers?

<details>
<summary>Answer</summary>


They are not woken. → [Expert](expert.en.md)


</details>

## 12. 🔴 After hydration the page behaves strangely, the HTML has the current time. Why?

<details>
<summary>Answer</summary>


The server and the browser drew different things, and the markup has to match. → [Expert](expert.en.md)


</details>
