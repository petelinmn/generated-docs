---
title: "08 · Serverless: продвинутая теория"
lang: ru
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

# 08 · Serverless: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Повторы и poison-очередь

Для Storage Queue функция пробует сообщение до пяти раз, включая первую попытку, после чего переносит его в очередь `<имя>-poison`. Модель:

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

- Poison-очередь никто не читает за вас: нужны алерт и разбор.
- Один и тот же заказ может обработаться повторно после частичного успеха — делайте действия идемпотентными.
- У других триггеров (Service Bus, Event Hubs) свои правила повторов: проверяйте для каждого. У Event Hubs, например, нельзя «вернуть» одно событие.

## Масштабирование и холодный старт

Платформа добавляет экземпляры по потоку событий. Первый запрос после простоя ждёт запуска экземпляра и приложения.

- Уменьшайте зависимости и работу при старте.
- Если задержка критична — прогретые экземпляры (Premium или always-ready в Flex Consumption).
- Масштаб функций легко превышает возможности базы: ограничивайте параллелизм и максимум экземпляров.
- Создавайте клиенты (HTTP, база, SDK) один раз и переиспользуйте: иначе исчерпаете соединения.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
