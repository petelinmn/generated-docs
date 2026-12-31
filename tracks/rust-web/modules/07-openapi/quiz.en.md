---
title: "Quiz: 07 · OpenAPI"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 07-openapi
part: 2
tags: [rust, axum, openapi, api-design, documentation]
versions: "Rust 1.101, axum 0.8, utoipa 6.0, utoipa-axum 0.3"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · OpenAPI

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where do the fields of a schema come from with `ToSchema`?

- A) from the database
- B) from the Rust struct
- C) from the first request
- D) from `openapi.json`

<details>
<summary>Answer</summary>


**B.** The macro reads the definition of the type. → [Basics](basics.en.md)


</details>

## 2. 🟢 A handler returns 409, but the attribute lacks it. What does the compiler say?

<details>
<summary>Answer</summary>


Nothing: responses are not checked. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is `routes!` for?

<details>
<summary>Answer</summary>


It registers a route and its description together. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `Option<String>` look like in a schema?

<details>
<summary>Answer</summary>


The field is not in `required`, the type allows `null`. → [Basics](basics.en.md)


</details>

## 5. 🟢 When is the specification written first?

<details>
<summary>Answer</summary>


When the contract is agreed before development or has several implementations. → [Basics](basics.en.md)


</details>

## 6. 🟡 Does the server reject `quantity: 1000` with `maximum = 100` in the schema?

<details>
<summary>Answer</summary>


No, unless there is a separate validation. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Is it safe to add a mandatory field to a request?

<details>
<summary>Answer</summary>


No: old clients will not send it. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does a saved `openapi.json` give in review?

<details>
<summary>Answer</summary>


Contract changes are visible as a difference in the file. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Two structs `Item` of different modules got into the description. What is the threat?

<details>
<summary>Answer</summary>


One schema replaces the other. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why are large `u64` values given as strings?

<details>
<summary>Answer</summary>


JavaScript stores numbers exactly only up to 2⁵³. → [Expert](expert.en.md)


</details>
