---
title: "Quiz: 07 · Contract and OpenAPI"
lang: en
track: go-web
kind: module
doc: quiz
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Contract and OpenAPI

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 An operation was added to the contract, the code was created again, the handler was not written. What happens?

- A) the server answers 404
- B) the server answers 501
- C) the program does not build
- D) the operation returns an empty answer

<details>
<summary>Answer</summary>


**C.** The type does not implement the server interface. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is the source of truth in this approach?

<details>
<summary>Answer</summary>


The specification file. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is `Origin` a pointer?

<details>
<summary>Answer</summary>


The field is optional: `nil` means it was not sent. → [Basics](basics.en.md)


</details>

## 4. 🟢 Where does the method name `ListTeas` come from?

<details>
<summary>Answer</summary>


From `operationId`. → [Basics](basics.en.md)


</details>

## 5. 🟢 May a typo in `api.gen.go` be fixed?

<details>
<summary>Answer</summary>


No: the next generation returns it. Change the YAML. → [Basics](basics.en.md)


</details>

## 6. 🟡 The YAML says `minimum: 1`, but the server accepted `-5`. Why?

<details>
<summary>Answer</summary>


The generator does not check constraints; middleware is needed. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which change breaks old clients: a new required field in a request or in an answer?

<details>
<summary>Answer</summary>


In a request: an old client does not send it. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How do you catch forgotten generation in CI?

<details>
<summary>Answer</summary>


`go generate` and `git diff --exit-code`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 `Tea` includes `NewTea` with `additionalProperties: false` through `allOf`. What is the danger?

<details>
<summary>Answer</summary>


A strict check rejects the field `id`: the first schema does not know it. → [Expert](expert.en.md)


</details>

## 10. 🔴 How does a strict handler learn the user?

<details>
<summary>Answer</summary>


From the `context` where middleware has put it. → [Expert](expert.en.md)


</details>
