---
title: "Quiz: 11 · Threads and limits"
lang: en
track: rust-wasm
kind: module
doc: quiz
slug: 11-threads-and-limits
part: 3
tags: [rust, webassembly, web-workers, shared-memory, threads]
versions: "Rust 1.101, Node.js 24"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Threads and limits

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `TcpStream::connect` in a browser. What happens?

- A) it does not build
- B) it builds and returns `Unsupported`
- C) it connects
- D) it hangs

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What replaces `std::time::Instant`?

<details>
<summary>Answer</summary>


`web_time::Instant`: it asks `performance.now()`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Computing of 400 ms was wrapped into an `async fn` without an `.await`. Does the page freeze?

- A) no
- B) yes
- C) only in Firefox
- D) only once

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What do a page and a Worker with one `.wasm` share?

- A) memory
- B) only the code, each has its own memory
- C) the DOM
- D) everything

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 Is a Worker needed for computing of 1 ms?

- A) yes
- B) no, messages cost more
- C) only in Chrome
- D) always

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 6. 🟡 Why are there more parts than workers?

<details>
<summary>Answer</summary>


Parts differ in weight: a free worker takes the next one, and nobody waits for a single one. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `SharedArrayBuffer` is not defined. What is missing?

- A) an HTTPS certificate
- B) the headers COOP and COEP
- C) Rust nightly
- D) a Worker

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Two threads do `load`, `add`, `store` on a common cell. What happens?

- A) a right answer
- B) some additions are lost
- C) a trap
- D) a deadlock

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 A Worker threw an exception, and a `Promise` waits forever. What was forgotten?

- A) `await`
- B) `onerror`
- C) `terminate`
- D) `id`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What runs `wasm32-wasip1-threads` today?

- A) Wasmtime with a flag
- B) modern Wasmtime does not support it any more
- C) a browser
- D) `cargo run`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 A server wrote a `usize` into a file, a browser reads nonsense. Why?

<details>
<summary>Answer</summary>


8 bytes against 4: a format needs a type of an exact size. → [Expert](expert.en.md)


</details>

## 12. 🔴 `par_iter` sped computing up, but the page freezes. What to do?

- A) more threads
- B) start the whole computing from a Worker
- C) `async`
- D) `sleep`

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>
