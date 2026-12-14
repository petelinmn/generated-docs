---
title: "Quiz: Background services"
lang: en
track: aspnet-core
kind: module
doc: quiz
slug: 14-background-services
part: 2
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Quiz: Background services

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level of the question: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you register a background service?

<details><summary>Answer</summary>

`AddHostedService<T>()`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `stoppingToken` report?

<details><summary>Answer</summary>

The application is stopping. → [Basics](basics.en.md)

</details>

## 3. 🟢 Find the bug

```csharp
class Cleanup(AppDbContext db) : BackgroundService
```

<details><summary>Answer</summary>

A scoped service in a singleton. → [Basics](basics.en.md)

</details>

## 4. 🟡 What do you return to the client after enqueuing a job?

- A) `200`
- B) `202`
- C) `204`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 5. 🟡 Why bound a queue?

<details><summary>Answer</summary>

So that memory does not grow without limit. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Where do you put `try/catch` in a queue processor?

<details><summary>Answer</summary>

Around the processing of one job. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 How long does the host wait for shutdown by default?

<details><summary>Answer</summary>

30 seconds. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is wrong with `Task.Run` in a request handler?

<details><summary>Answer</summary>

The task is outside the host's control. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `RunAsync` do in .NET 11 when a background service failed?

<details><summary>Answer</summary>

It throws. → [Expert](expert.en.md)

</details>

## 10. 🔴 In what order do services stop?

<details><summary>Answer</summary>

In reverse of registration. → [Expert](expert.en.md)

</details>

## 11. 🔴 Does `StartAsync` wait for `ExecuteAsync` to finish?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>
