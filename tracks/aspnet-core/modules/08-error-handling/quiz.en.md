---
title: "Quiz: Error handling"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Error handling

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the client see with `UseExceptionHandler` and `AddProblemDetails`?

- A) the call stack
- B) `500` with a general description
- C) `200`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 How do you return "not found"?

<details><summary>Answer</summary>

`Results.NotFound()`, without an exception. → [Basics](basics.en.md)

</details>

## 3. 🟢 What is `UseStatusCodePages` for?

<details><summary>Answer</summary>

To give a body to empty responses with an error status. → [Basics](basics.en.md)

</details>

## 4. 🟡 What must `TryHandleAsync` return if the exception is not its own?

<details><summary>Answer</summary>

`false`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 In what order are several handlers called?

<details><summary>Answer</summary>

In registration order. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug

```csharp
try { await repo.Save(order, ct); }
catch (Exception e) { logger.LogError(e, "save failed"); throw e; }
```

<details><summary>Answer</summary>

`throw e` loses the stack; `throw;` is needed. And one exception should not be logged at every level. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does it mean when the request token fires?

<details><summary>Answer</summary>

The client aborted the request. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where do you add `traceId` to all error responses?

<details><summary>Answer</summary>

`CustomizeProblemDetails`. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What status does the client get if an exception is thrown after part of the body is sent?

<details><summary>Answer</summary>

The already sent `200`, then a break. → [Expert](expert.en.md)

</details>

## 10. 🔴 How many errors get into the log in the `Swallow` example?

<details><summary>Answer</summary>

Zero. → [Expert](expert.en.md)

</details>

## 11. 🔴 What does an MVC exception filter catch compared with middleware?

<details><summary>Answer</summary>

Only exceptions inside MVC. → [Expert](expert.en.md)

</details>
