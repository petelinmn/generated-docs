---
title: "Designing a notification service"
lang: en
track: system-design
kind: recipe
doc: overview
slug: notification-service
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Designing a notification service

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to design reliable email, SMS and push delivery: intake, queues, retries, preferences and failures.

## Key ideas

- Accept fast (`202`), send asynchronously.
- An idempotency key against duplicates.
- Retry transient errors only, with a delay and a limit.
- Keep urgent apart from bulk.
- Exactly once is not guaranteed with an external provider.

## Minimal example

```csharp
var intake = new Intake();
intake.Submit(new("order-1", "ann", "paid"));   // Accepted
intake.Submit(new("order-1", "ann", "paid"));   // Duplicate
```

## When to use and when not

- ✅ Several services and channels.
- ❌ One rare email: a background job is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, estimates, intake |
| [2. Advanced](advanced.en.md) | diagram, retries, preferences, priorities |
| [3. Expert](expert.en.md) | failures, metrics, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex02_Retry.cs) |
| 6. Tests | [code/Tests](code/Tests/NotifyTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [messaging and events](../../modules/08-messaging-and-events/overview.en.md)
- Alongside: [news feed](../news-feed/overview.en.md), [messenger](../chat-messenger/overview.en.md)
