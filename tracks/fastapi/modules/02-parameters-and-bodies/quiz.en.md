---
title: "Quiz: 02 · Parameters and request bodies"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 02 · Parameters and request bodies

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `def create(item: Item)` where `Item` is a model. Where does `item` come from?

- A) the query string
- B) the JSON body
- C) headers
- D) the path

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Which parameter is required?

- A) `q: str = "x"`
- B) `q: str | None = None`
- C) `q: str`
- D) `q: int = 0`

<details>
<summary>Answer</summary>


**C.** There is no default. → [Basics](basics.en.md)


</details>

## 3. 🟢 The argument `user_agent: str = Header()` reads the header:

- A) `user_agent`
- B) `User-Agent`
- C) `useragent`
- D) `X-User-Agent`

<details>
<summary>Answer</summary>


**B.** Underscores become hyphens. → [Basics](basics.en.md)


</details>

## 4. 🟢 Where should a token not be passed?

- A) in a header
- B) in a cookie
- C) in the query string
- D) in a `POST` body

<details>
<summary>Answer</summary>


**C.** Addresses are written to logs. → [Basics](basics.en.md)


</details>

## 5. 🟡 How to accept `?tag=a&tag=b`?

- A) `tag: str`
- B) `tag: Annotated[list[str], Query()]`
- C) `tag: list[str]`
- D) `tag: tuple`

<details>
<summary>Answer</summary>


**B.** Without `Query()` a list is expected in the body. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 A handler with `Form()`, the client sent JSON:

- A) it works
- B) 422
- C) 500
- D) always 415

<details>
<summary>Answer</summary>


**B.** The form fields are not found. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is true about `UploadFile`? (several answers)

- A) a large file goes to disk
- B) `filename` can be used as a path
- C) `content_type` is set by the client
- D) it is always fully in memory

<details>
<summary>Answer</summary>


**A, C.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 A model `qty: int` receives `{"qty": "5", "x": 1}` in the default mode:

<details>
<summary>Answer</summary>


It passes: `qty` becomes `5`, `x` is dropped. → [Expert](expert.en.md)


</details>

## 9. 🔴 `def f(tags: list[str] | None = None)` on `GET /f?tags=a`:

- A) `["a"]`
- B) `None`
- C) 422
- D) `"a"`

<details>
<summary>Answer</summary>


**B.** Without `Query()` the list is read from the body. → [Expert](expert.en.md)


</details>

## 10. 🔴 What does `extra="forbid"` do in a query parameter model?

<details>
<summary>Answer</summary>


An unknown parameter leads to 422 instead of being ignored. → [Expert](expert.en.md)


</details>
