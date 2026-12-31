---
title: "Quiz: 05 · Errors and middleware"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 05 · Errors and middleware

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Not enough goods. Which status fits?

- A) 200
- B) 409
- C) 500
- D) 301

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `call_next` do?

<details>
<summary>Answer</summary>


Passes the request on and returns the response. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which middleware meets the request first?

<details>
<summary>Answer</summary>


The one declared last. → [Basics](basics.en.md)


</details>

## 4. 🟢 The foreign origin in the example got 200. Will its script read the response?

<details>
<summary>Answer</summary>


No: there is no permission header. → [Basics](basics.en.md)


</details>

## 5. 🟡 How to catch the 404 of a missing route?

<details>
<summary>Answer</summary>


A handler for the Starlette `HTTPException`. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What to return on a `RuntimeError`?

<details>
<summary>Answer</summary>


500 without details. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Does a 500 from an unexpected error get user middleware headers?

<details>
<summary>Answer</summary>


No: the outer service layer builds the response. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `HTTPException` in middleware:

<details>
<summary>Answer</summary>


The handlers will not catch it; return a response. → [Expert](expert.en.md)


</details>

## 9. 🔴 How is `BaseHTTPMiddleware` limited?

<details>
<summary>Answer</summary>


`contextvars` changes from the handler do not propagate upwards. → [Expert](expert.en.md)


</details>

## 10. 🔴 Is limiting the body by `Content-Length` reliable?

<details>
<summary>Answer</summary>


No: the header may be absent. → [Expert](expert.en.md)


</details>
