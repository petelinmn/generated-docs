---
title: "Quiz: 01 · The first API"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 01 · The first API

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What accepts network connections?

- A) FastAPI
- B) Uvicorn
- C) Pydantic
- D) `TestClient`

<details>
<summary>Answer</summary>


**B.** FastAPI is the application the server calls. → [Basics](basics.en.md)


</details>

## 2. 🟢 `GET /products/abc` with `product_id: int`:

- A) 404
- B) 422
- C) 500
- D) the function receives a string

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 The path exists, the method does not:

- A) 404
- B) 405
- C) 403
- D) 501

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 The parameter `name: str` is not in the path. Where does it come from?

- A) the body
- B) the query string
- C) a header
- D) an environment variable

<details>
<summary>Answer</summary>


**B.** Simple types outside the path are query parameters. → [Basics](basics.en.md)


</details>

## 5. 🟡 `/users/{user_id}` is declared before `/users/me`. What runs on `GET /users/me`?

- A) `/users/me`
- B) `/users/{user_id}` with `user_id="me"`
- C) both
- D) an error at startup

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 `HEAD` on a route declared with `app.get`:

- A) 200
- B) 405
- C) 404
- D) 301

<details>
<summary>Answer</summary>


**A.** The `GET` handler answers `HEAD` too. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `include_in_schema=False` do?

- A) forbids access
- B) hides the route from OpenAPI
- C) removes the route
- D) turns off parameter validation

<details>
<summary>Answer</summary>


**B.** The route works and, without authentication, is open to everyone. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Where does a `def` handler (without `async`) run?

- A) in the event loop
- B) in a thread pool
- C) in a separate process
- D) in the client

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 9. 🔴 Two `GET /price` handlers. The answer comes from:

- A) the first
- B) the second
- C) both in turn
- D) 500

<details>
<summary>Answer</summary>


**A.** → [Expert](expert.en.md)


</details>

## 10. 🔴 What does `Decimal("9.90")` become in a response without a model?

<details>
<summary>Answer</summary>


The number `9.9`: the client reads it as a `float`. → [Expert](expert.en.md)


</details>
