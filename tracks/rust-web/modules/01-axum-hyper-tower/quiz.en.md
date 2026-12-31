---
title: "Quiz: 01 · axum, hyper and Tower"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# Quiz: 01 · axum, hyper and Tower

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who parses the HTTP bytes?

<details>
<summary>Answer</summary>


hyper. → [Basics](basics.en.md)


</details>

## 2. 🟢 How is a path parameter written in axum 0.8?

- A) `:id`
- B) `{id}`
- C) `<id>`
- D) `*id`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `GET /products/abc` with `Path<u32>`?

<details>
<summary>Answer</summary>


400, the handler is not called. → [Basics](basics.en.md)


</details>

## 4. 🟢 `DELETE` on a path with only `get`?

<details>
<summary>Answer</summary>


405. → [Basics](basics.en.md)


</details>

## 5. 🟢 How to check the application without a port?

<details>
<summary>Answer</summary>


`oneshot`. → [Basics](basics.en.md)


</details>

## 6. 🟡 In what order do layers see the response?

<details>
<summary>Answer</summary>


The reverse of the request order. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which route serves `HEAD`?

<details>
<summary>Answer</summary>


`GET`. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Does `layer` affect a route added after it?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 9. 🔴 What does `{*path}` mean?

<details>
<summary>Answer</summary>


The whole rest of the path. → [Expert](expert.en.md)


</details>

## 10. 🔴 How many arguments may a handler have?

<details>
<summary>Answer</summary>


Up to 16. → [Expert](expert.en.md)


</details>
