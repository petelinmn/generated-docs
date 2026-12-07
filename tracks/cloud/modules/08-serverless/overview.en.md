---
title: "08 · Serverless"
lang: en
track: cloud
kind: module
doc: overview
slug: 08-serverless
part: 2
levels: [1, 2, 3, 4]
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-04
---

# 08 · Serverless

🌐 [Русский](overview.ru.md) · **English**

> Serverless is a model where you write event handlers and the platform runs them, scales them and (on the matching plans) charges for actual work.

## In short

In Azure it is mainly Azure Functions and the Durable Functions extension for long processes. The function code in the module was compiled; the Functions runtime was not run, and retry and replay behaviour is shown with models.

## Key ideas

- A function has exactly one trigger and any number of bindings.
- Retries are built in, so handlers must be idempotent.
- Cold start is the price of scaling from zero.
- A Durable orchestrator must be deterministic.
- The .NET in-process model is out of support: use the isolated worker.

## Minimal example

```csharp
[Function("Process")]
public void Process([QueueTrigger("orders")] string orderId) => Handle(orderId);
```

## When to use and when not

| Fits | Does not fit |
|---|---|
| Reacting to events, integrations, schedules | steady high uniform load |
| Bursts and long idle periods | long computation in one call |
| Glue between services | strict first-request latency (without pre-warming) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | triggers and bindings, function code, plans |
| [2. Advanced theory](advanced.en.md) | retries and poison queues, cold start, Durable Functions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 08-serverless level 5` |
| 6. Tests | not created yet — `/learn cloud 08-serverless level 6` |

## Related materials

- [03 · Compute](../../modules/03-compute/overview.en.md)
- [07 · Messaging](../../modules/07-messaging/overview.en.md)
- [Background jobs in C#](../../../csharp/recipes/background-jobs/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Cloud: observability](../12-observability/overview.en.md)
