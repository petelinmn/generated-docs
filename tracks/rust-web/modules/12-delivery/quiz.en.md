---
title: "Quiz: 12 · Performance and delivery"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Performance and delivery

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What builds a program for a server?

- A) `cargo run`
- B) `cargo build`
- C) `cargo build --release`
- D) `cargo check`

<details>
<summary>Answer</summary>


**C.** Without `--release` there are no optimizations, and `check` creates no file. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does p99 = 1.2 ms mean?

<details>
<summary>Answer</summary>


99% of requests took no more than 1.2 ms. → [Basics](basics.en.md)


</details>

## 3. 🟢 There are 1000 clients now, the throughput did not grow. What grows?

<details>
<summary>Answer</summary>


The latency. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why must the numbers of the experiment not be promised to a customer?

<details>
<summary>Answer</summary>


The generator shared the processor with the service, and the handler did not go to a database. → [Basics](basics.en.md)


</details>

## 5. 🟢 What did the `small` profile change the most?

<details>
<summary>Answer</summary>


The file size: twofold. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why is the file copied out of `target` in the same `RUN`?

<details>
<summary>Answer</summary>


`target` lies in the build cache and does not get into the layer. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A service in a container is not reachable from outside though it works. A frequent cause?

<details>
<summary>Answer</summary>


It listens on `127.0.0.1` instead of `0.0.0.0`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `--locked` guarantee?

<details>
<summary>Answer</summary>


A build with the versions from `Cargo.lock`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 How is an open generator more honest than a closed one?

<details>
<summary>Answer</summary>


It does not lower the rate when the service freezes. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is `panic = "abort"` bad for a service?

<details>
<summary>Answer</summary>


The panic of one request ends the process. → [Expert](expert.en.md)


</details>
