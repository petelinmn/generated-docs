---
title: "Quiz: 02 · Requests and responses"
lang: en
track: go-web
kind: module
doc: quiz
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Quiz: 02 · Requests and responses

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to read `?limit=5`?

- A) `r.PathValue("limit")`
- B) `r.URL.Query().Get("limit")`
- C) `r.Header.Get("limit")`
- D) `r.Body`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 The decoder got `{}` for a struct with a `quantity` field. What happens?

- A) an error
- B) the field stays zero
- C) a panic
- D) a 422 by itself

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `PostFormValue` read?

- A) the query string
- B) the form body only
- C) headers
- D) JSON

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 The code for "created":

<details>
<summary>Answer</summary>


201. → [Basics](basics.en.md)


</details>

## 5. 🟡 How to limit the request body?

- A) `ParseMultipartForm`
- B) `http.MaxBytesReader`
- C) `MaxHeaderBytes`
- D) `ReadHeaderTimeout`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What does `DisallowUnknownFields` do?

<details>
<summary>Answer</summary>


Makes an extra key in JSON an error. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why `Flush` in a streaming response?

<details>
<summary>Answer</summary>


To send accumulated data to the client without waiting for the handler to end. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `json.Marshal` of a `nil` slice gives:

- A) `[]`
- B) `null`
- C) an error
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 9. 🔴 The number `9007199254740993` in a `map[string]any`:

<details>
<summary>Answer</summary>


Becomes a `float64` and loses precision. → [Expert](expert.en.md)


</details>

## 10. 🔴 An `Encode` error after `WriteHeader(200)`:

<details>
<summary>Answer</summary>


The client already got 200; the status cannot be changed. → [Expert](expert.en.md)


</details>
