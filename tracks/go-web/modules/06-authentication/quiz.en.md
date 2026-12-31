---
title: "Quiz: 06 · Authentication and security"
lang: en
track: go-web
kind: module
doc: quiz
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# Quiz: 06 · Authentication and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to hash passwords with?

- A) MD5
- B) SHA-256
- C) bcrypt or Argon2id
- D) base64

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Where is the session data?

<details>
<summary>Answer</summary>


On the server; the cookie holds only a token. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `HttpOnly` give?

<details>
<summary>Answer</summary>


The cookie is invisible to JavaScript. → [Basics](basics.en.md)


</details>

## 4. 🟢 What prevents swapping the role in a JWT?

<details>
<summary>Answer</summary>


The signature. → [Basics](basics.en.md)


</details>

## 5. 🟡 Which methods does `CrossOriginProtection` let through?

<details>
<summary>Answer</summary>


`GET`, `HEAD`, `OPTIONS`. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 Why `Vary: Origin`?

<details>
<summary>Answer</summary>


So that a cache tells responses apart. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A request without `Sec-Fetch-Site` and `Origin`:

<details>
<summary>Answer</summary>


Passes: it is not a browser. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Why fix the verification algorithm?

<details>
<summary>Answer</summary>


Against `none` and algorithm swapping. → [Expert](expert.en.md)


</details>

## 9. 🔴 Why compare with a dummy hash?

<details>
<summary>Answer</summary>


So that response time does not reveal names. → [Expert](expert.en.md)


</details>

## 10. 🔴 How are several signing keys told apart?

<details>
<summary>Answer</summary>


By the `kid` header. → [Expert](expert.en.md)


</details>
