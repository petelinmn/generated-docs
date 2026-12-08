---
title: "08 · Serverless: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 08-serverless
part: 2
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-08
---

# 08 · Serverless: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). What happens on failures and under load.

## Retries and poison queues

For Storage Queue the function tries a message up to five times, the first included, then moves it to the `<name>-poison` queue. A model:

```csharp
const int maxTries = 5; // the first attempt included
var poison = new List<string>();
var tries = 0;
while (true)
{
    tries++;
    try { Handle("broken-order"); break; }
    catch (FormatException)
    {
        if (tries < maxTries) continue;
        poison.Add("broken-order");
        break;
    }
}
Console.WriteLine($"tries: {tries}, moved to orders-poison: {string.Join(",", poison)}");

static void Handle(string message) => throw new FormatException(message);
```

```text
tries: 5, moved to orders-poison: broken-order
```

- Nobody reads the poison queue for you: it needs an alert and triage.
- The same order may be processed again after partial success — make actions idempotent.
- Other triggers (Service Bus, Event Hubs) have their own retry rules: check each. With Event Hubs, for instance, you cannot "return" a single event.

## Scaling and cold start

The platform adds instances according to the event stream. The first request after idle time waits for an instance and the application to start.

- Reduce dependencies and startup work.
- If latency matters, use pre-warmed instances (Premium, or always-ready in Flex Consumption).
- Functions can easily out-scale a database: limit concurrency and the maximum instance count.
- Create clients (HTTP, database, SDK) once and reuse them: otherwise you exhaust connections.

> ⚠️ Check: Cold start, always-ready instances and scale limits were not measured.

## Related materials

- [Expert theory](expert.en.md)
- [03 · Compute](../../modules/03-compute/overview.en.md)
- [07 · Messaging](../../modules/07-messaging/overview.en.md)
- [Background jobs in C#](../../../csharp/recipes/background-jobs/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [Triggers and bindings](https://learn.microsoft.com/en-us/azure/azure-functions/functions-triggers-bindings)
- [.NET isolated worker](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide)
- [Queue Storage trigger](https://learn.microsoft.com/en-us/azure/azure-functions/functions-bindings-storage-queue-trigger)
- [Durable Functions overview](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-overview)
- [Orchestrator code constraints](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-code-constraints)
- [Hosting plans](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)
