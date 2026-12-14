---
title: "Quiz: Deployment and observability"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 19-deployment-and-observability
part: 3
tags: [aspnet-core, deployment, health-checks, observability, opentelemetry]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Deployment and observability

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Is the SDK needed on a server for a published application?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 2. 🟢 Which port does an ASP.NET Core image listen on by default?

- A) 80
- B) 8080
- C) 5000

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 Which status for `Unhealthy`?

<details><summary>Answer</summary>

`503`. → [Basics](basics.en.md)

</details>

## 4. 🟡 Find the bug

```csharp
logger.LogInformation($"User {userId} signed in");
```

<details><summary>Answer</summary>

Interpolation loses the structure; the template `"User {UserId} signed in"` is needed. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 What is in the `http.route` tag?

<details><summary>Answer</summary>

The route template. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is OpenTelemetry?

<details><summary>Answer</summary>

An open standard and libraries for collecting telemetry. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Is the database needed in a liveness check?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What connects a log with a request in another service?

<details><summary>Answer</summary>

The trace id. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 Which status for `Degraded` by default?

<details><summary>Answer</summary>

`200`. → [Expert](expert.en.md)

</details>

## 10. 🔴 What passes the trace context over HTTP?

<details><summary>Answer</summary>

`traceparent`. → [Expert](expert.en.md)

</details>

## 11. 🔴 Why sampling?

<details><summary>Answer</summary>

To reduce the volume and cost of traces. → [Expert](expert.en.md)

</details>
