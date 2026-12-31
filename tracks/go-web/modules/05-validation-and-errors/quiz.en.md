---
title: "Quiz: 05 · Validation and errors"
lang: en
track: go-web
kind: module
doc: quiz
slug: 05-validation-and-errors
part: 2
tags: [golang, validation, error-handling, problem-details, json]
versions: "Go 1.27; validator 10.30"
status: draft
updated: 2026-12-31
---

# Quiz: 05 · Validation and errors

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The body is truncated JSON. Status?

<details>
<summary>Answer</summary>


400. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `DisallowUnknownFields` catch?

<details>
<summary>Answer</summary>


Extra and misspelled fields. → [Basics](basics.en.md)


</details>

## 3. 🟢 What to return on an unknown error?

- A) `err.Error()`
- B) 500 with a general text, details to the log
- C) 200 with an `error` field
- D) drop the connection

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How to count the length of a name?

<details>
<summary>Answer</summary>


`utf8.RuneCountInString`. → [Basics](basics.en.md)


</details>

## 5. 🟡 What does `dive` do?

<details>
<summary>Answer</summary>


Checks slice elements. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 How to get JSON field names in errors?

<details>
<summary>Answer</summary>


`RegisterTagNameFunc`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Where to check the stock?

<details>
<summary>Answer</summary>


In the domain and the database. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `{"price":null}` into an `*int` field:

<details>
<summary>Answer</summary>


`nil`, as with absence. → [Expert](expert.en.md)


</details>

## 9. 🔴 Does `{"NAME":"x"}` fill the `Name` field?

<details>
<summary>Answer</summary>


Yes. → [Expert](expert.en.md)


</details>

## 10. 🔴 `required` on an `int` and the value 0:

<details>
<summary>Answer</summary>


An error. → [Expert](expert.en.md)


</details>
