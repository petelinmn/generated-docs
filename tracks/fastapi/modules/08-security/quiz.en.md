---
title: "Quiz: 08 · Authentication and authorization"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Authentication and authorization

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does the signature of a JWT protect?

- A) the content from reading
- B) the content from changing
- C) a password from guessing
- D) the server from overload

<details>
<summary>Answer</summary>


**B.** Anyone can read a token. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is Argon2 slow?

<details>
<summary>Answer</summary>


To make guessing passwords after a leak expensive. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why verify a hash for an unknown name?

<details>
<summary>Answer</summary>


So that the response time does not give away existing names. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does a protected address return without a token?

<details>
<summary>Answer</summary>


`401`. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `exp` do?

<details>
<summary>Answer</summary>


Gives the moment after which the token is invalid. → [Basics](basics.en.md)


</details>

## 6. 🟡 A scope allows reading orders. Can someone else's be read?

<details>
<summary>Answer</summary>


A scope does not decide this; the code checks the owner. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does a repeated use of a refresh token say?

<details>
<summary>Answer</summary>


Two have a copy, perhaps it is stolen: the whole family is closed. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why `404` and not `403` for someone else's order?

<details>
<summary>Answer</summary>


In order not to confirm that the number exists. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 A provider's token is signed correctly but `aud` is foreign. Accept it?

<details>
<summary>Answer</summary>


No: it was issued to another service. → [Expert](expert.en.md)


</details>

## 10. 🔴 Anna's role was taken away. When does her JWT with the role stop working?

<details>
<summary>Answer</summary>


When it expires, if the role is not checked against the database. → [Expert](expert.en.md)


</details>
