---
title: "Quiz: 03 · Middleware"
lang: en
track: go-web
kind: module
doc: quiz
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Quiz: 03 · Middleware

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The middleware signature:

- A) `func(http.ResponseWriter) error`
- B) `func(http.Handler) http.Handler`
- C) `func(*http.Request)`
- D) `func() http.Server`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `Chain(h, A, B)`: entry order?

<details>
<summary>Answer</summary>


A, B, handler. → [Basics](basics.en.md)


</details>

## 3. 🟢 The token is wrong. What does the middleware do?

- A) calls `next` and writes 401
- B) writes 401 and returns
- C) panics
- D) closes the server

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is a wrapper needed for the status?

<details>
<summary>Answer</summary>


`ResponseWriter` does not let you read the code written. → [Basics](basics.en.md)


</details>

## 5. 🟡 Which context key is right?

- A) `"user"`
- B) a value of an unexported type
- C) `1`
- D) `nil`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 `CrossOriginProtection` and a `POST` with `Sec-Fetch-Site: cross-site`:

<details>
<summary>Answer</summary>


403. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `StripPrefix` do?

<details>
<summary>Answer</summary>


Removes the prefix from the path before the nested handler. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 A type assertion of the wrapper to `http.Flusher`:

<details>
<summary>Answer</summary>


Fails if the wrapper does not implement `Flush`; `Unwrap` and `ResponseController` help. → [Expert](expert.en.md)


</details>

## 9. 🔴 A panic after part of the body was sent: what is safer?

<details>
<summary>Answer</summary>


`panic(http.ErrAbortHandler)` so the connection is dropped. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why does CORS come before authentication?

<details>
<summary>Answer</summary>


The preflight `OPTIONS` carries no credentials. → [Expert](expert.en.md)


</details>
