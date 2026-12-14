---
title: "Quiz: Performance and Native AOT"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Performance and Native AOT

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where do you start optimising?

<details><summary>Answer</summary>

With measurements. → [Basics](basics.en.md)

</details>

## 2. 🟢 Find the bug

```csharp
var data = repository.LoadAsync().Result;
```

<details><summary>Answer</summary>

A pool thread is blocked; `await` is needed. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does the compression middleware always add to a response (.NET 11)?

<details><summary>Answer</summary>

`Vary: Accept-Encoding`. → [Basics](basics.en.md)

</details>

## 4. 🟡 What is needed for a timeout to interrupt the work?

<details><summary>Answer</summary>

Passing a `CancellationToken` to the operations. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Which status fits an exceeded rate?

- A) `403`
- B) `429`
- C) `500`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Is `AddFixedWindowLimiter` shared by all clients?

<details><summary>Answer</summary>

Yes, without a partitioned policy. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `JsonSerializerContext` do?

<details><summary>Answer</summary>

Gives generated serialization metadata. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Is a limit shared by several instances of the application?

<details><summary>Answer</summary>

No, the built-in counters are local. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does the rate limiter return on rejection by default?

<details><summary>Answer</summary>

`503`. → [Expert](expert.en.md)

</details>

## 10. 🔴 Does Native AOT support MVC controllers?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 11. 🔴 Does a pending `await Task.Delay` occupy a thread?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>
