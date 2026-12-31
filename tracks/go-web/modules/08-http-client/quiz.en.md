---
title: "Quiz: 08 · HTTP client"
lang: en
track: go-web
kind: module
doc: quiz
slug: 08-http-client
part: 2
tags: [go, http-client, timeouts, retries, connection-pool, ssrf]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · HTTP client

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The supplier answered with the code 500. What does `client.Do` return?

- A) `nil` and an error
- B) an answer and `err == nil`
- C) an answer and an error
- D) a panic

<details>
<summary>Answer</summary>


**B.** An answer was received, your code checks the status. → [Basics](basics.en.md)


</details>

## 2. 🟢 How long does `http.Get` wait if the server is silent?

<details>
<summary>Answer</summary>


As long as it takes: there is no timeout. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why close the body of an answer?

<details>
<summary>Answer</summary>


To release the connection; one read to the end returns to the pool. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why must `Close` not be deferred before checking `err`?

<details>
<summary>Answer</summary>


On an error the answer is `nil`, and the call panics. → [Basics](basics.en.md)


</details>

## 5. 🟢 Where do you create an `http.Client`?

<details>
<summary>Answer</summary>


Once at the start. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why was a `POST` without a key not repeated?

<details>
<summary>Answer</summary>


The first request might have been done: a repeat creates a second order. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A hundred parallel calls to one API, connections are opened all the time. What do you change?

<details>
<summary>Answer</summary>


`MaxIdleConnsPerHost`: 2 by default. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Three services in a row repeat 4 times each. How many requests reach the last one?

<details>
<summary>Answer</summary>


Up to 64. Repeat at one level. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why is checking the name in an address not enough against SSRF?

<details>
<summary>Answer</summary>


DNS may return an internal IP, and a server may redirect inside. → [Expert](expert.en.md)


</details>

## 10. 🔴 A `POST` got 302. Which method does the next request have?

<details>
<summary>Answer</summary>


`GET` without a body; 307 and 308 keep the method. → [Expert](expert.en.md)


</details>
