---
title: "Background services"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 14-background-services
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, background-service, hosted-service, channels, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Background services

🌐 [Русский](overview.ru.md) · **English**

## In short

A background service works inside a web application for as long as it lives: it processes a queue, runs scheduled tasks, keeps connections. Its basis is the `IHostedService` interface and the `BackgroundService` base class.

## Key ideas

- The host starts services at startup and stops them at shutdown.
- A `BackgroundService` is a loop in `ExecuteAsync` with a stopping token.
- Scoped services are taken from your own scope.
- An in-memory queue is lost on restart.
- An unhandled exception stops the host.

## Minimal example

```csharp
builder.Services.AddHostedService<CleanupService>();
```

## When to use it and when not

- ✅ Light tasks whose loss on restart is acceptable or recoverable.
- ❌ Important tasks without a reliable queue: use a broker or a library with storage.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | IHostedService, BackgroundService, scopes in the background |
| [2. Advanced theory](advanced.en.md) | a Channel queue, periodic tasks, shutdown |
| [3. Expert theory](expert.en.md) | exceptions and start order, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 14-background-services level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 14-background-services level 6` |

## Related materials

- Prerequisites: [01 · Hosting](../01-hosting/overview.en.md), [07 · DI](../07-configuration-and-di/overview.en.md)
- Recipe: [background jobs](../../../csharp/recipes/background-jobs/overview.en.md)
- Reliable queues: [RabbitMQ](../../../rabbitmq/overview.en.md), [Kafka](../../../kafka/overview.en.md)
- Next step: [15 · Integration testing](../15-integration-testing/overview.en.md)
- C#: [DI, Options and Configuration catalog](../../../csharp/modules/13a-di-options-configuration-catalog/overview.en.md)
