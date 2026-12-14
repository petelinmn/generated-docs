---
title: "08 · Serverless: базовая теория"
lang: ru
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

# 08 · Serverless: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Как устроена функция.

## Триггеры и привязки

Триггер определяет, когда запускается функция: HTTP, таймер, Queue Storage, Service Bus, Event Grid, Event Hubs, Blob, Cosmos DB и другие. Привязки декларативно подключают входы и выходы, чтобы не писать клиентский код. У функции ровно один триггер.

## Функция на .NET

HTTP-запрос принимает заказ и кладёт его в очередь, вторая функция обрабатывает:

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

`AcceptResult` возвращает сразу два выхода: HTTP-ответ и сообщение в очередь. Так долгую работу отделяют от запроса: клиент быстро получает `202`.

Пакеты: `Microsoft.Azure.Functions.Worker`, `.Worker.Sdk`, `.Worker.Extensions.Http.AspNetCore`, `.Worker.Extensions.Storage.Queues`.

> ⚠️ Проверить: 

## Модели .NET и планы

Функции .NET работают в **isolated worker** — отдельном процессе от хоста, со своими зависимостями и любой поддерживаемой версией .NET. Старая **in-process** модель поддерживалась до 10 ноября 2026 года: новые приложения на ней не пишут, существующие переносят.

Планы хостинга и таймауты разобраны в [модуле о вычислениях](../03-compute/expert.ru.md): для новых бессерверных приложений рекомендуется Flex Consumption.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [07 · Обмен сообщениями](../../modules/07-messaging/overview.ru.md)
- [Фоновые задачи в C#](../../../csharp/recipes/background-jobs/overview.ru.md)
- [Паттерны надёжности](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Triggers and bindings](https://learn.microsoft.com/en-us/azure/azure-functions/functions-triggers-bindings)
- [.NET isolated worker](https://learn.microsoft.com/en-us/azure/azure-functions/dotnet-isolated-process-guide)
- [Queue Storage trigger](https://learn.microsoft.com/en-us/azure/azure-functions/functions-bindings-storage-queue-trigger)
- [Durable Functions overview](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-overview)
- [Orchestrator code constraints](https://learn.microsoft.com/en-us/azure/azure-functions/durable/durable-functions-code-constraints)
- [Hosting plans](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)
