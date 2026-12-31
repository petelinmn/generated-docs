---
title: "Quiz: 07 · Networking and I/O"
lang: en
track: rust-async
kind: module
doc: quiz
slug: 07-networking-and-io
part: 2
tags: [rust, tokio, tcp, framing, async-io]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Networking and I/O

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A client called `write_all` twice. How many times does `read` succeed on the server?

- A) exactly two
- B) one
- C) unknown in advance
- D) by the number of lines

<details>
<summary>Answer</summary>


**C.** TCP does not keep write boundaries. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why `spawn` for every connection?

<details>
<summary>Answer</summary>


A slow client does not delay the others. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `next_line` return after the connection is closed?

<details>
<summary>Answer</summary>


`Ok(None)`. → [Basics](basics.en.md)


</details>

## 4. 🟢 How is `write_all` safer than `write`?

<details>
<summary>Answer</summary>


It writes all the bytes, not as many as happened to fit. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `BufReader` do?

<details>
<summary>Answer</summary>


Collects bytes and gives whole lines. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `Ok(None)` from `decode` mean?

<details>
<summary>Answer</summary>


The frame has not arrived whole yet. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is a frame limited in length?

<details>
<summary>Answer</summary>


So that four foreign bytes do not make you allocate gigabytes. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Two tasks write to one socket. What is wrong?

<details>
<summary>Answer</summary>


Parts of messages get mixed; one task writes. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Has the data arrived if `write_all` returned `Ok`?

<details>
<summary>Answer</summary>


Unknown: it is in the kernel buffer. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is lost without `flush` of a `BufWriter`?

<details>
<summary>Answer</summary>


The unwritten rest of the buffer. → [Expert](expert.en.md)


</details>
