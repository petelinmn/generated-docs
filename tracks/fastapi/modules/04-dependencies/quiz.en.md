---
title: "Quiz: 04 · Dependency injection"
lang: en
track: fastapi
kind: module
doc: quiz
slug: 04-dependencies
part: 1
tags: [fastapi, dependency-injection, depends, yield-dependencies, testing]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 04 · Dependency injection

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is passed to `Depends`?

- A) the result of a function
- B) the function itself
- C) a string with its name
- D) a dictionary

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 When does the code after `yield` run?

<details>
<summary>Answer</summary>


After the handler; it is cleanup. → [Basics](basics.en.md)


</details>

## 3. 🟢 A dependency raised 401. Is the handler called?

<details>
<summary>Answer</summary>


No. → [Basics](basics.en.md)


</details>

## 4. 🟢 Are a dependency's parameters visible in OpenAPI?

<details>
<summary>Answer</summary>


Yes. → [Basics](basics.en.md)


</details>

## 5. 🟢 How to replace a dependency in a test?

<details>
<summary>Answer</summary>


`app.dependency_overrides`. → [Basics](basics.en.md)


</details>

## 6. 🟡 Two dependencies use `settings`. How many calls per request?

<details>
<summary>Answer</summary>


One. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `Depends()` with no argument do on a parameter of type `Limits`?

<details>
<summary>Answer</summary>


Creates `Limits` from request parameters. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How to protect all `/admin` routes?

<details>
<summary>Answer</summary>


`dependencies` on the router. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Which `scope` does a streaming response from a database need?

<details>
<summary>Answer</summary>


`request`: the resource must live while the body is written. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why can `require("admin")` not be overridden?

<details>
<summary>Answer</summary>


Each factory call is a new function object. → [Expert](expert.en.md)


</details>
