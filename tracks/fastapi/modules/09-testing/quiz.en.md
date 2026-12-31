---
title: "Quiz: 09 · Testing"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [fastapi, testing, pytest, test-client, async-testing]
versions: "FastAPI 0.170, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to replace the current user in a test?

- A) change the handler
- B) `app.dependency_overrides`
- C) with an environment variable
- D) with a separate application

<details>
<summary>Answer</summary>


**B.** The application stays the same. → [Basics](basics.en.md)


</details>

## 2. 🟢 Does `lifespan` run for `TestClient(app)` without `with`?

<details>
<summary>Answer</summary>


No. → [Basics](basics.en.md)


</details>

## 3. 🟢 Who returned `422` for `count = 0`?

<details>
<summary>Answer</summary>


The Pydantic schema; the handler was not called. → [Basics](basics.en.md)


</details>

## 4. 🟢 What to check besides the status of a refusal?

<details>
<summary>Answer</summary>


That the stock and letters did not change. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why are replacements cleared?

<details>
<summary>Answer</summary>


The application is one for all tests, the next ones would get the replacements. → [Basics](basics.en.md)


</details>

## 6. 🟡 The handler called `commit()`. Why did the data disappear anyway?

<details>
<summary>Answer</summary>


It finished a savepoint inside the outer transaction, and that was rolled back. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `MockTransport` do?

<details>
<summary>Answer</summary>


Answers instead of an external service, without a network. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Does `ASGITransport` run `lifespan`?

<details>
<summary>Answer</summary>


No, `asgi-lifespan` or replacing the resources is needed. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The replacement `lambda name: ...` gives a `422`. Why?

<details>
<summary>Answer</summary>


FastAPI considers `name` a required request parameter. → [Expert](expert.en.md)


</details>

## 10. 🔴 How to notice a removed address if its test was removed too?

<details>
<summary>Answer</summary>


Compare the OpenAPI schema with the last release. → [Expert](expert.en.md)


</details>
