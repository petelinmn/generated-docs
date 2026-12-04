---
title: "Quiz: Web with FastAPI"
lang: en
track: python
kind: module
doc: quiz
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-04
---

# Quiz: Web with FastAPI

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 In `@app.get("/items/{item_id}")` the function has parameters `item_id: int, q: str | None = None`. Where does `q` come from?

- A) From a header
- B) From the query string
- C) From the path
- D) From the body

<details><summary>Answer</summary>

**B.** A simple type not in the path → query.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What does FastAPI return for `GET /items/abc` if `item_id: int`?

- A) 404
- B) 200 with `item_id: "abc"`
- C) 422 with an error description
- D) 500

<details><summary>Answer</summary>

**C.** A validation error.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How do you avoid returning `password_hash` to the client?

- A) Delete the field in the DB
- B) `HTTPException`
- C) It is always done automatically
- D) A response model without that field

<details><summary>Answer</summary>

**D.** The response model filters fields.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Where is the application's interactive documentation?

- A) `/docs`
- B) `/swagger.json`
- C) `/api`
- D) It must be written by hand

<details><summary>Answer</summary>

**A.** And the schema — `/openapi.json`.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟢 How do you return 404 from a handler?

- A) `abort(404)`
- B) `raise HTTPException(status_code=404)`
- C) `return 404`
- D) `raise KeyError`

<details><summary>Answer</summary>

**B.** `abort` is Flask.
→ [Basic theory](basics.en.md)

</details>

## 6. 🟡 A handler calls the synchronous `requests` library. How do you declare it?

- A) It does not matter
- B) Only through `BackgroundTasks`
- C) `def` — it runs in a thread pool
- D) `async def` — it is faster

<details><summary>Answer</summary>

**C.** Blocking in `async def` stalls the loop.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Where do you close a DB session opened per request?

- A) Always in middleware
- B) In `__del__`
- C) It closes itself
- D) After `yield` in a dependency

<details><summary>Answer</summary>

**D.** A dependency with `yield`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How do you replace an external service in tests?

- A) `app.dependency_overrides`
- B) Change the route code
- C) Always `monkeypatch`
- D) There is no way

<details><summary>Answer</summary>

**A.** A dependency override.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 Why does `app.state.pool` not exist in a test?

- A) The lifespan runs after the response
- B) `TestClient` was created without `with`, so the lifespan did not run
- C) `state` only works in production
- D) An `async` test is needed

<details><summary>Answer</summary>

**B.** `with TestClient(app) as client:`.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🟡 What is `BackgroundTasks` suitable for?

- A) Scheduled jobs
- B) Distributed computation
- C) Short actions after the response
- D) Hour-long jobs with retries

<details><summary>Answer</summary>

**C.** The same process, no reliability.
→ [Advanced theory](advanced.en.md)

</details>

## 11. 🔴 The `/users/me` route is declared after `/users/{user_id}`. What does `GET /users/me` return?

- A) The `me` response
- B) A conflict error
- C) 404
- D) The `get_user` response with `user_id="me"`

<details><summary>Answer</summary>

**D.** Declaration order matters.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 The `settings` dependency is needed by the handler and by a nested dependency. How many times is it called per request?

- A) Once
- B) Twice
- C) Never
- D) It depends on `async`

<details><summary>Answer</summary>

**A.** The dependency cache within a request.
→ [Expert theory](expert.en.md)

</details>

## 13. 🔴 In PATCH, how do you distinguish "the field was not sent" from "null was sent"?

- A) There is no way
- B) `model_dump(exclude_unset=True)`
- C) `exclude_none=True`
- D) Check `is None`

<details><summary>Answer</summary>

**B.** `exclude_none` would drop an explicit null too.
→ [Expert theory](expert.en.md)

</details>
