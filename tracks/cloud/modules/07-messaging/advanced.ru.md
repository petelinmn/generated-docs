---
title: "07 · Обмен сообщениями: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-08
---

# 07 · Обмен сообщениями: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Peek-lock и dead-letter

| Режим | Поведение |
|---|---|
| Receive-and-delete | удаляется при получении; сбой — сообщение потеряно |
| Peek-lock | блокируется; получатель вызывает Complete, Abandon или DeadLetter |

Блокировка по умолчанию 1 минута, максимум 5 — для долгой работы её продлевают. Abandon и истечение блокировки увеличивают счётчик доставок; после 10 (по умолчанию) сообщение попадает в dead-letter очередь. Модель:

```csharp
const int maxDeliveryCount = 10;
var queue = new Queue<Message>([new("order-1", 0), new("broken", 0), new("order-2", 0)]);
var deadLetters = new List<string>();

while (queue.TryDequeue(out var message))
{
    var delivery = message with { DeliveryCount = message.DeliveryCount + 1 };
    try
    {
        if (delivery.Body == "broken") throw new FormatException();
        Console.WriteLine($"completed {delivery.Body}");
    }
    catch (FormatException) // abandon: the message becomes available again
    {
        if (delivery.DeliveryCount >= maxDeliveryCount) deadLetters.Add($"{delivery.Body} after {delivery.DeliveryCount} deliveries");
        else queue.Enqueue(delivery);
    }
}
Console.WriteLine($"dead-letter queue: {string.Join(", ", deadLetters)}");

record Message(string Body, int DeliveryCount);
```

```text
completed order-1
completed order-2
dead-letter queue: broken after 10 deliveries
```

Туда же попадают сообщения с истёкшим временем жизни (если это включено) и явно отложенные приложением. Из DLQ ничего не удаляется само: настройте алерт и процедуру разбора.

## Дубликаты и идемпотентность

Обнаружение дубликатов (Standard и Premium) отбрасывает повторную **отправку** с тем же `MessageId` в течение окна: по умолчанию 10 минут, от 20 секунд до 7 дней. Оно не спасает от повторной **доставки**: если обработчик выполнил работу и упал до Complete, сообщение придёт снова. Поэтому:

```csharp
var processed = new HashSet<string>(); // in production: a table updated in the same transaction
var balance = 0;
string[] deliveries = ["m1", "m2", "m1", "m1", "m3"]; // at-least-once delivery

foreach (var id in deliveries)
{
    if (!processed.Add(id)) { Console.WriteLine($"{id}: duplicate, skipped"); continue; }
    balance += 100;
}
Console.WriteLine($"balance: {balance}");
```

```text
m1: duplicate, skipped
m1: duplicate, skipped
balance: 300
```

## Порядок и сессии

Конкурирующие получатели обрабатывают сообщения параллельно, поэтому порядок обработки не гарантирован, даже если порядок извлечения сохраняется. Сессии решают это: сообщения с одним `SessionId` обрабатывает один получатель по порядку, а разные сессии идут параллельно. Включив сессии на очереди, обычные сообщения без `SessionId` отправлять нельзя.

## Доставка Event Grid

Event Grid доставляет **минимум один раз** и без гарантии порядка. Успехом считаются коды 200–204. Иначе повторы с растущими паузами (10 с, 30 с, 1 мин, 5, 10, 30 мин, 1, 3, 6 ч, затем каждые 12 ч), пока не исчерпаны 30 попыток или 24 часа — что раньше. Арифметика:

```csharp
TimeSpan[] schedule =
[
    TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5),
    TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(30), TimeSpan.FromHours(1), TimeSpan.FromHours(3),
    TimeSpan.FromHours(6), TimeSpan.FromHours(12),
];
var elapsed = TimeSpan.Zero;
var attempts = 1;
foreach (var wait in schedule)
{
    elapsed += wait;
    if (elapsed > TimeSpan.FromHours(24)) break;
    attempts++;
}
Console.WriteLine($"attempts that fit into 24 hours: {attempts}");
```

```text
attempts that fit into 24 hours: 11
```

То есть при настройках по умолчанию первым наступает ограничение по времени. Dead-letter в хранилище выключен по умолчанию: без него недоставленное событие теряется. Часть ошибок (например, `400` и `413`) не повторяется вовсе.

> ⚠️ Проверить: 

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [Сообщения и события](../../../system-design/modules/08-messaging-and-events/overview.ru.md)
- [RabbitMQ: надёжность](../../../rabbitmq/modules/05-reliability/overview.ru.md)
- [Kafka: потребители и группы](../../../kafka/modules/03-consumers-and-groups/overview.ru.md)

## Источники

- [Compare messaging services](https://learn.microsoft.com/en-us/azure/service-bus-messaging/compare-messaging-services)
- [Locks and settlement](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-transfers-locks-settlement)
- [Dead-letter queues](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dead-letter-queues)
- [Duplicate detection](https://learn.microsoft.com/en-us/azure/service-bus-messaging/duplicate-detection)
- [Message sessions](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-sessions)
- [Service Bus quotas](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-quotas)
- [Event Grid delivery and retry](https://learn.microsoft.com/en-us/azure/event-grid/delivery-and-retry)
- [Event Hubs features](https://learn.microsoft.com/en-us/azure/event-hubs/event-hubs-features)
