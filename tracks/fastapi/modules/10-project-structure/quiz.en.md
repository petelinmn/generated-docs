---
title: "Quiz: 10 · Application structure"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 10-project-structure
part: 2
tags: [fastapi, project-structure, configuration, api-router, layered-architecture]
versions: "FastAPI 0.170, pydantic-settings 2; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Application structure

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where to open database connections?

- A) at the import of a module
- B) in `lifespan`
- C) in every handler
- D) in the settings class

<details>
<summary>Answer</summary>


**B.** They are closed there too. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does the `prefix` of an `APIRouter` give?

<details>
<summary>Answer</summary>


A shared beginning of the addresses of the whole group. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why `payment_key` without a default value?

<details>
<summary>Answer</summary>


The application does not start without it, and the error is visible at once. → [Basics](basics.en.md)


</details>

## 4. 🟢 Who turns `OutOfStock` into a `409`?

<details>
<summary>Answer</summary>


The exception handler registered in `create_app`. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `print(settings)` show for a `SecretStr`?

<details>
<summary>Answer</summary>


Asterisks. → [Basics](basics.en.md)


</details>

## 6. 🟡 How to protect a whole group of addresses?

<details>
<summary>Answer</summary>


`dependencies=[...]` of the router or at `include_router`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 When is a layer superfluous?

<details>
<summary>Answer</summary>


When it only passes a call on. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Is a new version needed for an optional field?

<details>
<summary>Answer</summary>


No, it is a compatible change. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Does `FastAPI(dependencies=...)` act on an application under `mount`?

<details>
<summary>Answer</summary>


No, it needs its own protection. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why are migrations not run in `lifespan`?

<details>
<summary>Answer</summary>


It runs in every process, and the migrations would go simultaneously. → [Expert](expert.en.md)


</details>
