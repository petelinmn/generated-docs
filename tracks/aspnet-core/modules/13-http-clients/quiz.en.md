---
title: "Quiz: Outgoing HTTP calls"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 13-http-clients
part: 2
tags: [aspnet-core, http-client, resilience, ihttpclientfactory]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Outgoing HTTP calls

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Why `IHttpClientFactory`?

<details><summary>Answer</summary>

It reuses connections and renews handlers. → [Basics](basics.en.md)

</details>

## 2. 🟢 Will `GetAsync` throw on `404`?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 3. 🟢 What is a typed client?

<details><summary>Answer</summary>

A class that receives a configured `HttpClient` in its constructor. → [Basics](basics.en.md)

</details>

## 4. 🟡 What is a `DelegatingHandler` for?

<details><summary>Answer</summary>

Common logic for all outgoing requests of a client. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Which request is the most dangerous to retry?

- A) `GET`
- B) a `POST` that creates a payment
- C) `HEAD`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
builder.Services.AddSingleton<PriceCache>(); // PriceCache(CatalogClient client)
```

<details><summary>Answer</summary>

The singleton captured the typed client and its handler. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why pass a `CancellationToken` to an outgoing call?

<details><summary>Answer</summary>

Not to spend resources when the client has already gone. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is in the standard resilience handler?

<details><summary>Answer</summary>

A rate limiter, total timeout, retries, circuit breaker, attempt timeout. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Is the handler scope the same as the request scope?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 10. 🔴 Which exception does an `HttpClient` timeout give?

<details><summary>Answer</summary>

`TaskCanceledException` with an inner `TimeoutException`. → [Expert](expert.en.md)

</details>

## 11. 🔴 How long does a handler chain live by default?

<details><summary>Answer</summary>

2 minutes. → [Expert](expert.en.md)

</details>
