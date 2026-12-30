---
title: "Quiz: 01 · Inside net/http"
lang: en
track: go-web
kind: module
doc: quiz
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Quiz: 01 · Inside net/http

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What makes a type a handler?

- A) a `ServeHTTP` method
- B) a `Handle` method
- C) a `Handler` field
- D) registration in `DefaultServeMux`

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `GET /p/{id}` and `GET /p/new` are registered. `GET /p/new` goes to:

- A) the one declared first
- B) `/p/new`
- C) `/p/{id}`
- D) a panic

<details>
<summary>Answer</summary>


**B.** The specific pattern wins. → [Basics](basics.en.md)


</details>

## 3. 🟢 `POST` to a path that has `GET` only:

- A) 404
- B) 405 with an `Allow` header
- C) 200
- D) 500

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How to read `{id}`?

- A) `r.URL.Query().Get("id")`
- B) `r.PathValue("id")`
- C) `r.Form["id"]`
- D) `mux.Vars(r)`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 What matches the pattern `/{$}`?

- A) all paths
- B) `/` only
- C) paths with `$`
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 `/items/{id}` and `/{kind}/latest` with one method:

- A) the first wins
- B) registration panics
- C) the second wins
- D) both run

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `ListenAndServe` return after `Shutdown`?

- A) `nil`
- B) `http.ErrServerClosed`
- C) `context.Canceled`
- D) nothing, it blocks

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `w.Header().Set` after writing the body:

<details>
<summary>Answer</summary>


Has no effect: the headers have been sent. → [Expert](expert.en.md)


</details>

## 9. 🔴 A panic inside a handler:

- A) the process exits
- B) the connection is dropped, the server carries on
- C) the client gets 500 with a body
- D) the panic is ignored

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 10. 🔴 A panic in a goroutine started by a handler:

<details>
<summary>Answer</summary>


Brings the whole process down: the server's recovery works only in the handler goroutine. → [Expert](expert.en.md)


</details>
