---
title: "Quiz: 03 · Middleware"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# Quiz: 03 · Middleware

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a `from_fn` function get besides the request?

<details>
<summary>Answer</summary>


`Next`. → [Basics](basics.en.md)


</details>

## 2. 🟢 `.layer(a).layer(b)`: which is outer?

- A) `a`
- B) `b`
- C) the order is undefined
- D) both in parallel

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to not call the handler?

<details>
<summary>Answer</summary>


Return a response without `next.run`. → [Basics](basics.en.md)


</details>

## 4. 🟢 How does a handler get data from middleware?

<details>
<summary>Answer</summary>


`Extension`. → [Basics](basics.en.md)


</details>

## 5. 🟢 An unknown path with a check in `route_layer`?

<details>
<summary>Answer</summary>


404. → [Basics](basics.en.md)


</details>

## 6. 🟡 What happens to a handler on a timeout?

<details>
<summary>Answer</summary>


Its future is dropped. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What status does a body limit give?

<details>
<summary>Answer</summary>


413. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 What does a `Layer` implement?

<details>
<summary>Answer</summary>


Building a service from an inner one. → [Expert](expert.en.md)


</details>

## 9. 🔴 `route_layer` on an empty router?

<details>
<summary>Answer</summary>


A panic. → [Expert](expert.en.md)


</details>

## 10. 🔴 Can a `Router::layer` layer rewrite the path before route selection?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
