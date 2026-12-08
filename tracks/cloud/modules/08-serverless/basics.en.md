---
title: "08 · Serverless: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 08-serverless
part: 2
tags: [serverless, azure-functions, durable-functions, triggers, idempotency]
versions: "Azure Functions 4.x, isolated worker 2.52.0; .NET 10 for functions; .NET 11 for models"
status: draft
updated: 2026-12-08
---

# 08 · Serverless: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

How a function is built.

## Triggers and bindings

A trigger decides when a function runs: HTTP, timer, Queue Storage, Service Bus, Event Grid, Event Hubs, Blob, Cosmos DB and others. Bindings connect inputs and outputs declaratively so you do not write client code. A function has exactly one trigger.

## A function in .NET

An HTTP request accepts an order and queues it, a second function processes it:

```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

public sealed class Orders(ILogger<Orders> logger)
{
    [Function("Accept")]
    public AcceptResult Accept([HttpTrigger(AuthorizationLevel.Function, "post", Route = "orders/{id}")] HttpRequest request, string id) =>
        new(new AcceptedResult(), id);

    [Function("Process")]
    public void Process([QueueTrigger("orders")] string orderId, FunctionContext context) =>
        logger.LogInformation("processing {OrderId}, attempt {Attempt}", orderId, context.BindingContext.BindingData["DequeueCount"]);
}

public sealed record AcceptResult(
    [property: HttpResult] IActionResult Response,
    [property: QueueOutput("orders")] string Message);
```

`Program.cs`:

```csharp
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);
builder.ConfigureFunctionsWebApplication();
builder.Build().Run();
```

`AcceptResult` returns two outputs at once: the HTTP response and a queue message. This separates long work from the request: the client quickly gets `202`.

Packages: `Microsoft.Azure.Functions.Worker`, `.Worker.Sdk`, `.Worker.Extensions.Http.AspNetCore`, `.Worker.Extensions.Storage.Queues`.

> ⚠️ Check: The project was built (`dotnet build`, .NET 10, no errors or warnings) but not run: that needs Azure Functions Core Tools or Azure.

## .NET models and plans

.NET functions run in the **isolated worker** — a process separate from the host, with its own dependencies and any supported .NET version. The old **in-process** model was supported until 10 November 2026: do not write new apps on it, migrate existing ones.

Hosting plans and timeouts are covered in the [compute module](../03-compute/expert.en.md): Flex Consumption is recommended for new serverless apps.

## Related materials

- [Advanced theory](advanced.en.md)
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
