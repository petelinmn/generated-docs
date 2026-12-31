---
title: "Quiz: 06 · Authentication and security"
lang: en
track: rust-web
kind: module
doc: quiz
slug: 06-authentication
part: 2
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# Quiz: 06 · Authentication and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to store a password?

- A) encrypted with the service key
- B) as a SHA-256 hash
- C) as a salted Argon2 hash
- D) in base64

<details>
<summary>Answer</summary>


**C.** A cipher is reversible if the key leaks, SHA-256 is too fast, base64 is no protection. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why do two hashes of one password differ?

<details>
<summary>Answer</summary>


Each has its own salt. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `HttpOnly` give?

<details>
<summary>Answer</summary>


JavaScript cannot read the cookie. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is the answer the same for a wrong name and a wrong password?

<details>
<summary>Answer</summary>


So as not to reveal existing names. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is handy about a `User` extractor?

<details>
<summary>Answer</summary>


The handler cannot be called without the check. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does a service check on getting a JWT?

<details>
<summary>Answer</summary>


The signature with a given algorithm, the expiry, the audience. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Ann is signed in but deletes a product without the right. Which code?

<details>
<summary>Answer</summary>


403. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 A request from a foreign site is forbidden by CORS. Does the GET run on the server?

<details>
<summary>Answer</summary>


Yes, the page just cannot read the answer. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why must an API key not be compared with `==`?

<details>
<summary>Answer</summary>


The comparison time gives away the matching part. → [Expert](expert.en.md)


</details>

## 10. 🔴 When may `X-Forwarded-For` be trusted?

<details>
<summary>Answer</summary>


When the request came from your own proxy. → [Expert](expert.en.md)


</details>
