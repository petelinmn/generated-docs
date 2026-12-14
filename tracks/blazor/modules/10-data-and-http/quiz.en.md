---
title: "Quiz: data and HTTP"
lang: en
track: blazor
kind: module
doc: quiz
slug: 10-data-and-http
part: 2
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: data and HTTP

🌐 [Русский](quiz.ru.md) · **English**

> 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md)

## 1. 🟢 How do you tell "loading" from "empty"?

<details><summary>Answer</summary>

`null` versus an empty collection. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where do you cancel a request when leaving a page?

<details><summary>Answer</summary>

In `Dispose`. → [Basics](basics.en.md)

</details>

## 3. 🟢 What do you do with a 404 for a record?

<details><summary>Answer</summary>

Treat it as "not found", not as a failure. → [Basics](basics.en.md)

</details>

## 4. 🟡 What is `[StreamRendering]` good for?

<details><summary>Answer</summary>

The page appears at once, the data is filled in later. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Does it need interactivity?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 A search shows the result of the previous query. Why?

<details><summary>Answer</summary>

The old request is not cancelled. → [Advanced](advanced.en.md)

</details>

## 7. 🔴 "A second operation was started on this context". The cause?

<details><summary>Answer</summary>

One `DbContext` per circuit. → [Expert](expert.en.md)

</details>

## 8. 🔴 Can you configure a client certificate in an `HttpClient` handler in WebAssembly?

<details><summary>Answer</summary>

No: the browser performs requests. → [Expert](expert.en.md)

</details>

## 9. 🔴 Should a server component call its own API over HTTP?

<details><summary>Answer</summary>

No, call the service. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: design data access for an Auto component.

<details><summary>Key points of a good answer</summary>

- An interface in a shared project.
- The server implementation reads the database, the client one calls the API.
- Both are registered, responses are persisted through prerendering.

</details>
