---
title: "Quiz: 02 · Extractors and responses"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# Quiz: 02 · Extractors and responses

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does `Query` read from?

<details>
<summary>Answer</summary>


The query string. → [Basics](basics.en.md)


</details>

## 2. 🟢 Valid JSON lacking a required field. Status?

- A) 400
- B) 415
- C) 422
- D) 500

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 JSON without `content-type`?

<details>
<summary>Answer</summary>


415. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to return a status with a header and a body?

<details>
<summary>Answer</summary>


As a tuple. → [Basics](basics.en.md)


</details>

## 5. 🟢 Which trait does a header extractor implement?

<details>
<summary>Answer</summary>


`FromRequestParts`. → [Basics](basics.en.md)


</details>

## 6. 🟡 Where is `Json` among the arguments?

<details>
<summary>Answer</summary>


Last. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The default body limit?

<details>
<summary>Answer</summary>


2 MB. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 What happens to extra JSON fields?

<details>
<summary>Answer</summary>


They are skipped. → [Expert](expert.en.md)


</details>

## 9. 🔴 The status for a missing `Extension`?

<details>
<summary>Answer</summary>


500. → [Expert](expert.en.md)


</details>

## 10. 🔴 Can any extractor be wrapped in `Option`?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
