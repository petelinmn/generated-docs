---
title: "Quiz: 04 · chi, Gin and Echo"
lang: en
track: go-web
kind: module
doc: quiz
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# Quiz: 04 · chi, Gin and Echo

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which interface do all four implement?

<details>
<summary>Answer</summary>


`http.Handler`. → [Basics](basics.en.md)


</details>

## 2. 🟢 Where is the handler signature standard?

- A) Gin
- B) Echo
- C) chi
- D) nowhere

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `DELETE` on a `GET` route in `ServeMux`:

<details>
<summary>Answer</summary>


405. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to return an error to a client in Echo?

<details>
<summary>Answer</summary>


Return `error` from the handler. → [Basics](basics.en.md)


</details>

## 5. 🟡 How to plug a ready `http.Handler` into Gin?

<details>
<summary>Answer</summary>


`gin.WrapH`. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What does `HandleMethodNotAllowed` enable?

<details>
<summary>Answer</summary>


The 405 answer. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to check a migration did not change behaviour?

<details>
<summary>Answer</summary>


A method-path-status table test. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Why not use `gin.Context` in a goroutine after the response?

<details>
<summary>Answer</summary>


The pooled object is reused. → [Expert](expert.en.md)


</details>

## 9. 🔴 Why is the default `ClientIP` dangerous?

<details>
<summary>Answer</summary>


It trusts all proxies. → [Expert](expert.en.md)


</details>

## 10. 🔴 What does `ServeMux` do on a pattern conflict?

<details>
<summary>Answer</summary>


Panics at registration. → [Expert](expert.en.md)


</details>
