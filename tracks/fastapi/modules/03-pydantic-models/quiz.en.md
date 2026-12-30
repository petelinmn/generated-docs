---
title: "Quiz: 03 · Models and responses"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 03-pydantic-models
part: 1
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 03 · Models and responses

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `response_model` do?

- A) validates input
- B) filters and validates the response
- C) sets the path
- D) encrypts the body

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The code for a second registration with the same email:

- A) 200
- B) 404
- C) 409
- D) 500

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to return 404?

- A) `return 404`
- B) `raise HTTPException(404)`
- C) `return HTTPException(404)`
- D) `print(404)`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 The function returned data that do not fit the response model. The client gets:

- A) 422
- B) 500
- C) 200 with the data
- D) 404

<details>
<summary>Answer</summary>


**B.** It is a server error. → [Basics](basics.en.md)


</details>

## 5. 🟡 What tells that a field was not sent?

- A) `exclude_none`
- B) `exclude_unset`
- C) `by_alias`
- D) `strict`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What is `responses={404: {"model": Error}}` for?

- A) to return 404 automatically
- B) to describe that status in the schema
- C) to catch the exception
- D) it is required for `HTTPException`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is true about `model_copy(update=…)`?

- A) it validates the new values
- B) it does not validate
- C) it changes the original object
- D) it works with `dict` only

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `JSONResponse(record)` is returned with `response_model=UserOut`. What is in the response?

<details>
<summary>Answer</summary>


The whole record: a response object is sent as is. → [Expert](expert.en.md)


</details>

## 9. 🔴 Annotation `-> UserOut`, a `UserInDB(UserOut)` with `password_hash` is returned:

- A) the field gets into the response
- B) the field is filtered out
- C) 500
- D) 422

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 10. 🔴 What is `from_attributes=True` for?

<details>
<summary>Answer</summary>


So that the model reads object attributes, for example from an ORM. → [Expert](expert.en.md)


</details>
