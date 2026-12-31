---
title: "Quiz: 12 · ASGI and FastAPI internals"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · ASGI and FastAPI internals

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which arguments does an ASGI application receive?

- A) `request`, `response`
- B) `scope`, `receive`, `send`
- C) `environ`, `start_response`
- D) `self`, `request`

<details>
<summary>Answer</summary>


**B.** Variant C is WSGI. → [Basics](basics.en.md)


</details>

## 2. 🟢 Which message starts a response?

<details>
<summary>Answer</summary>


`http.response.start` with a status and headers. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why does Uvicorn run both FastAPI and Django?

<details>
<summary>Answer</summary>


Both follow ASGI. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `more_body: True` mean?

<details>
<summary>Answer</summary>


The body did not come whole, another `receive` is needed. → [Basics](basics.en.md)


</details>

## 5. 🟢 Who turns `"7"` into a number?

<details>
<summary>Answer</summary>


Pydantic, by the annotation that FastAPI read. → [Basics](basics.en.md)


</details>

## 6. 🟡 When does FastAPI read the signature of a handler?

<details>
<summary>Answer</summary>


When the route is registered, once. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A parameter is a Pydantic model and is not in the path. Where is it taken from?

<details>
<summary>Answer</summary>


From the request body. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why does the documentation match the validation?

<details>
<summary>Answer</summary>


Both are built from one plan of parameters. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Middleware read the body, and the handler hung. Why?

<details>
<summary>Answer</summary>


It waits for `receive`, but the body is already given out; middleware must return it. → [Expert](expert.en.md)


</details>

## 10. 🔴 After your own decorator a handler demands the parameters `args` and `kwargs`. What is missing?

<details>
<summary>Answer</summary>


`functools.wraps`: without it the signature of the wrapper is visible. → [Expert](expert.en.md)


</details>
